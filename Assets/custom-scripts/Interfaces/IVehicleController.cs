/// <summary>
/// 车辆控制器接口 - 定义车辆控制的核心契约。
/// 供道具系统、输入系统等模块引用，降低耦合度。
/// </summary>
public interface IVehicleController
{
    /// <summary>
    /// 当前电机力（可被道具修改，如加速效果）
    /// </summary>
    float MotorForce { get; set; }

    /// <summary>
    /// 原始电机力（用于恢复道具效果）
    /// </summary>
    float OriginalMotorForce { get; }

    /// <summary>
    /// 最大转向角度
    /// </summary>
    float MaxSteerAngle { get; }
}
