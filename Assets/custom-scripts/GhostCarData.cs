using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct FrameData
{
    public float timestamp;
    public float posX, posY, posZ;
    public float rotX, rotY, rotZ, rotW;

    public FrameData(float time, Vector3 pos, Quaternion rot)
    {
        timestamp = time;
        posX = pos.x;
        posY = pos.y;
        posZ = pos.z;
        rotX = rot.x;
        rotY = rot.y;
        rotZ = rot.z;
        rotW = rot.w;
    }

    public Vector3 GetPosition()
    {
        return new Vector3(posX, posY, posZ);
    }

    public Quaternion GetRotation()
    {
        return new Quaternion(rotX, rotY, rotZ, rotW);
    }
}

[Serializable]
public class LapData
{
    public float lapTime;
    public List<FrameData> frames = new List<FrameData>();

    public LapData(float time)
    {
        lapTime = time;
    }

    public void AddFrame(float time, Vector3 pos, Quaternion rot)
    {
        frames.Add(new FrameData(time, pos, rot));
    }
}

public static class GhostCarSaveManager
{
    private const string BestLapKey = "BestLapTime";
    private const string BestLapFramesKey = "BestLapFrames";

    public static void SaveBestLap(LapData lapData)
    {
        if (lapData == null || lapData.frames.Count == 0)
            return;

        PlayerPrefs.SetFloat(BestLapKey, lapData.lapTime);
        
        string framesJson = JsonUtility.ToJson(new FrameListWrapper { frames = lapData.frames });
        PlayerPrefs.SetString(BestLapFramesKey, framesJson);
        PlayerPrefs.Save();
        
        Debug.Log($"[GhostCar] Saved best lap: {lapData.lapTime:F2}s with {lapData.frames.Count} frames");
    }

    public static LapData LoadBestLap()
    {
        if (!PlayerPrefs.HasKey(BestLapKey) || !PlayerPrefs.HasKey(BestLapFramesKey))
        {
            Debug.Log("[GhostCar] No saved best lap found");
            return null;
        }

        float lapTime = PlayerPrefs.GetFloat(BestLapKey);
        string framesJson = PlayerPrefs.GetString(BestLapFramesKey);

        try
        {
            FrameListWrapper wrapper = JsonUtility.FromJson<FrameListWrapper>(framesJson);
            LapData lapData = new LapData(lapTime);
            lapData.frames = wrapper.frames;
            
            Debug.Log($"[GhostCar] Loaded best lap: {lapTime:F2}s with {lapData.frames.Count} frames");
            return lapData;
        }
        catch (Exception e)
        {
            Debug.LogError($"[GhostCar] Failed to load best lap: {e.Message}");
            return null;
        }
    }

    public static float GetSavedBestLapTime()
    {
        return PlayerPrefs.HasKey(BestLapKey) ? PlayerPrefs.GetFloat(BestLapKey) : Mathf.Infinity;
    }

    public static void ClearSavedData()
    {
        PlayerPrefs.DeleteKey(BestLapKey);
        PlayerPrefs.DeleteKey(BestLapFramesKey);
        PlayerPrefs.Save();
        Debug.Log("[GhostCar] Cleared saved ghost car data");
    }
}

[Serializable]
public class FrameListWrapper
{
    public List<FrameData> frames;
}
