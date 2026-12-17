using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("移动速度")]
    public float moveSpeed = 5f;

    [Header("攻击参数")]
    public float attackDuration = 0.3f;
    public float attackCoolDown = 0.5f;
    public int attackDamage = 1;
    public float attackRadius = 1.8f;

    [Header("受击参数")]
    public float hitDuration = 0.2f;

    public Rigidbody2D Rb {get; private set;}

    public FsmStateMachine<PlayerState> Fsm {get; private set;}

    public Vector2 MoveInput {get; private set;}
    public float AttackCoolDownTimer {get; set;}
    public float StateTimer {get; set;}

    void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        Rb.gravityScale = 0;
        Rb.freezeRotation = true;

        InitFsm();
    }

    void InitFsm()
    {
        Fsm = new FsmStateMachine<PlayerState>();

        Fsm.RegisterState(new PlayerIdleState(this));
        Fsm.RegisterState(new PlayerRunState(this));
        Fsm.RegisterState(new PlayerAttackState(this));
        Fsm.RegisterState(new PlayerHitState(this));
    }

    //启用执行一次
    // 订阅写在 OnEnable：物体禁用/启用一轮，订阅关系跟着走，不会留悬空回调
    void OnEnable()
    {
        EventBus.Subscribe<MoveInputEvent>(OnMoveInput);
        EventBus.Subscribe<AttackInputEvent>(OnAttackInput);
        EventBus.Subscribe<PlayerHitEvent>(OnPlayerHit);
    }

    void OnDisable()
    {        EventBus.Unsubscribe<MoveInputEvent>(OnMoveInput);
        EventBus.Unsubscribe<AttackInputEvent>(OnAttackInput);
        EventBus.Unsubscribe<PlayerHitEvent>(OnPlayerHit);
    }

    void Start()
    {
        Fsm.ChangeState(PlayerState.Idle);
    }

    void Update()
    {
        //这里不再采集输入，只跑“计时+状态机”
        // GatherInput();

        if(AttackCoolDownTimer > 0)
            AttackCoolDownTimer -= Time.deltaTime;
        Fsm.Update();
        
    }

    // void GatherInput()
    // {
    //     float horizontal = Input.GetAxisRaw("Horizontal");
    //     float vertical = Input.GetAxisRaw("Vertical");
    //     MoveInput = new Vector2(horizontal,vertical).normalized;
    
    //     if(Input.GetMouseButton(0) && AttackCoolDownTimer <= 0 && 
    //     Fsm.CurrentStateType != PlayerState.Hit)
    //     {
    //         Fsm.ChangeState(PlayerState.Attack);
    //     }

    //     // 测试用，模拟受击
    //     if (Input.GetKeyDown(KeyCode.H))
    //     {
    //         TakeDamage();
    //     }
    // }

    //-----------------------事件回调 ------------------------
    void OnMoveInput(MoveInputEvent e)
    {
        MoveInput = e.Direction;
    }

    void OnAttackInput(AttackInputEvent e)
    {
        if(!e.Pressed)
        {
            return;
        }
        if(AttackCoolDownTimer > 0)
        {
            return;
        }
        if(Fsm.CurrentStateType == PlayerState.Hit)
        {
            return;
        }

        Fsm.ChangeState(PlayerState.Attack);
    }

    void OnPlayerHit(PlayerHitEvent e)
    {
        TakeDamage();
    }

   // ---------------新增事件回调替换GatherInput（）-------------

    public void TakeDamage()
    {
        Fsm.ChangeState(PlayerState.Hit);
    }

    public void Move()
    {
        Rb.velocity = MoveInput*moveSpeed;
    }

    public void StopMove()
    {
        Rb.velocity = Vector2.zero;
    }
}
