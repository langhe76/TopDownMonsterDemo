using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
   public static PoolManager Instance {get; private set;}
   private Dictionary<GameObject,ObjectPool> _poolDic = new();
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
        if(!_poolDic.TryGetValue(prefab,out var pool))
        {
            pool = CreateNewPool(prefab);
        }
        return pool.Spawn();
    }

    public void Recycle(GameObject prefab,GameObject obj)
    {
        if(_poolDic.TryGetValue(prefab,out var pool))
        {
            pool.Recycle(obj);
        }
        else
        {
            Debug.LogWarning($"找不到{prefab}对应的对象池");
        }
    }

    public void ClearPool(GameObject prefab)
    {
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
}
