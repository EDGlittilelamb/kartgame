using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    public List<Transform> spawnPoints;
    public float spawnInterval = 8f;
    public float powerUpDuration = 3f;
    public float cylinderRadius = 1.5f;
    public float cylinderHeight = 1f;
    public float floatHeight = 0.5f;
    public float rotationSpeed = 60f;
    public bool randomizeSpawnPoints = true;

    private List<Transform> availableSpawnPoints;

    private void Start()
    {
        if (spawnPoints == null || spawnPoints.Count == 0)
        {
            Debug.LogWarning("No spawn points assigned to PowerUpSpawner! Creating default spawn points...");
            CreateDefaultSpawnPoints();
        }

        availableSpawnPoints = new List<Transform>(spawnPoints);
        StartCoroutine(SpawnPowerUpsRoutine());
    }

    private void CreateDefaultSpawnPoints()
    {
        spawnPoints = new List<Transform>();
        
        for (int i = 0; i < 8; i++)
        {
            GameObject spawnPoint = new GameObject("SpawnPoint_" + i);
            spawnPoint.transform.parent = transform;
            
            float angle = i * Mathf.PI * 2 / 8;
            float radius = 30f;
            spawnPoint.transform.position = new Vector3(
                Mathf.Cos(angle) * radius,
                floatHeight,
                Mathf.Sin(angle) * radius
            );
            
            spawnPoints.Add(spawnPoint.transform);
        }
        
        Debug.Log("Created " + spawnPoints.Count + " default spawn points around origin.");
    }

    private IEnumerator SpawnPowerUpsRoutine()
    {
        yield return new WaitForSeconds(2f);
        
        while (true)
        {
            SpawnPowerUp();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnPowerUp()
    {
        if (spawnPoints.Count == 0) return;

        Transform spawnPoint = randomizeSpawnPoints 
            ? spawnPoints[Random.Range(0, spawnPoints.Count)] 
            : GetNextSpawnPoint();

        PowerUpType randomType = (PowerUpType)Random.Range(0, 3);

        GameObject powerUpObject = CreatePowerUpCylinder(randomType);
        powerUpObject.transform.position = spawnPoint.position + Vector3.up * floatHeight;
        powerUpObject.transform.rotation = Quaternion.identity;

        PowerUp powerUp = powerUpObject.AddComponent<PowerUp>();
        powerUp.type = randomType;
        powerUp.duration = powerUpDuration;
        powerUp.rotationSpeed = rotationSpeed;

        Rigidbody rb = powerUpObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    private Transform GetNextSpawnPoint()
    {
        if (availableSpawnPoints.Count == 0)
        {
            availableSpawnPoints = new List<Transform>(spawnPoints);
        }
        
        int index = Random.Range(0, availableSpawnPoints.Count);
        Transform selected = availableSpawnPoints[index];
        availableSpawnPoints.RemoveAt(index);
        
        return selected;
    }

    private GameObject CreatePowerUpCylinder(PowerUpType type)
    {
        GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        
        cylinder.transform.localScale = new Vector3(
            cylinderRadius * 2, 
            cylinderHeight * 0.5f, 
            cylinderRadius * 2
        );
        
        cylinder.name = "PowerUp_" + type.ToString();
        cylinder.tag = "PowerUp";

        Renderer renderer = cylinder.GetComponent<Renderer>();
        Material material = new Material(Shader.Find("Standard"));
        material.EnableKeyword("_EMISSION");

        switch (type)
        {
            case PowerUpType.YellowSpin:
                material.color = Color.yellow;
                material.SetColor("_EmissionColor", Color.yellow * 0.5f);
                break;
            case PowerUpType.RedBoost:
                material.color = Color.red;
                material.SetColor("_EmissionColor", Color.red * 0.5f);
                break;
            case PowerUpType.BlueReverse:
                material.color = Color.blue;
                material.SetColor("_EmissionColor", Color.blue * 0.5f);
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
