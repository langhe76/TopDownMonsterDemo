using UnityEngine;
/// <summary>
/// 池对象接口：
/// </summary>
public interface IPoolable
{
    /// <summary>
    /// 取出时调用，
    /// **实现者要在这里把「每次 spawn 都要归零的状态」全部复位**
    /// </summary>
    void OnSpawn();
    /// <summary>
    /// 回收时调用
    /// </summary>
    void OnRecycle();
}
