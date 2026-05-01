using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostCarController : MonoBehaviour
{
    [Header("Ghost Car Settings")]
    public bool usePlayerCarModel = true;
    public GameObject ghostCarPrefab;
    public Material ghostMaterial;
    public Color ghostColor = new Color(0.3f, 0.7f, 1f, 0.5f);
    public float ghostAlpha = 0.5f;
    
    [Header("Auto Start Settings")]
    public bool autoStartOnLapStart = true;
    public bool startOnFirstLapOnly = false;
    
    private LapData bestLapData;
    private GameObject ghostCarInstance;
    private bool isPlaying = false;
    private float playStartTime;
    private int currentFrameIndex;
    private player playerController;
    private GameObject playerCarModel;

    public bool HasBestLap => bestLapData != null && bestLapData.frames.Count > 0;
    public bool IsPlaying => isPlaying;
    public float BestLapTime => bestLapData != null ? bestLapData.lapTime : Mathf.Infinity;

    private void Awake()
    {
        playerController = GetComponent<player>();
        
        if (usePlayerCarModel)
        {
            FindPlayerCarModel();
        }
    }

    private void FindPlayerCarModel()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        
        if (renderers.Length > 0)
        {
            playerCarModel = gameObject;
            Debug.Log("[GhostCar] Found player car model with " + renderers.Length + " renderers");
        }
        else
        {
            Debug.LogWarning("[GhostCar] Could not find player car model renderers");
        }
    }

    private void Start()
    {
        LoadBestLap();

        if (autoStartOnLapStart && HasBestLap)
        {
            Debug.Log("[GhostCar] Auto-start enabled, waiting for lap start...");
        }
    }

    public void LoadBestLap()
    {
        bestLapData = GhostCarSaveManager.LoadBestLap();
        
        if (HasBestLap)
        {
            Debug.Log($"[GhostCar] Best lap loaded: {bestLapData.lapTime:F2}s, {bestLapData.frames.Count} frames");
        }
        else
        {
            Debug.Log("[GhostCar] No best lap data available in PlayerPrefs");
        }
    }

    public void ManualStartPlayback()
    {
        if (!HasBestLap)
        {
            Debug.LogWarning("[GhostCar] Cannot start playback: no best lap data loaded");
            LoadBestLap();
            
            if (!HasBestLap)
            {
                return;
            }
        }

        StartGhostPlayback();
    }

    public void NotifyLapStarted(int lapNumber)
    {
        Debug.Log($"[GhostCar] Lap {lapNumber} started notification received");
        
        if (!autoStartOnLapStart)
        {
            Debug.Log("[GhostCar] Auto-start is disabled, skipping");
            return;
        }

        if (!HasBestLap)
        {
            Debug.Log("[GhostCar] No best lap data available, trying to load...");
            LoadBestLap();
            
            if (!HasBestLap)
            {
                Debug.Log("[GhostCar] Still no best lap data, cannot start ghost car");
                return;
            }
        }

        if (startOnFirstLapOnly && lapNumber > 1)
        {
            Debug.Log("[GhostCar] Configured to start only on first lap, skipping");
            return;
        }

        StartGhostPlayback();
    }

    private void StartGhostPlayback()
    {
        if (isPlaying)
        {
            Debug.Log("[GhostCar] Ghost car already playing, stopping first...");
            StopGhostPlayback();
        }

        if (!CreateGhostCar())
        {
            Debug.LogError("[GhostCar] Failed to create ghost car");
            return;
        }
        
        currentFrameIndex = 0;
        playStartTime = Time.time;
        isPlaying = true;

        Debug.Log($"[GhostCar] STARTED playback of best lap ({bestLapData.lapTime:F2}s)");
    }

    public void StopGhostPlayback()
    {
        isPlaying = false;
        
        if (ghostCarInstance != null)
        {
            Destroy(ghostCarInstance);
            ghostCarInstance = null;
        }

        Debug.Log("[GhostCar] Stopped playback");
    }

    private bool CreateGhostCar()
    {
        if (usePlayerCarModel && playerCarModel != null)
        {
            ghostCarInstance = Instantiate(playerCarModel, playerCarModel.transform.parent);
            Debug.Log("[GhostCar] Created ghost car from player model");
        }
        else if (ghostCarPrefab != null)
        {
            ghostCarInstance = Instantiate(ghostCarPrefab);
            Debug.Log("[GhostCar] Created ghost car from prefab");
        }
        else
        {
            ghostCarInstance = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ghostCarInstance.transform.localScale = new Vector3(1.5f, 0.5f, 3f);
            Collider collider = ghostCarInstance.GetComponent<Collider>();
            if (collider != null)
            {
                Destroy(collider);
            }
            Debug.LogWarning("[GhostCar] Created ghost car from primitive cylinder (fallback)");
        }

        if (ghostCarInstance == null)
        {
            return false;
        }

        ghostCarInstance.name = "GhostCar";
        ghostCarInstance.tag = "Untagged";

        GhostCarCleanup(ghostCarInstance);
        ApplyGhostMaterial();

        Rigidbody rb = ghostCarInstance.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        return true;
    }

    private void GhostCarCleanup(GameObject car)
    {
        Collider[] colliders = car.GetComponentsInChildren<Collider>();
        foreach (var col in colliders)
        {
            Destroy(col);
        }

        WheelCollider[] wheelColliders = car.GetComponentsInChildren<WheelCollider>();
        foreach (var wheel in wheelColliders)
        {
            Destroy(wheel);
        }

        MonoBehaviour[] scripts = car.GetComponentsInChildren<MonoBehaviour>();
        foreach (var script in scripts)
        {
            if (script != this && !(script is GhostCarController))
            {
                Destroy(script);
            }
        }
    }

    private void ApplyGhostMaterial()
    {
        if (ghostCarInstance == null)
            return;

        Renderer[] renderers = ghostCarInstance.GetComponentsInChildren<Renderer>();
        Debug.Log($"[GhostCar] Applying material to {renderers.Length} renderers");
        
        foreach (var renderer in renderers)
        {
            Material[] materials = renderer.materials;
            for (int i = 0; i < materials.Length; i++)
            {
                if (ghostMaterial != null)
                {
                    materials[i] = new Material(ghostMaterial);
                    Color color = materials[i].color;
                    color.a = ghostAlpha;
                    materials[i].color = color;
                }
                else
                {
                    materials[i] = CreateTransparentMaterial();
                }
            }
            renderer.materials = materials;
        }
    }

    private Material CreateTransparentMaterial()
    {
        Material mat = new Material(Shader.Find("Standard"));
        
        mat.SetFloat("_Mode", 2);
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.EnableKeyword("_ALPHABLEND_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = 3000;

        Color color = ghostColor;
        color.a = ghostAlpha;
        mat.color = color;

        return mat;
    }

    private void Update()
    {
        if (!isPlaying || !HasBestLap || ghostCarInstance == null)
            return;

        float elapsedTime = Time.time - playStartTime;

        if (elapsedTime >= bestLapData.lapTime)
        {
            Debug.Log($"[GhostCar] Playback complete ({bestLapData.lapTime:F2}s)");
            StopGhostPlayback();
            return;
        }

        UpdateGhostPosition(elapsedTime);
    }

    private void UpdateGhostPosition(float elapsedTime)
    {
        List<FrameData> frames = bestLapData.frames;
        
        while (currentFrameIndex < frames.Count - 1 && frames[currentFrameIndex + 1].timestamp <= elapsedTime)
        {
            currentFrameIndex++;
        }

        if (currentFrameIndex >= frames.Count - 1)
        {
            FrameData lastFrame = frames[frames.Count - 1];
            ghostCarInstance.transform.position = lastFrame.GetPosition();
            ghostCarInstance.transform.rotation = lastFrame.GetRotation();
            return;
        }

        FrameData currentFrame = frames[currentFrameIndex];
        FrameData nextFrame = frames[currentFrameIndex + 1];

        float timeBetweenFrames = nextFrame.timestamp - currentFrame.timestamp;
        float progress = timeBetweenFrames > 0 
            ? (elapsedTime - currentFrame.timestamp) / timeBetweenFrames 
            : 0f;

        ghostCarInstance.transform.position = Vector3.Lerp(
            currentFrame.GetPosition(),
            nextFrame.GetPosition(),
            progress
        );

        ghostCarInstance.transform.rotation = Quaternion.Slerp(
            currentFrame.GetRotation(),
            nextFrame.GetRotation(),
            progress
        );
    }

    private void OnDestroy()
    {
        if (ghostCarInstance != null)
        {
            Destroy(ghostCarInstance);
        }
    }
}
