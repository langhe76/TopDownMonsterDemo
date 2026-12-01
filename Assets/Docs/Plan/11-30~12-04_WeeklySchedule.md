## Day1

### 一、修改 ObjectPool.cs

#### 完整修改后代码

```
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool
{
    // 原有字段
    private Queue<GameObject> _idleQueue = new Queue<GameObject>();
    private GameObject _prefab;
    private Transform _parent;
    private int _totalCount;

    // 【新增】追踪所有已生成且未回收的活跃对象
    private HashSet<GameObject> _activeSet = new HashSet<GameObject>();


    // 构造函数（原有逻辑保留，初始化预制体和父物体）
    public ObjectPool(GameObject prefab, Transform parent)
    {
        _prefab = prefab;
        _parent = parent;
    }


    // 生成对象
    public GameObject Spawn()
    {
        GameObject obj;
        if (_idleQueue.Count > 0)
        {
            obj = _idleQueue.Dequeue();
        }
        else
        {
            obj = Object.Instantiate(_prefab, _parent);
            _totalCount++;
        }
        
        obj.SetActive(true);
        // 【新增】取出时加入活跃集合
        _activeSet.Add(obj);
        return obj;
    }


    // 回收对象
    public void Recycle(GameObject obj)
    {
        // 【新增】防重复回收：不在活跃集合里直接报警告并返回
        if (!_activeSet.Contains(obj))
        {
            Debug.LogWarning($"重复回收对象：{obj.name}，已忽略");
            return;
        }

        // 从活跃集合移除
        _activeSet.Remove(obj);
        obj.SetActive(false);
        _idleQueue.Enqueue(obj);
    }


    // 清空对象池
    public void Clear()
    {
        // 【新增】先销毁所有活跃对象，解决泄漏
        foreach (var obj in _activeSet)
        {
            Object.Destroy(obj);
        }
        _activeSet.Clear();

        // 销毁空闲队列里的对象
        foreach (var obj in _idleQueue)
        {
            Object.Destroy(obj);
        }
        _idleQueue.Clear();

        // 最后重置计数
        _totalCount = 0;
    }
}
```

#### 关键理解

1. `HashSet<GameObject>`：查找O(1)，专门标记「当前激活、未回池」的对象，补全你之前只有空闲队列、活跃对象无记录的漏洞。
2. 重复回收防护：`Recycle` 先查集合，无记录直接跳过，不会把同一个对象重复塞进空闲队列，避免后续取用时出现逻辑异常。
3. `Clear` 执行顺序：先销毁活跃对象 → 再清空闲队列 → 最后归零计数。顺序颠倒会漏销毁活跃对象，导致Hierarchy残留、内存泄漏。
4. `_totalCount`：类成员int默认值就是0，手动赋值`= 0`是冗余写法，不影响功能。

------

### 二、新建 PoolManager.cs（放在 FrameWork/ObjectPool/ 目录）

#### 完整代码

```
using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    // 单例实例
    public static PoolManager Instance { get; private set; }

    // 按预制体为key，对应一个独立对象池
    private Dictionary<GameObject, ObjectPool> _poolDict = new Dictionary<GameObject, ObjectPool>();
    // 所有池的根父物体
    private Transform _poolRoot;


    private void Awake()
    {
        // 单例初始化
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 创建池根节点
        _poolRoot = new GameObject("PoolRoot").transform;
        _poolRoot.SetParent(transform);
    }


    // 对外生成接口
    public GameObject Spawn(GameObject prefab)
    {
        // 没有对应池就自动创建
        if (!_poolDict.TryGetValue(prefab, out ObjectPool pool))
        {
            pool = CreateNewPool(prefab);
        }
        return pool.Spawn();
    }


    // 对外回收接口
    public void Recycle(GameObject prefab, GameObject obj)
    {
        if (_poolDict.TryGetValue(prefab, out ObjectPool pool))
        {
            pool.Recycle(obj);
        }
        else
        {
            Debug.LogWarning($"找不到预制体{prefab.name}对应的对象池");
        }
    }


    // 清空指定预制体的池
    public void ClearPool(GameObject prefab)
    {
        if (_poolDict.TryGetValue(prefab, out ObjectPool pool))
        {
            pool.Clear();
            _poolDict.Remove(prefab);
        }
    }


    // 创建新对象池 + 对应父节点
    private ObjectPool CreateNewPool(GameObject prefab)
    {
        // 每个预制体一个父节点，Hierarchy整洁
        GameObject poolParent = new GameObject($"Pool_{prefab.name}");
        poolParent.transform.SetParent(_poolRoot);
        
        ObjectPool newPool = new ObjectPool(prefab, poolParent.transform);
        _poolDict.Add(prefab, newPool);
        return newPool;
    }
}
```

#### 关键理解

1. 单例模式：全局唯一入口，业务层不用自己管理池实例，直接 `PoolManager.Instance.Spawn(预制体)` 调用。
2. 字典分池：以预制体为key，子弹、怪物、特效各自独立成池，互不干扰。
3. 自动建池：调用Spawn时无池自动创建，不用手动初始化，业务接入成本低。
4. 层级管理：自动生成PoolRoot根节点，每种预制体对应一个子节点，Hierarchy不会散乱。
5. 本次保持最简：不加上限、缩容、泛型，先跑通核心逻辑。

------

### 今日验证步骤

1. 场景新建空物体，挂上`PoolManager`脚本。
2. 写测试脚本：循环调用`Spawn`生成10个对象，再对同一个对象连续调用两次`Recycle`，控制台第二次应只出警告、不报错。
3. 调用`ClearPool`，检查Hierarchy中Pool节点下的对象是否全部销毁、无残留。