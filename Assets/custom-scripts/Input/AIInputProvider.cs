/// <summary>
/// AI 输入提供者 - 由外部（如 ML-Agents Agent）设置输入值。
/// 适合 AI 驾驶、脚本控制等非玩家输入场景。
/// </summary>
public class AIInputProvider : IInputProvider
{
    private float m_horizontalInput;
    private float m_verticalInput;

    /// <summary>
    /// 设置 AI 输入值（通常由 ML-Agents 的 OnActionReceived 或 Heuristics 调用）
    /// </summary>
    /// <param name="horizontal">转向输入 [-1, 1]</param>
    /// <param name="vertical">油门输入 [-1, 1]</param>
    public void SetInput(float horizontal, float vertical)
    {
        m_horizontalInput = horizontal;
        m_verticalInput = vertical;
    }

    public float GetHorizontalInput()
    {
        return m_horizontalInput;
    }

    public float GetVerticalInput()
    {
        return m_verticalInput;
    }
}
