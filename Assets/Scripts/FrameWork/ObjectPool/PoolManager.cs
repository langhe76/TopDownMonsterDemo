using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
   public static PoolManager Instance {get; private set;}
   private readonly Dictionary<GameObject,ObjectPool> _poolDic = new();
   private Transform _poolRoot;

   private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        _poolRoot = new GameObject("PoolRoot").transform;
        _poolRoot.SetParent(transform);
    }

    // 外部使用者只需要传预制体，**不用手动初始化池子**，自动懒加载。
    // 对外生成接口,对外暴露的方法就叫接口
    public GameObject Spawn(GameObject prefab)
    {
        if (prefab == null)
        {
            Debug.LogError("PoolManager.Spawn：prefab 为空");
            return null;
        }

        if(!_poolDic.TryGetValue(prefab,out var pool))
        {
            pool = CreateNewPool(prefab);
        }
        return pool.Spawn();
    }

    // public void Recycle(GameObject prefab,GameObject obj)
    // {
    //     if(_poolDic.TryGetValue(prefab,out var pool))
    //     {
    //         pool.Recycle(obj);
    //     }
    //     else
    //     {
    //         Debug.LogWarning($"找不到{prefab}对应的对象池");
    //     }
    // }
    /// <summary>
    /// 遍历少量池，开销稍大一点（微不足道），但是调用方简单很多，不用知道来源（预制体）是谁
    /// </summary>
    /// <param name="obj"></param>
    public void Recycle(GameObject obj)
    {
        if (obj == null)
        {
            return;
        }

        foreach (var pool in _poolDic.Values)
        {
            if (pool.Contains(obj))
            {
                pool.Recycle(obj);
                return;
            }
        }

        Debug.LogWarning($"{obj.name} 不是对象池生成的对象，改为直接销毁");
        Destroy(obj);
    }

    public void ClearPool(GameObject prefab)
    {
        if (prefab == null)
        {
            return;
        }

        if(_poolDic.TryGetValue(prefab,out var pool))
        {
            pool.Clear();
            _poolDic.Remove(prefab);
        }
    }

    private ObjectPool CreateNewPool(GameObject prefab)
    {
        GameObject poolParent = new GameObject($"Pool_{prefab.name}");
        poolParent.transform.SetParent(_poolRoot);

        ObjectPool pool = new ObjectPool(prefab,poolParent.transform);
        _poolDic.Add(prefab,pool);
        return pool;
    }

    // 测试与调试用，池不存在返回 false
    public bool TryGetStats(GameObject prefab, out int total, out int active, out int idle)
    {
        total = 0;
        active = 0;
        idle = 0;

        if (prefab == null || !_poolDic.TryGetValue(prefab, out var pool))
        {
            return false;
        }

        total = pool.TotalCount;
        active = pool.ActiveCount;
        idle = pool.IdleCount;
        return true;
    }
}
