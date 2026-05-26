/// <summary>
/// 输入源接口 - 所有输入提供者必须实现此接口。
/// 支持键盘、AI、手柄等多种输入源的自由切换。
/// </summary>
public interface IInputProvider
{
    /// <summary>
    /// 获取水平（转向）输入值，范围 [-1, 1]
    /// </summary>
    float GetHorizontalInput();

    /// <summary>
    /// 获取垂直（油门）输入值，范围 [-1, 1]
    /// </summary>
    float GetVerticalInput();
}
