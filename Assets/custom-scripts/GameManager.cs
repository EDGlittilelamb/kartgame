using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 游戏管理器 - 管理游戏全局状态、场景加载和数据持久化。
///
/// 重构说明：
/// - 原来是空壳，现已实现完整的游戏管理功能
/// - 使用单例模式确保全局唯一性
/// - 支持 DontDestroyOnLoad 跨场景持久化
/// - 提供游戏事件供其他系统订阅
/// </summary>
public class GameManager : MonoBehaviour
{
    /// <summary>
    /// 全局单例实例
    /// </summary>
    public static GameManager Instance { get; private set; }

    /// <summary>
    /// 当前游戏状态
    /// </summary>
    public GameState CurrentState { get; private set; } = GameState.Initializing;

    /// <summary>
    /// 游戏持久化数据
    /// </summary>
    public GameData Data { get; private set; }

    /// <summary>
    /// 当前场景名称（用于重新加载）
    /// </summary>
    private string m_currentSceneName;

    // ===== 事件 =====

    /// <summary>
    /// 游戏状态变化事件
    /// </summary>
    public event Action<GameState, GameState> OnStateChanged;

    /// <summary>
    /// 圈数完成事件
    /// </summary>
    public event Action<int, float> OnLapCompleted;

    /// <summary>
    /// 比赛开始事件
    /// </summary>
    public event Action OnRaceStarted;

    /// <summary>
    /// 比赛结束事件
    /// </summary>
    public event Action OnRaceFinished;

    // ===== PlayerPrefs 键名常量 =====
    private const string BEST_LAP_KEY = "KartGame_BestLapTime";
    private const string TOTAL_LAPS_KEY = "KartGame_TotalLaps";
    private const string TOTAL_RACES_KEY = "KartGame_TotalRaces";

    // ===== 生命周期 =====

    private void Awake()
    {
        // 单例初始化
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 初始化数据
        Data = new GameData();
        LoadData();
    }

    private void Start()
    {
        m_currentSceneName = SceneManager.GetActiveScene().name;
        SetState(GameState.Ready);
    }

    private void OnDestroy()
    {
        // 保存数据到 PlayerPrefs
        SaveData();
    }

    // ===== 状态管理 =====

    /// <summary>
    /// 设置游戏状态并触发事件
    /// </summary>
    public void SetState(GameState newState)
    {
        if (CurrentState == newState) return;

        GameState oldState = CurrentState;
        CurrentState = newState;

        OnStateChanged?.Invoke(oldState, newState);

        // 状态进入时的特殊处理
        switch (newState)
        {
            case GameState.Racing:
                OnRaceStarted?.Invoke();
                break;
            case GameState.Finished:
                OnRaceFinished?.Invoke();
                Data.totalRaces++;
                SaveData();
                break;
            case GameState.Paused:
                Time.timeScale = 0f;
                break;
            default:
                // 从暂停恢复时重置时间缩放
                if (oldState == GameState.Paused && newState != GameState.Paused)
                {
                    Time.timeScale = 1f;
                }
                break;
        }
    }

    /// <summary>
    /// 开始比赛
    /// </summary>
    public void StartRace()
    {
        SetState(GameState.Racing);
    }

    /// <summary>
    /// 结束比赛
    /// </summary>
    public void EndRace()
    {
        SetState(GameState.Finished);
    }

    /// <summary>
    /// 暂停/恢复游戏
    /// </summary>
    public void TogglePause()
    {
        if (CurrentState == GameState.Paused)
        {
            SetState(GameState.Racing);
        }
        else if (CurrentState == GameState.Racing)
        {
            SetState(GameState.Paused);
        }
    }

    /// <summary>
    /// 报告圈数完成（由 player 脚本调用）
    /// </summary>
    public void ReportLapCompleted(int lapNumber, float lapTime)
    {
        // 更新最佳圈速
        if (lapTime < Data.bestLapTime)
        {
            Data.bestLapTime = lapTime;
        }
        Data.totalLapsCompleted++;

        OnLapCompleted?.Invoke(lapNumber, lapTime);
        SaveData();
    }

    // ===== 场景管理 =====

    /// <summary>
    /// 加载指定场景
    /// </summary>
    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        m_currentSceneName = sceneName;
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// 重新加载当前场景
    /// </summary>
    public void ReloadScene()
    {
        LoadScene(m_currentSceneName);
    }

    /// <summary>
    /// 按索引加载场景
    /// </summary>
    public void LoadScene(int sceneIndex)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneIndex);
    }

    // ===== 数据持久化 =====

    /// <summary>
    /// 从 PlayerPrefs 加载数据
    /// </summary>
    private void LoadData()
    {
        Data.bestLapTime = PlayerPrefs.GetFloat(BEST_LAP_KEY, float.PositiveInfinity);
        Data.totalLapsCompleted = PlayerPrefs.GetInt(TOTAL_LAPS_KEY, 0);
        Data.totalRaces = PlayerPrefs.GetInt(TOTAL_RACES_KEY, 0);
    }

    /// <summary>
    /// 保存数据到 PlayerPrefs
    /// </summary>
    private void SaveData()
    {
        PlayerPrefs.SetFloat(BEST_LAP_KEY, Data.bestLapTime);
        PlayerPrefs.SetInt(TOTAL_LAPS_KEY, Data.totalLapsCompleted);
        PlayerPrefs.SetInt(TOTAL_RACES_KEY, Data.totalRaces);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// 清除所有持久化数据
    /// </summary>
    public void ClearData()
    {
        PlayerPrefs.DeleteKey(BEST_LAP_KEY);
        PlayerPrefs.DeleteKey(TOTAL_LAPS_KEY);
        PlayerPrefs.DeleteKey(TOTAL_RACES_KEY);
        Data = new GameData();
        Debug.Log("游戏数据已清除");
    }

    /// <summary>
    /// 格式化时间显示（分钟:秒.毫秒）
    /// </summary>
    public static string FormatTime(float time)
    {
        int minutes = (int)time / 60;
        float seconds = time % 60f;
        return $"{minutes}:{seconds:00.00}";
    }
}
