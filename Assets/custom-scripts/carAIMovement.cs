// credit: https://github.com/coderDarren/Unity3D-Cars

using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

/// <summary>
/// AI 车辆控制器 - 直接继承 ML-Agents 的 Agent，通过组合 VehiclePhysics 获取车辆物理功能。
///
/// 架构设计：
///   - 继承 Agent 是 ML-Agents 框架的硬性要求（Agent 继承 MonoBehaviour）
///   - 由于 C# 单继承限制，无法同时继承 Agent 和 VehicleBase
///   - 通过内部持有 VehiclePhysics 组合类，完全复用与 VehicleBase 相同的物理逻辑
///   - 不需要动态 AddComponent 桥接组件，ML-Agents 方法直接在本类中实现
/// </summary>
public class carAIMovement : Agent, IVehicleController
{
    // --- WheelCollider 引用（Inspector 中赋值，与原 carAIMovement 字段一致） ---
    public WheelCollider frontDriverW, frontPassengerW;
    public WheelCollider rearDriverW, rearPassengerW;

    // --- 轮胎视觉 Transform 引用 ---
    public Transform frontDriverT, frontPassengerT;
    public Transform rearDriverT, rearPassengerT;

    // --- 车辆参数 ---
    [Header("车辆参数")]
    [Tooltip("最大转向角度（度）")]
    public float maxSteerAngle = 15f;

    [Tooltip("电机驱动力（扭矩）")]
    public float motorForce = 500f;

    // --- ScriptableObject 配置（可选） ---
    [Header("配置（可选）")]
    [Tooltip("车辆配置 ScriptableObject，如未设置则使用上面的值")]
    public VehicleConfig vehicleConfig;

    // --- 组合的物理引擎 ---
    private VehiclePhysics m_physics;

    // --- AI 输入提供者 ---
    private AIInputProvider m_aiInputProvider;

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

    // ===== Unity 生命周期 =====

    public override void Initialize()
    {
        // 应用 ScriptableObject 配置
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

        // 创建 AI 输入提供者
        m_aiInputProvider = new AIInputProvider();
    }

    /// <summary>
    /// 获取物理引擎引用（供道具系统使用）
    /// </summary>
    public VehiclePhysics GetPhysics()
    {
        return m_physics;
    }

    /// <summary>
    /// 获取 AI 输入提供者引用
    /// </summary>
    public AIInputProvider GetAIInputProvider()
    {
        return m_aiInputProvider;
    }

    // ===== 物理驱动 =====
    // 注意：绝对不能定义 FixedUpdate()！
    // ML-Agents 的 Agent.FixedUpdate() 负责触发决策周期（RequestDecision），
    // 如果在此处定义 FixedUpdate() 就会隐藏父类的实现（Unity 消息系统按最派生类调用），
    // 导致 Agent 的决策循环被跳过，OnActionReceived 永远不会被调用。

    /// <summary>
    /// 每帧从 AI 输入提供者读取最新输入值并驱动物理引擎。
    /// 使用 Update() 而非 FixedUpdate()，确保不与 Agent.FixedUpdate() 冲突。
    /// OnActionReceived 设置的动作值会持续到下一次决策前，Update 能正确读到最新值。
    /// </summary>
    private void Update()
    {
        if (m_aiInputProvider != null && m_physics != null)
        {
            m_physics.HorizontalInput = m_aiInputProvider.GetHorizontalInput();
            m_physics.VerticalInput   = m_aiInputProvider.GetVerticalInput();
            m_physics.PhysicsUpdate();
        }
    }

    // ===== ML-Agents 接口实现 =====

    /// <summary>
    /// 接收 ML-Agents 决策输出，转换为车辆输入
    /// </summary>
    public override void OnActionReceived(ActionBuffers actions)
    {
        if (m_aiInputProvider == null) return;

        // 从连续动作中获取转向和油门
        float steer    = actions.ContinuousActions[0]; // [-1, 1] 转向
        float throttle = actions.ContinuousActions[1]; // [-1, 1] 油门

        m_aiInputProvider.SetInput(steer, throttle);
    }

    /// <summary>
    /// 键盘控制的 AI 模式（用于编辑器测试/演示）
    /// </summary>
    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var continuousActions = actionsOut.ContinuousActions;
        continuousActions[0] = Input.GetAxis("Horizontal");
        continuousActions[1] = -Input.GetAxis("Vertical");
    }

    /// <summary>
    /// 收集观测量供 ML-Agents 训练使用
    /// </summary>
    public override void CollectObservations(VectorSensor sensor)
    {
        // 车辆自身状态
        sensor.AddObservation(transform.position);
        sensor.AddObservation(transform.forward);
        sensor.AddObservation(GetComponent<Rigidbody>().velocity);
    }

    /// <summary>
    /// 回合开始时重置状态
    /// </summary>
    public override void OnEpisodeBegin()
    {
        // 重置输入
        if (m_aiInputProvider != null)
        {
            m_aiInputProvider.SetInput(0f, 0f);
        }

        // 停止驱动
        if (m_physics != null)
        {
            m_physics.StopDriving();
        }
    }

    // ===== 辅助方法 =====

    /// <summary>
    /// 外部直接设置 AI 输入（供脚本控制使用，绕过 ML-Agents 决策）
    /// </summary>
    public void SetAIInput(float horizontal, float vertical)
    {
        if (m_aiInputProvider != null)
        {
            m_aiInputProvider.SetInput(horizontal, vertical);
        }
    }
}
