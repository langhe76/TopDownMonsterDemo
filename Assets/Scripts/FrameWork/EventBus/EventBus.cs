using System;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 全局事件总线： 订阅/注销/发布，按事件类型隔离
/// </summary>
public static class EventBus
{
    private static readonly Dictionary<Type, Delegate> Handlers = new();
    
    // 订阅：同一个 handler 重复订阅会被忽略
    /// <summary>
    ///  第一次订阅：字典没有这个 `type`，直接把 `handler` 存进去 → 此时 `existing` 不存在，存入的是单委托；
    ///  后面再来订阅同一个 `T`：拿到 `existing`（可能单、可能已经是多播）；检查这条链里面有没有已经是这个 `handler`；
    ///  没找到重复：`Delegate.Combine(existing, handler)`，生成一条新的委托链，再放回字典
    /// </summary>
    /// <typeparam name="T">事件定义里的事件</typeparam>
    /// <param name="handler"></param>
    public static void Subscribe<T>(Action<T> handler)
    {
        if(handler == null)
        {
            return;
        }

        Type type = typeof(T);

        //专门看找不找得到，即有没有注册，不看值是否为null，Dictionary<Type, Delegate> 这里value可以存null
        // 本意：拿不到就 Handlers[type] = handler =》订阅；拿到存existing，接着处理。
        if(!Handlers.TryGetValue(type, out Delegate existing))
        {
            Handlers[type] = handler;
            return;
        }

        //防御找到type对应的existing，但existing故意存为null
        //订阅量不为空
        if(existing != null && Array.IndexOf(existing.GetInvocationList(), handler) >= 0)
        {
            Debug.LogWarning($"[EventBus] 重复订阅：{type.Name}，已忽略");
            return;
        }

        Handlers[type] = Delegate.Combine(existing, handler);
        
    }
    // 注销：必须传订阅时那个委托实例，new Action(...) 删不掉
    public static void Unsubscribe<T>(Action<T> handler)
    {
        if(handler == null)
        {
            return;
        }

        Type type = typeof(T);

        if(!Handlers.TryGetValue(type, out Delegate exitsting))
        {
            return;
        }

        Delegate left = Delegate.Remove(exitsting, handler);

        if(left == null)
        {
            Handlers.Remove(type);
        }
        else
        {
            Handlers[type] = left;
        }


    }

    // 发布本质就是调用方法。发布是比喻。这里的T当然是事件实例对象，比如new MonsterDeadEvent
    //发布：先快照再遍历，回调里订阅/注销不会抛 InvalidOperationException
    public static void Publish<T>(T evt)
    {
        Type type = typeof(T);

        if(!Handlers.TryGetValue(type, out Delegate existing) || existing == null)
        {
            return;
        }

        Delegate[] snapshot = existing.GetInvocationList();

        for(int i = 0 ; i < snapshot.Length; i++)
        {
            try
            {
                 ((Action<T>)snapshot[i]).Invoke(evt);
            }
            catch (Exception e)
            {
                // 单个订阅者抛异常不能拖垮其余订阅者
                Debug.LogError($"[EventBus] {type.Name} 订阅者回调异常：{e}");
            }
        }
    }

    // 例如切场景 / 重跑 Demo 时清空，避免残留回调
    public static void Clear()
    {
        Handlers.Clear();
    }
}













































