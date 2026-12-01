using UnityEngine;
/// <summary>
/// 池对象接口：
/// </summary>
public interface IPoolable
{
    /// <summary>
    /// 取出时调用
    /// </summary>
    void OnSpaw();
    /// <summary>
    /// 回收时调用
    /// </summary>
    void OnRecycle();
}
