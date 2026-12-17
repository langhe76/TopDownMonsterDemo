using UnityEngine;
/// <summary>
/// 事件定义集中放着，只增不改语义
/// </summary>
//移动输入： 方向已经归一化
public struct MoveInputEvent
{
    public Vector2 Direction;
}

public struct AttackInputEvent
{
    public bool Pressed;
}

//受击：发布方不限（关务攻击/H键调试），扣多少由发布方给
public struct PlayerHitEvent
{
    public int Damage;
}

public struct MonsterDeadEvent
{
    public GameObject Monster;
}