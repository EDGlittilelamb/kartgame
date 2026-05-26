using UnityEngine;

/// <summary>
/// 键盘输入提供者 - 从 Unity 旧版输入系统读取键盘/手柄输入。
/// 同时集成道具效果的状态检查（旋转中禁用输入、反转时翻转输入轴）。
/// </summary>
public class KeyboardInputProvider : IInputProvider
{
    private readonly PowerUpEffectManager m_effectManager;

    /// <summary>
    /// 创建键盘输入提供者
    /// </summary>
    /// <param name="effectManager">道具效果管理器，用于检查旋转/反转状态（可为 null）</param>
    public KeyboardInputProvider(PowerUpEffectManager effectManager = null)
    {
        m_effectManager = effectManager;
    }

    public float GetHorizontalInput()
    {
        if (m_effectManager != null && m_effectManager.IsSpinning())
            return 0f;

        float input = Input.GetAxis("Horizontal");

        if (m_effectManager != null && m_effectManager.IsReversed())
            return -input;

        return input;
    }

    public float GetVerticalInput()
    {
        if (m_effectManager != null && m_effectManager.IsSpinning())
            return 0f;

        float input = -Input.GetAxis("Vertical");

        if (m_effectManager != null && m_effectManager.IsReversed())
            return -input;

        return input;
    }
}
