using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    public List<Transform> spawnPoints;
    public float spawnInterval = 10f;
    public float powerUpDuration = 3f;
    public float cylinderSize = 1f;

    [Tooltip("Override settings from a ScriptableObject config")]
    public PowerUpConfigAsset config;

    private void Start()
    {
        if (config != null)
        {
            spawnInterval = config.spawnInterval;
            powerUpDuration = config.boostDuration;
        }

        if (spawnPoints == null || spawnPoints.Count == 0)
        {
            Debug.LogWarning("No spawn points assigned to PowerUpSpawner!");
            return;
        }

        StartCoroutine(SpawnPowerUpsRoutine());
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
        PowerUpType randomType = (PowerUpType)Random.Range(0, 3);

        GameObject powerUpObject = CreatePowerUpCylinder(randomType);
        powerUpObject.transform.position = spawnPoint.position;
        powerUpObject.transform.rotation = spawnPoint.rotation;

        PowerUp powerUp = powerUpObject.AddComponent<PowerUp>();
        powerUp.type = randomType;
        powerUp.duration = GetDurationForType(randomType);

        Rigidbody rb = powerUpObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    private float GetDurationForType(PowerUpType type)
    {
        if (config != null)
        {
            switch (type)
            {
                case PowerUpType.YellowSpin: return config.spinDuration;
                case PowerUpType.RedBoost: return config.boostDuration;
                case PowerUpType.BlueReverse: return config.reverseDuration;
            }
        }
        return powerUpDuration;
    }

    private GameObject CreatePowerUpCylinder(PowerUpType type)
    {
        GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cylinder.transform.localScale = new Vector3(cylinderSize, cylinderSize * 0.5f, cylinderSize);
        cylinder.name = "PowerUp_" + type.ToString();
        cylinder.tag = "PowerUp";

        Renderer renderer = cylinder.GetComponent<Renderer>();
        Material material = new Material(Shader.Find("Standard"));

        switch (type)
        {
            case PowerUpType.YellowSpin:
                material.color = Color.yellow;
                break;
            case PowerUpType.RedBoost:
                material.color = Color.red;
                break;
            case PowerUpType.BlueReverse:
                material.color = Color.blue;
                break;
        }

        renderer.material = material;

        Collider collider = cylinder.GetComponent<Collider>();
        if (collider != null)
        {
            collider.isTrigger = true;
        }

        return cylinder;
    }
}
