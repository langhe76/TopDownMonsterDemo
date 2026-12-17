using UnityEngine;

public class MonsterChaseState : FsmStateBase<MonsterState>
{
    private readonly MonsterController _monster;

    public MonsterChaseState(MonsterController monster)
    {
        StateType = MonsterState.Chase;
        _monster = monster;
    }

    public override void Enter() { }

    public override void Update()
    {
        if(_monster.Target == null)
        {
            ownnerMachine.ChangeState(MonsterState.Patrol);
            return;
        }

        float distance = Vector2.Distance(_monster.transform.position,_monster.Target.position);

        if(distance <= _monster.attackRange && _monster.AttackCooldownTimer <= 0)
        {
            ownnerMachine.ChangeState(MonsterState.Attack);
            return;
        }
        _monster.MoveToTarget(_monster.Target.position);
    }

    public override void Exit()
    {
        _monster.StopMove();
    }
}








