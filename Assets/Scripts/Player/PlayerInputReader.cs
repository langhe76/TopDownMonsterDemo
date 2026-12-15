using UnityEngine;

/// <summary>
/// 输入采集层：只负责读输入并广播，不持有任何角色状态
/// </summary>
public class PlayerInputReader : MonoBehaviour
{
    private void Update()
    {
        Vector2 move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        EventBus.Publish(new MoveInputEvent { Direction = move });

        if(Input.GetMouseButton(0))
        {
            EventBus.Publish(new AttackInputEvent { Pressed = true });
        }

        // 测试用：模拟玩家受击，正式战斗接入后删
        if(Input.GetKeyDown(KeyCode.H))
        {
            EventBus.Publish(new PlayerHitEvent { Damage = 1 });
        }
    }
}
