using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 怪物对象池冒烟测试，挂在场景空物体上
/// 4 生成 / 5 回收一只 / 6 全回收 / 7 打印池统计
/// </summary>
public class MonsterPoolTest : MonoBehaviour
{
    public GameObject monsterPrefab;
    public int spawnCount = 3;

    private readonly List<GameObject> _spawned = new();

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha4)) SpawnBatch();
        if (Input.GetKeyDown(KeyCode.Alpha5)) RecycleOne();
        if (Input.GetKeyDown(KeyCode.Alpha6)) RecycleAll();
        if (Input.GetKeyDown(KeyCode.Alpha7)) PrintStats();
    }

    void SpawnBatch()
    {
        if (monsterPrefab == null || PoolManager.Instance == null)
        {
            Debug.LogError("[MonsterTest] prefab 或 PoolManager 为空");
            return;
        }

        for (int i = 0; i < spawnCount; i++)
        {
            _spawned.Add(PoolManager.Instance.Spawn(monsterPrefab));
        }
        Debug.Log($"[MonsterTest] 生成 {spawnCount} 只，当前记录 {_spawned.Count} 只");
        PrintStats();
    }

    void RecycleOne()
    {
        if (_spawned.Count == 0) return;

        GameObject obj = _spawned[^1];
        _spawned.RemoveAt(_spawned.Count - 1);
        PoolManager.Instance.Recycle(obj);
        Debug.Log("[MonsterTest] 回收 1 只");
        PrintStats();
    }

    void RecycleAll()
    {
        for (int i = 0; i < _spawned.Count; i++)
        {
            PoolManager.Instance.Recycle(_spawned[i]);
        }
        _spawned.Clear();
        Debug.Log("[MonsterTest] 全回收");
        PrintStats();
    }

    void PrintStats()
    {
        if (PoolManager.Instance.TryGetStats(monsterPrefab, out int total, out int active, out int idle))
        {
            Debug.Log($"[MonsterTest] total={total} active={active} idle={idle}");
        }
        else
        {
            Debug.Log("[MonsterTest] 池还没创建");
        }
    }
}
