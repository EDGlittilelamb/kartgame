using UnityEngine;

[CreateAssetMenu(fileName = "PowerUpConfig", menuName = "KartGame/PowerUp Config")]
public class PowerUpConfigAsset : ScriptableObject
{
    [Header("Spawn Settings")]
    public float spawnInterval = 10f;

    [Header("Default Durations")]
    public float spinDuration = 3f;
    public float boostDuration = 3f;
    public float reverseDuration = 3f;

    [Header("Boost Settings")]
    public float boostMultiplier = 2.5f;
}
