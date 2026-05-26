using UnityEngine;

/// <summary>
/// 车辆参数配置 - 使用 ScriptableObject 将数据从代码中分离。
/// 在 Unity 编辑器中通过 Assets > Create > KartGame > Vehicle Config 创建。
/// </summary>
[CreateAssetMenu(fileName = "VehicleConfig", menuName = "KartGame/Vehicle Config")]
public class VehicleConfig : ScriptableObject
{
    [Header("转向参数")]
    [Tooltip("最大转向角度（度）")]
    public float maxSteerAngle = 15f;

    [Header("动力参数")]
    [Tooltip("电机驱动力（扭矩）")]
    public float motorForce = 500f;
}
