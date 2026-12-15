using UnityEngine;

/// <summary>
/// 一次性冒烟测试：挂在任意空物体上，Play 后只看 Console 三行
/// 跑通后可删，或留作回归用
/// </summary>
public class EventBusSmokeTest : MonoBehaviour
{
    private int _moveCount;
    private int _attackCount;

    private void OnEnable()
    {
        EventBus.Subscribe<MoveInputEvent>(OnMove);
        EventBus.Subscribe<AttackInputEvent>(OnAttack);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<MoveInputEvent>(OnMove);
        EventBus.Unsubscribe<AttackInputEvent>(OnAttack);
    }

    private void Start()
    {
        Debug.Log("=== 冒烟1：订阅后发布 ===");
        EventBus.Publish(new MoveInputEvent { Direction = Vector2.right });
        EventBus.Publish(new AttackInputEvent { Pressed = true });

        Debug.Log("=== 冒烟2：注销 Move 后再发布 ===");
        EventBus.Unsubscribe<MoveInputEvent>(OnMove);
        EventBus.Publish(new MoveInputEvent { Direction = Vector2.up });
        EventBus.Publish(new AttackInputEvent { Pressed = true });

        Debug.Log($"=== 结果：Move {_moveCount} 次（预期 1），Attack {_attackCount} 次（预期 2）===");
    }

    private void OnMove(MoveInputEvent e)
    {
        _moveCount++;
        Debug.Log($"[SmokeTest] 收到移动：{e.Direction}");
    }

    private void OnAttack(AttackInputEvent e)
    {
        _attackCount++;
        Debug.Log($"[SmokeTest] 收到攻击：{e.Pressed}");
    }
}