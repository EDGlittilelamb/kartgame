// credit: https://github.com/coderDarren/Unity3D-Cars

using UnityEngine;

/// <summary>
/// 玩家车辆控制器 - 继承 VehicleBase 获取共享物理控制逻辑。
/// 使用 KeyboardInputProvider 从键盘获取输入，并集成道具效果状态。
/// </summary>
public class carMovement : VehicleBase
{
    private PowerUpEffectManager m_effectManager;

    protected override void Awake()
    {
        base.Awake();
        m_effectManager = GetComponent<PowerUpEffectManager>();

        // 必须在 Awake 中创建输入提供者，确保第一帧 FixedUpdate 时 m_inputProvider 不为 null
        // 如果放在 Start 中，第一个 FixedUpdate 会在 Start 之前执行，导致第一帧无输入
        SetInputProvider(new KeyboardInputProvider(m_effectManager));
    }

    /// <summary>
    /// 获取输入 - 委托给注入的 IInputProvider，写入组合物理引擎
    /// </summary>
    protected override void GetInput()
    {
        if (m_inputProvider != null && m_physics != null)
        {
            m_physics.HorizontalInput = m_inputProvider.GetHorizontalInput();
            m_physics.VerticalInput   = m_inputProvider.GetVerticalInput();
        }
    }

    /// <summary>
    /// 获取道具效果管理器引用（供外部系统使用）
    /// </summary>
    public PowerUpEffectManager GetEffectManager()
    {
        return m_effectManager;
    }
}
