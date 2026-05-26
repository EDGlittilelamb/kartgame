using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIController : MonoBehaviour
{
  public GameObject UIRacePanel;
  public GameObject UIPausePanel;
  public GameObject UIFinishPanel;
  public GameObject UICountdownPanel;
  public Text UITextCountdown;

  public Text UITextCurrentLap;
  public Text UITextCurrentTime;
  public Text UITextLastLapTime;
  public Text UITextBestLapTime;

  public player UpdateUIForPlayer;

  private int currentLap = -1;
  private float currentLapTime;
  private float lastLapTime;
  private float bestLapTime;

  void Start()
  {
    if (GameManager.Instance != null)
    {
      GameManager.Instance.OnGameStateChanged += OnGameStateChanged;
      GameManager.Instance.OnCountdownTick += OnCountdownTick;
    }

    // Initial state: hide all overlays
    SetPanelActive(UIPausePanel, false);
    SetPanelActive(UIFinishPanel, false);
    SetPanelActive(UICountdownPanel, false);
  }

  void OnDestroy()
  {
    if (GameManager.Instance != null)
    {
      GameManager.Instance.OnGameStateChanged -= OnGameStateChanged;
      GameManager.Instance.OnCountdownTick -= OnCountdownTick;
    }
  }

  private void OnGameStateChanged(GameState newState)
  {
    switch (newState)
    {
      case GameState.Countdown:
        SetPanelActive(UICountdownPanel, true);
        SetPanelActive(UIPausePanel, false);
        SetPanelActive(UIFinishPanel, false);
        break;

      case GameState.Racing:
        SetPanelActive(UICountdownPanel, false);
        SetPanelActive(UIPausePanel, false);
        SetPanelActive(UIFinishPanel, false);
        break;

      case GameState.Paused:
        SetPanelActive(UIPausePanel, true);
        break;

      case GameState.Finished:
        SetPanelActive(UIFinishPanel, true);
        break;
    }
  }

  private void OnCountdownTick(int seconds)
  {
    if (UITextCountdown != null)
    {
      UITextCountdown.text = seconds > 0 ? seconds.ToString() : "GO!";
    }
  }

  private void SetPanelActive(GameObject panel, bool active)
  {
    if (panel != null) panel.SetActive(active);
  }

  void Update()
  {
    if (UpdateUIForPlayer != null)
    {
      if (UpdateUIForPlayer.CurrentLap != currentLap)
      {
        currentLap = UpdateUIForPlayer.CurrentLap;
        UITextCurrentLap.text = $"LAP: {currentLap}";
      }

      if (UpdateUIForPlayer.CurrentLapTime != currentLapTime)
      {
        currentLapTime = UpdateUIForPlayer.CurrentLapTime;
        UITextCurrentTime.text = $"TIME: {(int)currentLapTime / 60}:{(currentLapTime) % 60:00.00}";
      }

      if (UpdateUIForPlayer.LastLapTime != lastLapTime)
      {
        lastLapTime = UpdateUIForPlayer.LastLapTime;
        UITextLastLapTime.text = $"LAST: {(int)lastLapTime / 60}:{(lastLapTime) % 60:00.00}";
      }

      if (UpdateUIForPlayer.BestLapTime != bestLapTime)
      {
        bestLapTime = UpdateUIForPlayer.BestLapTime;
        UITextBestLapTime.text = bestLapTime < 1000000 ? $"BEST: {(int)bestLapTime / 60}:{(bestLapTime) % 60:00.00}" : "BEST: ---";
      }
    }
  }
}
