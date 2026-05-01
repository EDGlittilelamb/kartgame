using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostCarController : MonoBehaviour
{
    public GameObject ghostCarPrefab;
    public Material ghostMaterial;
    public float ghostAlpha = 0.5f;
    public bool autoStart = true;

    private LapData bestLapData;
    private GameObject ghostCarInstance;
    private bool isPlaying = false;
    private float playStartTime;
    private int currentFrameIndex;
    private player playerController;

    public bool HasBestLap => bestLapData != null && bestLapData.frames.Count > 0;
    public bool IsPlaying => isPlaying;
    public float BestLapTime => bestLapData != null ? bestLapData.lapTime : Mathf.Infinity;

    private void Start()
    {
        playerController = GetComponent<player>();
        LoadBestLap();

        if (autoStart && HasBestLap)
        {
            StartCoroutine(WaitForLapStart());
        }
    }

    private IEnumerator WaitForLapStart()
    {
        yield return new WaitUntil(() => playerController != null && playerController.CurrentLap > 0);
        StartGhostPlayback();
    }

    public void LoadBestLap()
    {
        bestLapData = GhostCarSaveManager.LoadBestLap();
        
        if (HasBestLap)
        {
            Debug.Log($"[GhostCar] Best lap loaded: {bestLapData.lapTime:F2}s");
        }
        else
        {
            Debug.Log("[GhostCar] No best lap data available");
        }
    }

    public void StartGhostPlayback()
    {
        if (!HasBestLap)
        {
            Debug.LogWarning("[GhostCar] Cannot start playback: no best lap data");
            return;
        }

        if (isPlaying)
        {
            StopGhostPlayback();
        }

        CreateGhostCar();
        
        currentFrameIndex = 0;
        playStartTime = Time.time;
        isPlaying = true;

        Debug.Log($"[GhostCar] Started playback of best lap ({bestLapData.lapTime:F2}s)");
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

    private void CreateGhostCar()
    {
        if (ghostCarPrefab != null)
        {
            ghostCarInstance = Instantiate(ghostCarPrefab);
        }
        else
        {
            ghostCarInstance = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ghostCarInstance.transform.localScale = new Vector3(1.5f, 0.5f, 3f);
            Destroy(ghostCarInstance.GetComponent<Collider>());
        }

        ghostCarInstance.name = "GhostCar";
        ghostCarInstance.tag = "Untagged";

        ApplyGhostMaterial();

        Rigidbody rb = ghostCarInstance.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        WheelCollider[] wheelColliders = ghostCarInstance.GetComponentsInChildren<WheelCollider>();
        foreach (var wheel in wheelColliders)
        {
            Destroy(wheel);
        }
    }

    private void ApplyGhostMaterial()
    {
        Renderer[] renderers = ghostCarInstance.GetComponentsInChildren<Renderer>();
        
        foreach (var renderer in renderers)
        {
            if (ghostMaterial != null)
            {
                Material[] materials = renderer.materials;
                for (int i = 0; i < materials.Length; i++)
                {
                    materials[i] = new Material(ghostMaterial);
                    Color color = materials[i].color;
                    color.a = ghostAlpha;
                    materials[i].color = color;
                }
                renderer.materials = materials;
            }
            else
            {
                Material[] materials = renderer.materials;
                for (int i = 0; i < materials.Length; i++)
                {
                    materials[i] = new Material(Shader.Find("Standard"));
                    materials[i].color = new Color(0.3f, 0.7f, 1f, ghostAlpha);
                    materials[i].SetFloat("_Mode", 2);
                    materials[i].SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                    materials[i].SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    materials[i].SetInt("_ZWrite", 0);
                    materials[i].DisableKeyword("_ALPHATEST_ON");
                    materials[i].EnableKeyword("_ALPHABLEND_ON");
                    materials[i].DisableKeyword("_ALPHAPREMULTIPLY_ON");
                    materials[i].renderQueue = 3000;
                }
                renderer.materials = materials;
            }
        }
    }

    private void Update()
    {
        if (!isPlaying || !HasBestLap || ghostCarInstance == null)
            return;

        float elapsedTime = Time.time - playStartTime;

        if (elapsedTime >= bestLapData.lapTime)
        {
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
