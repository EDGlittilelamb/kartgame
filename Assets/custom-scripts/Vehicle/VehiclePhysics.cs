// credit: https://github.com/coderDarren/Unity3D-Cars

using UnityEngine;

/// <summary>
/// 车辆物理引擎 - 纯 C# 类，封装所有共享的车辆物理控制逻辑。
///
/// 设计说明：
/// 由于 C# 不支持多重继承，carAIMovement 需要同时继承 Agent(MonoBehaviour)
/// 和获取车辆物理功能，因此采用组合模式：
///   - VehicleBase（被 carMovement 继承）内部持有 VehiclePhysics
///   - carAIMovement（继承 Agent）内部持有 VehiclePhysics
/// 这样可以完全消除代码重复，且不限制基类选择。
/// </summary>
public class VehiclePhysics
{
    // --- 外部注入的组件引用 ---
    private WheelCollider m_frontDriverW;
    private WheelCollider m_frontPassengerW;
    private WheelCollider m_rearDriverW;
    private WheelCollider m_rearPassengerW;

    private Transform m_frontDriverT;
    private Transform m_frontPassengerT;
    private Transform m_rearDriverT;
    private Transform m_rearPassengerT;

    // --- 车辆参数 ---
    private float m_maxSteerAngle;
    private float m_motorForce;
    private float m_originalMotorForce;

    // --- 内部状态 ---
    private float m_horizontalInput;
    private float m_verticalInput;
    private float m_steeringAngle;
    private bool m_initialized;

    // ===== 属性访问 =====

    /// <summary>
    /// 当前电机力（可被道具修改）
    /// </summary>
    public float MotorForce
    {
        get { return m_motorForce; }
        set { m_motorForce = value; }
    }

    /// <summary>
    /// 原始电机力（道具效果恢复用）
    /// </summary>
    public float OriginalMotorForce
    {
        get { return m_originalMotorForce; }
    }

    /// <summary>
    /// 最大转向角度
    /// </summary>
    public float MaxSteerAngle
    {
        get { return m_maxSteerAngle; }
    }

    /// <summary>
    /// 当前水平输入
    /// </summary>
    public float HorizontalInput
    {
        get { return m_horizontalInput; }
        set { m_horizontalInput = value; }
    }

    /// <summary>
    /// 当前垂直输入
    /// </summary>
    public float VerticalInput
    {
        get { return m_verticalInput; }
        set { m_verticalInput = value; }
    }

    /// <summary>
    /// 是否已初始化
    /// </summary>
    public bool Initialized
    {
        get { return m_initialized; }
    }

    // ===== 初始化 =====

    /// <summary>
    /// 使用 WheelCollider 和 Transform 引用初始化物理引擎
    /// </summary>
    public void Initialize(
        WheelCollider frontDriverW, WheelCollider frontPassengerW,
        WheelCollider rearDriverW, WheelCollider rearPassengerW,
        Transform frontDriverT, Transform frontPassengerT,
        Transform rearDriverT, Transform rearPassengerT,
        float maxSteerAngle, float motorForce)
    {
        m_frontDriverW    = frontDriverW;
        m_frontPassengerW = frontPassengerW;
        m_rearDriverW     = rearDriverW;
        m_rearPassengerW  = rearPassengerW;
        m_frontDriverT    = frontDriverT;
        m_frontPassengerT = frontPassengerT;
        m_rearDriverT     = rearDriverT;
        m_rearPassengerT  = rearPassengerT;
        m_maxSteerAngle   = maxSteerAngle;
        m_motorForce       = motorForce;
        m_originalMotorForce = motorForce;
        m_initialized = true;
    }

    /// <summary>
    /// 应用 ScriptableObject 配置覆盖参数
    /// </summary>
    public void ApplyConfig(VehicleConfig config)
    {
        if (config != null)
        {
            m_maxSteerAngle  = config.maxSteerAngle;
            m_motorForce     = config.motorForce;
            m_originalMotorForce = config.motorForce;
        }
    }

    // ===== 物理控制方法 =====

    /// <summary>
    /// 执行完整的物理更新帧：转向 → 加速 → 同步轮胎视觉
    /// </summary>
    public void PhysicsUpdate()
    {
        if (!m_initialized) return;

        Steer();
        Accelerate();
        UpdateWheelPoses();
    }

    /// <summary>
    /// 根据水平输入设置前轮转向角度
    /// </summary>
    public void Steer()
    {
        if (!m_initialized) return;

        m_steeringAngle = m_maxSteerAngle * m_horizontalInput;
        m_frontDriverW.steerAngle    = m_steeringAngle;
        m_frontPassengerW.steerAngle = m_steeringAngle;
    }

    /// <summary>
    /// 根据垂直输入设置前轮扭矩
    /// </summary>
    public void Accelerate()
    {
        if (!m_initialized) return;

        float torque = m_verticalInput * m_motorForce;
        m_frontDriverW.motorTorque    = torque;
        m_frontPassengerW.motorTorque = torque;
    }

    /// <summary>
    /// 停止驱动（设置扭矩为零）
    /// </summary>
    public void StopDriving()
    {
        if (!m_initialized) return;

        m_frontDriverW.motorTorque    = 0f;
        m_frontPassengerW.motorTorque = 0f;
    }

    /// <summary>
    /// 同步所有轮胎的视觉模型到物理碰撞体位置
    /// </summary>
    public void UpdateWheelPoses()
    {
        if (!m_initialized) return;

        UpdateWheelPose(m_frontDriverW,    m_frontDriverT);
        UpdateWheelPose(m_frontPassengerW, m_frontPassengerT);
        UpdateWheelPose(m_rearDriverW,     m_rearDriverT);
        UpdateWheelPose(m_rearPassengerW,  m_rearPassengerT);
    }

    /// <summary>
    /// 同步单个轮胎的视觉模型到物理碰撞体位置
    /// </summary>
    private void UpdateWheelPose(WheelCollider collider, Transform visualTransform)
    {
        Vector3 pos = visualTransform.position;
        Quaternion rot = visualTransform.rotation;

        collider.GetWorldPose(out pos, out rot);

        visualTransform.position = pos;
        visualTransform.rotation = rot;
    }

    // ===== 道具系统辅助 =====

    /// <summary>
    /// 保存当前电机力作为恢复基准
    /// </summary>
    public void StoreOriginalMotorForce()
    {
        m_originalMotorForce = m_motorForce;
    }

    /// <summary>
    /// 恢复电机力到基准值
    /// </summary>
    public void RestoreMotorForce()
    {
        m_motorForce = m_originalMotorForce;
    }
}
