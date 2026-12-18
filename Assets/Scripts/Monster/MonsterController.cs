using UnityEngine;


[RequireComponent(typeof(Rigidbody2D))]
public class MonsterController : MonoBehaviour, IPoolable
{
    [Header("基础属性")]
    public float moveSpeed = 3f;
    public float detectRange = 5f;
    public float attackRange = 1.5f;
    public float attackDuration = 0.4f;
    public float attackCooldown = 1f;

    [Header("战斗参数配置")]
    public int maxHp = 3;
    public float hitDuration = 0.25f;
    public int attackDamage = 1;

    [Header("巡逻配置")]
    public Transform[] patrolPoints;  //巡逻路径点
    public float patrolWaitTime = 1f; //到达后停留时间

    //公共组件
    public Rigidbody2D Rb {get; private set;}
    public FsmStateMachine<MonsterState> Fsm {get; private set;}

    //运行时数据
    public Transform Target {get; private set;}
    public int CurrentPatrolIndex {get; set;}
    public float StateTimer {get; set;}
    public float AttackCooldownTimer {get; set;}
    public int CurrentHp {get; private set;}

    // 所有怪物共用一份玩家引用，避免 N 只怪每帧各查一次 FindWithTag
    private static Transform _playerCache;


    void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        Rb.gravityScale = 0;
        Rb.freezeRotation = true;

        InitFsm();
        CurrentHp = maxHp;   // 场景里手摆的怪不走OnSpawn ，这里兜底

    }

    void InitFsm()
    {
        Fsm = new FsmStateMachine<MonsterState>();

        Fsm.RegisterState(new MonsterPatrolState(this));
        Fsm.RegisterState(new MonsterChaseState(this));
        Fsm.RegisterState(new MonsterAttackState(this));
        Fsm.RegisterState(new MonsterHitState(this));
    }

    // 只给「手动摆在场景里、不走对象池」的怪用；池对象靠 OnSpawn 进状态
    void Start()
    {
        Fsm.ChangeState(MonsterState.Patrol);
    }

    void Update()
    {
        if(AttackCooldownTimer > 0)
        {
            AttackCooldownTimer -= Time.deltaTime;
        }

        //每帧检查，检查玩家是否在范围内
        DetectTarget();

        Fsm.Update();
    }

    // ---------------- IPoolable ----------------

    public void OnSpawn()
    {
        // 1. 清零：复用对象身上留着的全是上一轮的状态
        Target = null;
        CurrentPatrolIndex = 0;
        StateTimer = 0f;
        AttackCooldownTimer = 0f;
        CurrentHp = maxHp;
        Rb.velocity = Vector2.zero;

        // 2. 强制重进 Patrol：回收时怪多半停在 Patrol，普通 ChangeState 会被同状态拦截、Enter 不执行
        Fsm.ForceReenter(MonsterState.Patrol);
    }

    public void OnRecycle()
    {
        StopMove();
        Target = null;
        StateTimer = 0f;
        AttackCooldownTimer = 0f;
    }

    // ---------------- 内部逻辑 ----------------

    void DetectTarget()
    {
        if(Target == null)
        {
            if(_playerCache == null)
            {
                GameObject player = GameObject.FindWithTag("Player");
                if(player == null)
                {
                    return;
                }
                _playerCache = player.transform;
            }
            Target = _playerCache;
        }

        float distance = Vector2.Distance(transform.position,Target.position);

        if(distance > detectRange)
        {
            Target = null;
        }

        
    }

    // 受击入口：扣血、没死进 Hit，死了直接回池
    public void TakeDamage(int damage)
    {
        if(CurrentHp <= 0)
        {
            return;
        }

        CurrentHp = Mathf.Max(0,CurrentHp - damage);
        Debug.Log($"[Monster] {name} 受击，剩余血量 {CurrentHp}");

        if(CurrentHp == 0)
        {
            EventBus.Publish(new MonsterDeadEvent{ Monster = gameObject} );
            PoolManager.Instance.Recycle(gameObject);
            return;
        }

        // 连击也能重进受击：同状态普通 ChangeState 会被拦，Enter 不重跑
        Fsm.ForceReenter(MonsterState.Hit);
    }

    // 追击，朝目标移动
    public void MoveToTarget(Vector2 targetPo)
    {
        Vector2 direction = (targetPo - (Vector2)transform.position).normalized;
        Rb.velocity = direction*moveSpeed;
    }

    public void StopMove()
    {
        Rb.velocity = Vector2.zero;
    }

    // prefab 里存不了场景对象引用，巡逻点由 Spawner 生成后注入
    public void SetPatrolPoints(Transform[] points)
    {
        patrolPoints = points;
        CurrentPatrolIndex = 0;
    }

    public Transform GetCurrentPatrolPoint()
    {
        // 防御性措施，判空
        if(patrolPoints == null || patrolPoints.Length == 0)
        {
            return transform;
        }
        return patrolPoints[CurrentPatrolIndex];
    }

    public void SwitchToNextPatrolPoint()
    {
        if(patrolPoints == null || patrolPoints.Length == 0) return;
        CurrentPatrolIndex = (CurrentPatrolIndex + 1) % patrolPoints.Length;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(transform.position, detectRange);
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position, attackRange);
    }



}
