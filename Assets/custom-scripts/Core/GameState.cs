/// <summary>
/// 游戏状态枚举 - 定义游戏运行阶段
/// </summary>
public enum GameState
{
    /// <summary>初始化中</summary>
    Initializing,

    /// <summary>准备就绪（等待开始）</summary>
    Ready,

    /// <summary>比赛进行中</summary>
    Racing,

    /// <summary>暂停</summary>
    Paused,

    /// <summary>比赛结束</summary>
    Finished
}

/// <summary>
/// 游戏持久化数据 - 用于跨场景保存的玩家数据
/// </summary>
[System.Serializable]
public class GameData
{
    /// <summary>历史最佳圈速</summary>
    public float bestLapTime = float.PositiveInfinity;

    /// <summary>总完成圈数</summary>
    public int totalLapsCompleted;

    /// <summary>总比赛次数</summary>
    public int totalRaces;
}
