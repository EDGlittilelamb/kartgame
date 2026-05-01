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
    checkpointsParent = GameObject.Find("Checkpoints").transform;
    checkpointCount = checkpointsParent.childCount;
    checkpointLayer = LayerMask.NameToLayer("Checkpoint");
    
    lapRecorder = GetComponent<LapRecorder>();
    ghostCarController = GetComponent<GhostCarController>();
    
    if (lapRecorder == null) {
      lapRecorder = gameObject.AddComponent<LapRecorder>();
    }
    
    if (ghostCarController == null) {
      ghostCarController = gameObject.AddComponent<GhostCarController>();
    }
    
    SavedBestLapTime = GhostCarSaveManager.GetSavedBestLapTime();
    BestLapTime = SavedBestLapTime;
    
    Debug.Log($"[Player] Loaded saved best lap: {(SavedBestLapTime == Mathf.Infinity ? "None" : SavedBestLapTime.ToString("F2") + "s")}");
  }

  void StartLap() {
    Debug.Log("StartLap!");
    CurrentLap++;
    lastCheckpointPassed = 1;
    lapTimerTimestamp = Time.time;
    
    if (lapRecorder != null) {
      lapRecorder.StartRecording();
    }
    
    if (CurrentLap == 1 && ghostCarController != null && ghostCarController.HasBestLap) {
      ghostCarController.StartGhostPlayback();
    }
  }

  void EndLap() {
    LastLapTime = Time.time - lapTimerTimestamp;
    BestLapTime = Mathf.Min(LastLapTime, BestLapTime);
    Debug.Log("Lap time was " + LastLapTime);
    Debug.Log("Best time is " + BestLapTime);
    
    if (lapRecorder != null) {
      LapData lapData = lapRecorder.StopRecording();
      if (lapData != null) {
        if (LastLapTime < SavedBestLapTime) {
          lapRecorder.SaveAsBestLap();
          SavedBestLapTime = LastLapTime;
          
          if (ghostCarController != null) {
            ghostCarController.StopGhostPlayback();
            ghostCarController.LoadBestLap();
          }
        }
      }
    }
  }

  void OnTriggerEnter(Collider collider) {
    if(collider.gameObject.layer == checkpointLayer) {
      if(collider.gameObject.name == "1") {
        if(lastCheckpointPassed == checkpointCount)
          EndLap();
        StartLap();
      }
      else if(collider.gameObject.name == (lastCheckpointPassed+1).ToString())
        lastCheckpointPassed++;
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
