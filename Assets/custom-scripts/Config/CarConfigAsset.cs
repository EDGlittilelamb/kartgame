using UnityEngine;

[CreateAssetMenu(fileName = "CarConfig", menuName = "KartGame/Car Config")]
public class CarConfigAsset : ScriptableObject
{
    [Header("Steering")]
    public float maxSteerAngle = 15f;

    [Header("Motor")]
    public float motorForce = 500f;

    [Header("Physics")]
    public float centerOfMassYOffset = -0.5f;
}
