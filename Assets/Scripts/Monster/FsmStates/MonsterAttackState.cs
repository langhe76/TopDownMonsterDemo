using UnityEngine;

public class MonsterAttackState : FsmStateBase<MonsterState>
{
    private readonly MonsterController _monster;

    public MonsterAttackState(MonsterController monster)
    {
        StateType = MonsterState.Attack;
        _monster = monster;
    }

    public override void Enter()
    {
        // Exit和Enter都StopMove给Player更多逃跑时间？
        _monster.StopMove();
        _monster.StateTimer = _monster.attackDuration;
        _monster.AttackCooldownTimer = _monster.attackCooldown;

        Debug.Log("怪物：触发攻击");
        HitPlayer();
    }

    // 攻击瞬间只判一次，和玩家攻击一致，不放进 Update 每帧打
    private void HitPlayer()
    {
        Collider2D[] htis = Physics2D.OverlapCircleAll(_monster.transform.position, _monster.attackRange);
        for(int i = 0; i < htis.Length; i++)
        {
            PlayerController player = htis[i].GetComponentInParent<PlayerController>();
            if(player != null)
            {
                EventBus.Publish(new PlayerHitEvent { Damage = _monster.attackDamage});
                return;
            }
        } 
    }

    public override void Update()
    {
        _monster.StateTimer -= Time.deltaTime;
        if(_monster.StateTimer <= 0)
        {
            if(_monster.Target != null)
            {
                float distance = Vector2.Distance(_monster.transform.position,_monster.Target.position);
                ownnerMachine.ChangeState(distance <= _monster.attackRange ? MonsterState.Attack : MonsterState.Chase);
            }
            else
            {
                ownnerMachine.ChangeState(MonsterState.Patrol);
            }
        }
    }

    public override void Exit() { }
}
