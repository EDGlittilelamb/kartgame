using UnityEngine;

[CreateAssetMenu(fileName = "CarConfig", menuName = "KartGame/Car Config")]
public class CarConfig : ScriptableObject
{
    public float maxSteerAngle = 15f;
    public float motorForce = 500f;
}
