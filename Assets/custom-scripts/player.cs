using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player : MonoBehaviour
{
  public float BestLapTime { get; private set; } = Mathf.Infinity;
  public float SavedBestLapTime { get; private set; } = Mathf.Infinity;

  public float LastLapTime { get; private set; } = 0;
  public float CurrentLapTime { get; private set; } = 0;
  public int CurrentLap { get; private set; } = 0;

  private float lapTimerTimestamp;
  private int lastCheckpointPassed = 0;

  private Transform checkpointsParent;
  private int checkpointCount;
  private int checkpointLayer;
  
  private LapRecorder lapRecorder;
  private GhostCarController ghostCarController;

  void Awake() {
    Debug.Log("[Player] Awake called");
    
    checkpointsParent = GameObject.Find("Checkpoints").transform;
    checkpointCount = checkpointsParent.childCount;
    checkpointLayer = LayerMask.NameToLayer("Checkpoint");
    
    lapRecorder = GetComponent<LapRecorder>();
    ghostCarController = GetComponent<GhostCarController>();
    
    if (lapRecorder == null) {
      lapRecorder = gameObject.AddComponent<LapRecorder>();
      Debug.Log("[Player] Added LapRecorder component");
    }
    
    if (ghostCarController == null) {
      ghostCarController = gameObject.AddComponent<GhostCarController>();
      Debug.Log("[Player] Added GhostCarController component");
    }
    
    SavedBestLapTime = GhostCarSaveManager.GetSavedBestLapTime();
    BestLapTime = SavedBestLapTime;
    
    if (SavedBestLapTime == Mathf.Infinity) {
      Debug.Log("[Player] No saved best lap found in PlayerPrefs");
    } else {
      Debug.Log($"[Player] Loaded saved best lap: {SavedBestLapTime:F2}s");
    }
  }

  void StartLap() {
    CurrentLap++;
    lastCheckpointPassed = 1;
    lapTimerTimestamp = Time.time;
    
    Debug.Log($"[Player] ============== START LAP {CurrentLap} ==============");
    
    if (lapRecorder != null) {
      lapRecorder.StartRecording();
      Debug.Log("[Player] LapRecorder started");
    }
    
    if (ghostCarController != null) {
      Debug.Log($"[Player] Notifying GhostCarController: lap {CurrentLap} started");
      ghostCarController.NotifyLapStarted(CurrentLap);
    } else {
      Debug.LogWarning("[Player] GhostCarController is null!");
    }
  }

  void EndLap() {
    LastLapTime = Time.time - lapTimerTimestamp;
    BestLapTime = Mathf.Min(LastLapTime, BestLapTime);
    
    Debug.Log($"[Player] ============== END LAP {CurrentLap} ==============");
    Debug.Log($"[Player] Lap time: {LastLapTime:F2}s");
    Debug.Log($"[Player] Current best: {BestLapTime:F2}s");
    Debug.Log($"[Player] Saved best: {SavedBestLapTime:F2}s");
    
    if (lapRecorder != null) {
      LapData lapData = lapRecorder.StopRecording();
      if (lapData != null) {
        Debug.Log($"[Player] Recorded {lapData.frames.Count} frames for this lap");
        
        if (LastLapTime < SavedBestLapTime) {
          Debug.Log($"[Player] NEW BEST LAP! {LastLapTime:F2}s < {SavedBestLapTime:F2}s");
          lapRecorder.SaveAsBestLap();
          SavedBestLapTime = LastLapTime;
          
          if (ghostCarController != null) {
            Debug.Log("[Player] Reloading best lap in GhostCarController");
            ghostCarController.LoadBestLap();
          }
        } else {
          Debug.Log($"[Player] Lap not saved: {LastLapTime:F2}s >= {SavedBestLapTime:F2}s");
        }
      } else {
        Debug.LogWarning("[Player] LapRecorder returned null lap data");
      }
    } else {
      Debug.LogWarning("[Player] LapRecorder is null!");
    }
  }

  void OnTriggerEnter(Collider collider) {
    if(collider.gameObject.layer == checkpointLayer) {
      Debug.Log($"[Player] Checkpoint trigger: {collider.gameObject.name}");
      
      if(collider.gameObject.name == "1") {
        if(lastCheckpointPassed == checkpointCount) {
          Debug.Log($"[Player] All {checkpointCount} checkpoints passed, ending lap");
          EndLap();
        } else {
          Debug.Log($"[Player] Only {lastCheckpointPassed}/{checkpointCount} checkpoints passed, not ending lap");
        }
        StartLap();
      }
      else if(collider.gameObject.name == (lastCheckpointPassed+1).ToString()) {
        lastCheckpointPassed++;
        Debug.Log($"[Player] Checkpoint {lastCheckpointPassed}/{checkpointCount} passed");
      }
    }
  }

  void Update() {
    CurrentLapTime = lapTimerTimestamp > 0 ? Time.time - lapTimerTimestamp : 0;
  }
  
  public void ClearSavedData() {
    GhostCarSaveManager.ClearSavedData();
    SavedBestLapTime = Mathf.Infinity;
    BestLapTime = Mathf.Infinity;
    
    if (ghostCarController != null) {
      ghostCarController.StopGhostPlayback();
      ghostCarController.LoadBestLap();
    }
    
    Debug.Log("[Player] All saved ghost car data cleared");
  }
}
