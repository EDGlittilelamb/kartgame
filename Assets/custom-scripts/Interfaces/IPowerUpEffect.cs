using System.Collections;

/// <summary>
/// 道具效果策略接口 - 所有道具效果必须实现此接口。
/// 使用策略模式，新增道具类型只需实现此接口，无需修改现有代码。
/// </summary>
public interface IPowerUpEffect
{
    /// <summary>
    /// 执行道具效果的协程。效果结束后协程自动退出。
    /// </summary>
    /// <param name="context">效果执行上下文，提供车辆和状态信息</param>
    IEnumerator Execute(PowerUpEffectContext context);
}
