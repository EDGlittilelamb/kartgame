using UnityEngine;

/// <summary>
/// 道具参数配置 - 使用 ScriptableObject 将数据从代码中分离。
/// 在 Unity 编辑器中通过 Assets > Create > KartGame > PowerUp Config 创建。
/// </summary>
[CreateAssetMenu(fileName = "PowerUpConfig", menuName = "KartGame/PowerUp Config")]
public class PowerUpConfig : ScriptableObject
{
    [Header("通用参数")]
    [Tooltip("道具默认持续时间（秒）")]
    public float defaultDuration = 3f;

    [Tooltip("道具生成间隔（秒）")]
    public float spawnInterval = 10f;

    [Tooltip("道具圆柱体大小缩放")]
    public float cylinderSize = 1f;

    [Tooltip("道具视觉旋转速度（度/秒）")]
    public float rotationSpeed = 90f;

    [Header("旋转效果")]
    [Tooltip("旋转角速度（度/秒）")]
    public float spinAngularSpeed = 180f;

    [Header("加速效果")]
    [Tooltip("加速倍率")]
    public float boostMultiplier = 2.5f;

    [Header("道具颜色")]
    public Color yellowSpinColor = Color.yellow;
    public Color redBoostColor = Color.red;
    public Color blueReverseColor = Color.blue;
}
