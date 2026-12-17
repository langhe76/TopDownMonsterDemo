using System.Collections.Generic;
using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [Header("生成配置")]
    public GameObject monsterPrefab;
    public int spawnCount = 3;
    // 我叫这个字段为“开始时生成”，批量生成的开关
    public bool spawnOnStart = true;

    [Header("出生点：为空就用本物体的位置")]
    public Transform[] spawnPoints;

    [Header("巡逻点：Prefab 里面存不了场景应用，只能生成后注入")]
    public Transform[] patrolPoints;

    //当前存活的怪，回收是从这里摘
    private readonly List<GameObject> _alive = new();

    public int AliveCount => _alive.Count;

    void OnEnable()
    {
        EventBus.Subscribe<MonsterDeadEvent>(OnMonsterDead);
    }

    void OnDisable()
    {
        EventBus.Unsubscribe<MonsterDeadEvent>(OnMonsterDead);
    }

    // 死亡怪已经回池，必须从存活表摘取：
    // 不然RecycleAll 会把已回收的怪在回收一次，PoolManager 判断【不属于任何池子】直接Destroy
    void OnMonsterDead(MonsterDeadEvent e)
    {
        _alive.Remove(e.Monster);
        PrintStats();
    }

    void Start()
    {
        if (spawnOnStart) SpawnBatch(spawnCount);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1)) SpawnBatch(1);
        if (Input.GetKeyDown(KeyCode.F2)) RecycleOne();
        if (Input.GetKeyDown(KeyCode.F3)) RecycleAll();
        if (Input.GetKeyDown(KeyCode.F4)) PrintStats();
    }

    public void SpawnBatch(int count)
    {
        for (int i = 0; i < count; i++) SpawnOne();
    }
    
    // 只专心生成一个，批量的功能拆出去了
    public GameObject SpawnOne()
    {
        if(monsterPrefab == null || PoolManager.Instance == null)
        {
            Debug.LogError("[Spawner] prefab 或 PoolManager 为空");
            return null;
        }

        GameObject monster  = PoolManager.Instance.Spawn(monsterPrefab);
        if(monster == null) return null;

        // 池对象带着上一轮的位置/旋转，出生点必须重设
        monster.transform.SetPositionAndRotation(PickSpawnPoint().position,Quaternion.identity);

        // prefab 存不了场景引用，巡逻点只能生成后注入
        MonsterController controller = monster.GetComponent<MonsterController>();
        if(controller != null && patrolPoints != null && patrolPoints.Length > 0)
        {
            controller.SetPatrolPoints(patrolPoints);
        }

        _alive.Add(monster);
        PrintStats();
        return monster;
    }

    public void RecycleOne()
    {
        if (_alive.Count == 0) return;
        Recycle(_alive[^1]);
        PrintStats();
    }

    public void Recycle(GameObject monster)
    {
        if (monster == null) return;

        //倒叙回收，这样不会漏收
        if (!_alive.Remove(monster))
        {
            Debug.LogWarning($"[Spawner] {monster.name} 不归本生成器管，忽略");
            return;
        }
        PoolManager.Instance.Recycle(monster);
    }

    // 
    public void RecycleAll()
    {
        // 倒序回收，回收过程会改集合
        for(int i = _alive.Count -1; i >= 0; i--)
        {
            PoolManager.Instance.Recycle(_alive[i]);
        }
        // .Instance.Recycle只是放入对象池，失活，并没有删除，_alive引用任然存在
        _alive.Clear();
        PrintStats();
    }

    void PrintStats()
    {
        if (PoolManager.Instance.TryGetStats(monsterPrefab, out int total, out int active, out int idle))
        {
            Debug.Log($"[Spawner] total={total} active={active} idle={idle} | 记录存活={_alive.Count}");
        }
        else
        {
            Debug.Log("[Spawner] 池还没创建");
        }
    }

    Transform PickSpawnPoint()
    {
        if (spawnPoints == null || spawnPoints.Length == 0) return transform;
        return spawnPoints[Random.Range(0, spawnPoints.Length)];
    }
}
