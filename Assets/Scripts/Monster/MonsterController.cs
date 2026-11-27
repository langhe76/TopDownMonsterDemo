using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(Rigidbody2D))]
public class MonsterController : MonoBehaviour
{
    [Header("基础属性")]
    public float moveSpeed = 3f;
    public float detectRange = 5f;
    public float attackRange = 1.5f;
    public float attackDuration = 0.4f;
    public float attackCooldown = 1f;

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

    void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        Rb.gravityScale = 0;
        Rb.freezeRotation = true;

        InitFsm();
    }

    void InitFsm()
    {
        Fsm = new FsmStateMachine<MonsterState>();

        Fsm.RegisterState(new MonsterPatrolState(this));
        Fsm.RegisterState(new MonsterChaseState(this));
        Fsm.RegisterState(new MonsterAttackState(this));
    }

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

    void DetectTarget()
    {
        if(Target == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if(player != null)
            {
                Target = player.transform;
            }
        }

        if(Target == null)
        {
            return;
        }

        float distance = Vector2.Distance(transform.position,Target.position);

        if(distance > detectRange)
        {
            Target = null;
        }

        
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
