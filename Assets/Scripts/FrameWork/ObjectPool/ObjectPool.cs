using System.Collections.Generic;
using UnityEngine;

public class ObjectPool
{
    // 空闲对列：回收后躺在池里的对象
    private readonly Queue<GameObject> _idleQue = new();
    // GetConponent 结果缓存，没实现IPoolable接口 缓存为null，避免每次都查
    private readonly Dictionary<GameObject, IPoolable> _poolableDic = new();
    private readonly GameObject _prefab;
    private readonly Transform _parent;
    private int _totalCount;
    // 活跃对象集合：已经取出，还没有回收的对象，用于重复回收防护
    private readonly HashSet<GameObject> _activeSet = new();
    
    // 累计实例化数（含已回收），唯一数据源
    public int TotalCount => _totalCount;
    public int ActiveCount => _activeSet.Count;
    public int IdleCount   => _idleQue.Count;

    public ObjectPool(GameObject prefab, Transform parent)
    {
        _prefab = prefab;
        _parent = parent;
    }

    // 这个对象是不是本池生成、且还没回收的
    public bool Contains(GameObject obj)
    {
        return _activeSet.Contains(obj);
    }

    public GameObject Spawn()
    {
        GameObject obj;
        if(_idleQue.Count > 0)
        {
            obj = _idleQue.Dequeue();
        }
        else
        {
            obj = Object.Instantiate(_prefab,_parent);
            _totalCount++;
        }

        // 顺序：激活 → 入活跃集合 → OnSpawn 回调
        // 1) 先激活：OnEnable 已触发完，OnSpawn 里改 Rigidbody2D / velocity 才生效
        // 2) 先入活跃集合：OnSpawn 里若重入 Recycle，Contains 能命中，不会被当「不属于池」
        // 3) 回调最后：回调读到的是本轮完整状态
        obj.SetActive(true);
        _activeSet.Add(obj);

        var poolable = GetPoolable(obj);
        if(poolable != null)
        {
            poolable.OnSpawn();
        }

        return obj;
    }

    public void Recycle(GameObject obj)
    {
        if (!_activeSet.Contains(obj))
        {
            Debug.LogWarning($"对象{obj}已回收/不属于对象池");
            return;
        }

        _activeSet.Remove(obj);

        // 顺序：出活跃集合 → OnRecycle 回调 → 失活 → 入空闲队列
        // 1) 先出集合：回调里重入 Recycle 会被 Contains 拦下，不会重复入队
        // 2) 回调在失活前：此刻仍激活，停粒子 / 清速度 / 退订事件都能做；先失活会先跑 OnDisable
        // 3) 入队最后：队列里不出现半清理状态的对象
        var poolable = GetPoolable(obj);
        if (poolable != null)
        {
            poolable.OnRecycle();
        }

        obj.SetActive(false);
        _idleQue.Enqueue(obj);

    }

    public void Clear()
    {
        // 销毁活跃对象，不然可能会泄露，成为无人持有引用的对象
        foreach(var obj in _activeSet)
        {
            Object.Destroy(obj);
        }
        _activeSet.Clear();

        foreach(var obj in _idleQue)
        {
            Object.Destroy(obj);
        }
        _idleQue.Clear();

        _poolableDic.Clear();
        _totalCount = 0;
    }

/// <summary>
/// 处理了三种情况：第一次存没key，没value。第二次存，有key，有value。有key，value = null
/// </summary>
/// <param name="obj"></param>
/// <returns></returns>
    private IPoolable GetPoolable(GameObject obj)
    {
        if(_poolableDic.TryGetValue(obj, out var poolable))
        {
            return poolable;
        }

        poolable = obj.GetComponent<IPoolable>();
        _poolableDic[obj] = poolable;
        return poolable;
    }
}






















