using UnityEngine;
/// <summary>
/// 怪物巡逻状态类
/// </summary>
public class MonsterPatrolState : FsmStateBase<MonsterState>
{
    private readonly MonsterController _monster;
    private float _waitTimer;

    public MonsterPatrolState(MonsterController monster)
    {
        StateType = MonsterState.Patrol;
        _monster = monster;
    }

    public override void Enter()
    {
        _waitTimer = _monster.patrolWaitTime;
    }

    public override void Update()
    {
        if(_monster.Target != null)
        {
            ownnerMachine.ChangeState(MonsterState.Chase);
            return;
        }

        Transform targetPoint  = _monster.GetCurrentPatrolPoint();
        float distance = Vector2.Distance(_monster.transform.position, targetPoint.position);

        if(distance > 0.1f)
        {
            _monster.MoveToTarget(targetPoint.position);

        }
        else
        {
            _waitTimer -= Time.deltaTime;
            if(_waitTimer <= 0)
            {
                _monster.SwitchToNextPatrolPoint();
                _waitTimer = _monster.patrolWaitTime;
            }
        }
    }

    public override void Exit()
    {
        _monster.StopMove();
    }
}



































