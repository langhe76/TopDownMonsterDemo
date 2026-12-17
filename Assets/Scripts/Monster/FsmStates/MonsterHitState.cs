using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterHitState : FsmStateBase<MonsterState>
{
    private readonly MonsterController _monster;

    public MonsterHitState(MonsterController monster)
    {
        StateType = MonsterState.Hit;
        _monster = monster;
    }

    public override void Enter()
    {
        _monster.StopMove();
        _monster.StateTimer = _monster.hitDuration;
    }

    public override void Update()
    {
        _monster.StateTimer -= Time.deltaTime;
        if(_monster.StateTimer >= 0f)
        {
            return;
        }

        ownnerMachine.ChangeState(_monster.Target != null ? MonsterState.Chase : MonsterState.Patrol);

    }

    public override void Exit(){}
}
