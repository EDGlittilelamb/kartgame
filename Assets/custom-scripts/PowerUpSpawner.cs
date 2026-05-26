using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 道具生成器 - 在赛道上定时随机生成道具。
///
/// 重构说明：
/// - 道具参数（持续时间、颜色等）可通过 PowerUpConfig ScriptableObject 配置
/// - 道具类型数量自动根据 PowerUpType 枚举值数量计算
/// </summary>
public class PowerUpSpawner : MonoBehaviour
{
    public List<Transform> spawnPoints;

    [Header("生成参数（如未设置 PowerUpConfig 则使用以下默认值）")]
    public float spawnInterval = 10f;
    public float powerUpDuration = 3f;
    public float cylinderSize = 1f;

    [Header("配置（可选）")]
    [Tooltip("道具配置 ScriptableObject，设置后将覆盖上面的默认值")]
    public PowerUpConfig powerUpConfig;

    private void Start()
    {
        if (spawnPoints == null || spawnPoints.Count == 0)
        {
            Debug.LogWarning("No spawn points assigned to PowerUpSpawner!");
            return;
        }

        // 应用 PowerUpConfig（如果已设置）
        ApplyConfig();

        StartCoroutine(SpawnPowerUpsRoutine());
    }

    /// <summary>
    /// 应用 PowerUpConfig 参数
    /// </summary>
    private void ApplyConfig()
    {
        if (powerUpConfig != null)
        {
            spawnInterval = powerUpConfig.spawnInterval;
            powerUpDuration = powerUpConfig.defaultDuration;
            cylinderSize = powerUpConfig.cylinderSize;
        }
    }

    private IEnumerator SpawnPowerUpsRoutine()
    {
        while (true)
        {
            SpawnPowerUp();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnPowerUp()
    {
        if (spawnPoints.Count == 0) return;

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Count)];
        // 自动获取所有枚举值数量，新增枚举值后无需修改此处
        int powerUpTypeCount = System.Enum.GetValues(typeof(PowerUpType)).Length;
        PowerUpType randomType = (PowerUpType)Random.Range(0, powerUpTypeCount);

        GameObject powerUpObject = CreatePowerUpCylinder(randomType);
        powerUpObject.transform.position = spawnPoint.position;
        powerUpObject.transform.rotation = spawnPoint.rotation;

        PowerUp powerUp = powerUpObject.AddComponent<PowerUp>();
        powerUp.type = randomType;
        powerUp.duration = powerUpDuration;

        Rigidbody rb = powerUpObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    private GameObject CreatePowerUpCylinder(PowerUpType type)
    {
        GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cylinder.transform.localScale = new Vector3(cylinderSize, cylinderSize * 0.5f, cylinderSize);
        cylinder.name = "PowerUp_" + type.ToString();
        cylinder.tag = "PowerUp";

        Renderer renderer = cylinder.GetComponent<Renderer>();
        Material material = new Material(Shader.Find("Standard"));
        material.color = GetColorForType(type);

        renderer.material = material;

        Collider collider = cylinder.GetComponent<Collider>();
        if (collider != null)
        {
            collider.isTrigger = true;
        }

        return cylinder;
    }

    /// <summary>
    /// 根据道具类型获取对应颜色（优先使用 PowerUpConfig 配置）
    /// </summary>
    private Color GetColorForType(PowerUpType type)
    {
        if (powerUpConfig != null)
        {
            switch (type)
            {
                case PowerUpType.YellowSpin: return powerUpConfig.yellowSpinColor;
                case PowerUpType.RedBoost:   return powerUpConfig.redBoostColor;
                case PowerUpType.BlueReverse: return powerUpConfig.blueReverseColor;
            }
        }

        // 默认颜色（与原代码保持一致）
        switch (type)
        {
            case PowerUpType.YellowSpin:  return Color.yellow;
            case PowerUpType.RedBoost:    return Color.red;
            case PowerUpType.BlueReverse: return Color.blue;
            default:                      return Color.white;
        }
    }
}
