using System.Collections.Generic;
using UnityEngine;

public class LapRecorder : MonoBehaviour
{
    private LapData currentLapData;
    private player playerController;
    private bool isRecording = false;
    private float lapStartTime;
    private float recordInterval = 0.05f;
    private float lastRecordTime;

    public LapData CurrentLapData => currentLapData;
    public bool IsRecording => isRecording;

    private void Start()
    {
        playerController = GetComponent<player>();
    }

    private void Update()
    {
        if (isRecording && Time.time - lastRecordTime >= recordInterval)
        {
            RecordFrame();
        }
    }

    public void StartRecording()
    {
        currentLapData = new LapData(0f);
        lapStartTime = Time.time;
        lastRecordTime = lapStartTime;
        isRecording = true;
        RecordFrame();
        Debug.Log("[LapRecorder] Started recording lap");
    }

    public LapData StopRecording()
    {
        if (!isRecording)
            return null;

        isRecording = false;
        float lapTime = Time.time - lapStartTime;
        currentLapData.lapTime = lapTime;
        
        RecordFrame();
        
        Debug.Log($"[LapRecorder] Stopped recording. Lap time: {lapTime:F2}s, Frames: {currentLapData.frames.Count}");
        return currentLapData;
    }

    private void RecordFrame()
    {
        if (currentLapData == null)
            return;

        float elapsedTime = Time.time - lapStartTime;
        currentLapData.AddFrame(elapsedTime, transform.position, transform.rotation);
        lastRecordTime = Time.time;
    }

    public void SaveAsBestLap()
    {
        if (currentLapData == null || currentLapData.frames.Count == 0)
        {
            Debug.LogWarning("[LapRecorder] No lap data to save");
            return;
        }

        float savedBestTime = GhostCarSaveManager.GetSavedBestLapTime();
        
        if (currentLapData.lapTime < savedBestTime)
        {
            GhostCarSaveManager.SaveBestLap(currentLapData);
            Debug.Log($"[LapRecorder] New best lap saved! Time: {currentLapData.lapTime:F2}s (previous: {savedBestTime:F2}s)");
        }
        else
        {
            Debug.Log($"[LapRecorder] Lap time {currentLapData.lapTime:F2}s is not better than saved best {savedBestTime:F2}s");
        }
    }
}
