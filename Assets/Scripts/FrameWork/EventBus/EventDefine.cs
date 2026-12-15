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