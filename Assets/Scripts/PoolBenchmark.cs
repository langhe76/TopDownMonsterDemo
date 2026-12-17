using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Unity.Profiling;

/// <summary>
/// 对象池验证与压测脚本，挂在场景空物体上
/// 1 键：裸 Instantiate / Destroy
/// 2 键：走 PoolManager 生成 / 回收
/// 3 键：三条断言
/// </summary>
public class PoolBenchmark : MonoBehaviour
{
    [Header("测试对象")]
    public GameObject bulletPrefab;

    [Header("测试参数")]
    public int totalCount = 300;
    public int batchPerFrame = 10;
    public float holdTime = 1f;

    private bool _running;
    private readonly List<GameObject> _cache = new();

    // ---------- 量化测量 ----------
    private long _allocStart;
    private double _timeStart;
    private float _maxFrameDelta;

    private ProfilerRecorder _gcRec;
    private long _peakGc;

    private void OnEnable()
    {
        _gcRec = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
    }

    private void OnDisable()
    {
        _gcRec.Dispose();
    }


    private void BeginMeasure()
    {
        _allocStart = GC.GetAllocatedBytesForCurrentThread();
        _timeStart = Time.realtimeSinceStartupAsDouble;
        _maxFrameDelta = 0f;
        _peakGc = 0;
    }

    private void SampleFrame()
    {
        if (Time.unscaledDeltaTime > _maxFrameDelta) _maxFrameDelta = Time.unscaledDeltaTime;
        if (_gcRec.Valid && _gcRec.LastValue > _peakGc) _peakGc = _gcRec.LastValue;
    }

    private void EndMeasure(string tag)
    {
        long alloc = GC.GetAllocatedBytesForCurrentThread() - _allocStart;
        double totalMs = (Time.realtimeSinceStartupAsDouble - _timeStart) * 1000.0;
        Debug.Log($"[Measure {tag}] 峰值帧={_maxFrameDelta * 1000f:F2}ms 峰值帧GC={_peakGc / 1024f:F1}KB 总耗时={totalMs:F1}ms");
    }

    private void Update()
    {
        if (_running)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            StartCoroutine(RunRaw());
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            StartCoroutine(RunPooled());
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            RunAssert();
        }
    }

    // 模式一：裸实例化
    private IEnumerator RunRaw()
    {
        if (!CheckPrefab())
        {
            yield break;
        }

        _running = true;
        BeginMeasure();
        Debug.Log($"[Benchmark] 裸实例化开始：{totalCount} 个");

        _cache.Clear();
        for (int i = 0; i < totalCount; i++)
        {
            _cache.Add(Instantiate(bulletPrefab, RandomPos(), Quaternion.identity));
            if ((i + 1) % batchPerFrame == 0)
            {
                yield return null;
                SampleFrame();
            }
        }

        yield return new WaitForSeconds(holdTime);

        for (int i = 0; i < _cache.Count; i++)
        {
            Destroy(_cache[i]);
            if ((i + 1) % batchPerFrame == 0)
            {
                yield return null;
                SampleFrame();
            }
        }

        _cache.Clear();
        Debug.Log("[Benchmark] 裸实例化结束");
        EndMeasure("裸实例化");
        _running = false;
    }

    // 模式二：走对象池
    private IEnumerator RunPooled()
    {
        if (!CheckPrefab())
        {
            yield break;
        }
        if (PoolManager.Instance == null)
        {
            Debug.LogError("[Benchmark] 场景里没有 PoolManager");
            yield break;
        }

        _running = true;
        BeginMeasure();
        Debug.Log($"[Benchmark] 对象池开始：{totalCount} 个");

        _cache.Clear();
        for (int i = 0; i < totalCount; i++)
        {
            _cache.Add(PoolManager.Instance.Spawn(bulletPrefab));
            if ((i + 1) % batchPerFrame == 0)
            {
                yield return null;
                SampleFrame();
            }
        }

        yield return new WaitForSeconds(holdTime);

        for (int i = 0; i < _cache.Count; i++)
        {
            PoolManager.Instance.Recycle(_cache[i]);
            if ((i + 1) % batchPerFrame == 0)
            {
                yield return null;
                SampleFrame();
            }
        }

        _cache.Clear();
        PrintStats("回收后");
        Debug.Log("[Benchmark] 对象池结束");
        EndMeasure("对象池");
        _running = false;
    }

    // 三条断言
    private void RunAssert()
    {
        if (!CheckPrefab())
        {
            return;
        }
        if (PoolManager.Instance == null)
        {
            Debug.LogError("[Assert] 场景里没有 PoolManager");
            return;
        }

        Debug.Log("========== 断言开始 ==========");

        // 断言1：取 10 个、回 1 个，检查 active + idle == total
        var list = new List<GameObject>();
        for (int i = 0; i < 10; i++)
        {
            list.Add(PoolManager.Instance.Spawn(bulletPrefab));
        }
        PoolManager.Instance.Recycle(list[0]);

        bool hasStats = PoolManager.Instance.TryGetStats(bulletPrefab, out int total, out int active, out int idle);
        bool invariantOk = hasStats && active + idle == total;
        Debug.Log($"[断言1] active({active}) + idle({idle}) = {active + idle}，total = {total} → {(invariantOk ? "通过" : "失败")}");

        // 断言2：同一个对象重复回收，只应出现一条黄色警告
        Debug.Log("[断言2] 现在对已回收对象再回收一次，预期只出现一条黄色警告");
        PoolManager.Instance.Recycle(list[0]);
        Debug.Log("[断言2] 若只有警告、无红字 → 通过");

        // 断言3：ClearPool 之后池被移除
        PoolManager.Instance.ClearPool(bulletPrefab);
        bool cleared = !PoolManager.Instance.TryGetStats(bulletPrefab, out _, out _, out _);
        Debug.Log($"[断言3] ClearPool 后池已移除 → {(cleared ? "通过" : "失败")}");
        Debug.Log("[断言3] 去 Hierarchy 看 PoolRoot 下是否已无 Pool_Bullet 节点");

        Debug.Log("========== 断言结束 ==========");
    }

    private bool CheckPrefab()
    {
        if (bulletPrefab != null)
        {
            return true;
        }
        Debug.LogError("[Benchmark] bulletPrefab 没赋值，把 Bullet 预制体拖到 Inspector 上");
        return false;
    }

    private void PrintStats(string tag)
    {
        if (PoolManager.Instance.TryGetStats(bulletPrefab, out int total, out int active, out int idle))
        {
            Debug.Log($"[Stats {tag}] total={total} active={active} idle={idle}");
        }
        else
        {
            Debug.Log($"[Stats {tag}] 池不存在");
        }
    }

    private Vector3 RandomPos()
    {
        return new Vector3(UnityEngine.Random.Range(-6f, 6f), UnityEngine.Random.Range(-4f, 4f), 0f);
    }
}
