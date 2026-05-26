// credit: https://github.com/coderDarren/Unity3D-Cars

using UnityEngine;

/// <summary>
/// 车辆物理控制 MonoBehaviour 基类 - 通过组合 VehiclePhysics 提供共享物理逻辑。
///
/// 架构设计：
///   - VehicleBase（本类）= MonoBehaviour 壳，负责 Inspector 字段绑定和生命周期
///   - VehiclePhysics        = 纯 C# 引擎，封装所有实际的物理控制逻辑
///   - carMovement (玩家) 继承本类
///   - carAIMovement (AI)  继承 Agent，同样内部持有 VehiclePhysics
///
/// 这种组合架构避免了 C# 单继承限制，让玩家车和 AI 车都能使用相同的物理逻辑。
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public abstract class VehicleBase : MonoBehaviour, IVehicleController
{
    // --- WheelCollider 引用（Inspector 中赋值） ---
    public WheelCollider frontDriverW, frontPassengerW;
    public WheelCollider rearDriverW, rearPassengerW;

    // --- 轮胎视觉 Transform 引用（Inspector 中赋值） ---
    public Transform frontDriverT, frontPassengerT;
    public Transform rearDriverT, rearPassengerT;

    // --- 车辆参数（Inspector 中赋值，默认值与原代码一致） ---
    [Header("车辆参数")]
    [Tooltip("最大转向角度（度）")]
    public float maxSteerAngle = 15f;

    [Tooltip("电机驱动力（扭矩）")]
    public float motorForce = 500f;

    // --- ScriptableObject 配置（可选） ---
    [Header("配置（可选）")]
    [Tooltip("车辆配置 ScriptableObject，如未设置则使用上面的值")]
    public VehicleConfig vehicleConfig;

    // --- 输入提供者（策略模式注入） ---
    protected IInputProvider m_inputProvider;

    // --- 组合的物理引擎 ---
    protected VehiclePhysics m_physics;

    // ===== IVehicleController 实现（委托给 m_physics） =====

    public float MotorForce
    {
        get { return m_physics != null ? m_physics.MotorForce : motorForce; }
        set { if (m_physics != null) m_physics.MotorForce = value; motorForce = value; }
    }

    public float OriginalMotorForce
    {
        get { return m_physics != null ? m_physics.OriginalMotorForce : motorForce; }
    }

    public float MaxSteerAngle
    {
        get { return m_physics != null ? m_physics.MaxSteerAngle : maxSteerAngle; }
    }

    // ===== 输入提供者注入 =====

    /// <summary>
    /// 注入输入提供者，支持运行时切换输入源
    /// </summary>
    public void SetInputProvider(IInputProvider provider)
    {
        m_inputProvider = provider;
    }

    // ===== 生命周期 =====

    protected virtual void Awake()
    {
        // 应用 ScriptableObject 配置覆盖
        if (vehicleConfig != null)
        {
            maxSteerAngle = vehicleConfig.maxSteerAngle;
            motorForce = vehicleConfig.motorForce;
        }

        // 初始化组合物理引擎
        m_physics = new VehiclePhysics();
        m_physics.Initialize(
            frontDriverW, frontPassengerW, rearDriverW, rearPassengerW,
            frontDriverT, frontPassengerT, rearDriverT, rearPassengerT,
            maxSteerAngle, motorForce);
    }

    protected virtual void FixedUpdate()
    {
        GetInput();
        m_physics.PhysicsUpdate();
    }

    // ===== 由子类实现 =====

    /// <summary>
    /// 获取当前帧的输入值。子类必须实现此方法。
    /// 负责读取 IInputProvider 并设置 m_physics 的 HorizontalInput/VerticalInput。
    /// </summary>
    protected abstract void GetInput();

    // ===== 公共辅助方法 =====

    /// <summary>
    /// 获取物理引擎引用（供道具系统使用）
    /// </summary>
    public VehiclePhysics GetPhysics()
    {
        return m_physics;
    }

    /// <summary>
    /// 保存当前电机力作为恢复基准
    /// </summary>
    public void StoreOriginalMotorForce()
    {
        m_physics.StoreOriginalMotorForce();
    }

    /// <summary>
    /// 恢复电机力到基准值
    /// </summary>
    public void RestoreMotorForce()
    {
        m_physics.RestoreMotorForce();
    }
}
