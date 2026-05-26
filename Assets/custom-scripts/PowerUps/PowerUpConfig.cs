using UnityEngine;

[CreateAssetMenu(fileName = "PowerUpConfig", menuName = "KartGame/PowerUp Config")]
public class PowerUpConfig : ScriptableObject
{
    public float duration = 3f;
    public float boostMultiplier = 2.5f;
    public float spinAngularVelocity = 180f;
    public float spawnInterval = 10f;
    public float cylinderSize = 1f;
}
