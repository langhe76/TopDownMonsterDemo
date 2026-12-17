using UnityEngine;
using System.Collections.Generic;

public class PlayerAttackState : FsmStateBase<PlayerState>
{
    private readonly PlayerController _player;

    public PlayerAttackState(PlayerController player)
    {
        StateType = PlayerState.Attack;
        _player = player;
    }

    public override void Enter()
    {
        _player.StopMove();
        _player.StateTimer = _player.attackDuration;
        _player.AttackCoolDownTimer = _player.attackCoolDown;

        HitMonsters();
        Debug.Log("玩家：触发攻击");
    }

    public override void Update()
    {
        _player.StateTimer -= Time.deltaTime;
        if(_player.StateTimer <= 0)
        {
            ownnerMachine.ChangeState(_player.MoveInput.sqrMagnitude > 0.01f ? PlayerState.Run : PlayerState.Idle);
        }
    }

    public override void Exit(){ }

    // 攻击瞬间只判断一次，共计时长为0.3s，每帧判会打出多段伤害
    private void HitMonsters()
    {
        //圆形重叠检测,他只能拿到2D组件，不能直接拿到控制器组件，
        Collider2D[] hits = Physics2D.OverlapCircleAll(_player.transform.position, _player.attackRadius);
        HashSet<MonsterController> damaged = new();

        for(int i = 0; i <= hits.Length; i++)
        {
            MonsterController monster = hits[i].GetComponentInParent<MonsterController>();
            if(monster != null && damaged.Add(monster))
            {
                monster.TakeDamage(_player.attackDamage);
            }
        }
    }
}
