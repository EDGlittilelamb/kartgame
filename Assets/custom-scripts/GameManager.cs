using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public event Action<GameState> OnGameStateChanged;
    public event Action<int> OnCountdownTick;

    [Header("Settings")]
    public float countdownDuration = 3f;

    public GameState CurrentState { get; private set; } = GameState.Menu;

    private List<player> registeredPlayers = new List<player>();
    private const string BEST_LAP_TIME_KEY = "BestLapTime";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        StartCoroutine(StartRaceWithCountdown());
    }

    private IEnumerator StartRaceWithCountdown()
    {
        SetState(GameState.Countdown);

        int seconds = Mathf.CeilToInt(countdownDuration);
        for (int i = seconds; i > 0; i--)
        {
            OnCountdownTick?.Invoke(i);
            yield return new WaitForSeconds(1f);
        }

        OnCountdownTick?.Invoke(0); // "GO!"
        SetState(GameState.Racing);
    }

    public void SetState(GameState newState)
    {
        if (CurrentState == newState) return;
        CurrentState = newState;
        OnGameStateChanged?.Invoke(newState);
    }

    // ── Player Management ──

    public void RegisterPlayer(player p)
    {
        if (!registeredPlayers.Contains(p))
            registeredPlayers.Add(p);
    }

    public void UnregisterPlayer(player p)
    {
        registeredPlayers.Remove(p);
    }

    public List<player> GetRegisteredPlayers()
    {
        return registeredPlayers;
    }

    // ── Data Persistence ──

    public void SaveBestLapTime(float time)
    {
        float currentBest = LoadBestLapTime();
        if (time < currentBest)
        {
            PlayerPrefs.SetFloat(BEST_LAP_TIME_KEY, time);
            PlayerPrefs.Save();
        }
    }

    public float LoadBestLapTime()
    {
        if (PlayerPrefs.HasKey(BEST_LAP_TIME_KEY))
            return PlayerPrefs.GetFloat(BEST_LAP_TIME_KEY);
        return Mathf.Infinity;
    }

    // ── Scene Management ──

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void LoadScene(int sceneIndex)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneIndex);
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        SetState(GameState.Paused);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        SetState(GameState.Racing);
    }

    public void FinishGame()
    {
        SetState(GameState.Finished);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (CurrentState == GameState.Racing)
                PauseGame();
            else if (CurrentState == GameState.Paused)
                ResumeGame();
        }
    }
}
