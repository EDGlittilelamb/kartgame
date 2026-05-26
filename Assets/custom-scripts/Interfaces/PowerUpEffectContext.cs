using UnityEngine;

/// <summary>
/// 道具效果执行上下文 - 为效果策略提供所需的车辆和运行时信息。
/// </summary>
public class PowerUpEffectContext
{
    /// <summary>
    /// 当前车辆控制器引用
    /// </summary>
    public IVehicleController Vehicle { get; private set; }

    /// <summary>
    /// 车辆的刚体引用
    /// </summary>
    public Rigidbody Rigidbody { get; private set; }

    /// <summary>
    /// 当前效果持续时间
    /// </summary>
    public float Duration { get; private set; }

    /// <summary>
    /// 是否处于旋转状态
    /// </summary>
    public bool IsSpinning { get; set; }

    /// <summary>
    /// 是否处于反转状态
    /// </summary>
    public bool IsReversed { get; set; }

    /// <summary>
    /// 是否处于加速状态
    /// </summary>
    public bool IsBoosted { get; set; }

    public PowerUpEffectContext(IVehicleController vehicle, Rigidbody rigidbody)
    {
        Vehicle = vehicle;
        Rigidbody = rigidbody;
    }

    /// <summary>
    /// 更新效果持续时间（每次应用新道具时调用）
    /// </summary>
    public void SetDuration(float duration)
    {
        Duration = duration;
    }

    /// <summary>
    /// 重置所有效果状态标志和物理状态。
    /// 在 StopAllCoroutines() 之前调用，因为被中断的协程不会执行清理代码。
    /// </summary>
    public void ResetAllEffects()
    {
        // 停止旋转时清除刚体角速度
        if (IsSpinning && Rigidbody != null)
        {
            Rigidbody.angularVelocity = Vector3.zero;
        }

        // 加速效果被中断时恢复电机力
        if (IsBoosted && Vehicle != null)
        {
            Vehicle.MotorForce = Vehicle.OriginalMotorForce;
        }

        // 重置所有状态标志
        IsSpinning = false;
        IsReversed = false;
        IsBoosted = false;
    }
}
