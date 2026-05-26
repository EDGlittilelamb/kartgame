using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 道具效果分派器 - 使用策略模式管理道具效果。
///
/// 重构说明：
/// - 原来的 switch/if-else 硬编码效果已拆分为独立的 IPowerUpEffect 实现类
/// - 新增道具类型只需：1) PowerUpType 添加枚举值 2) 创建新的 Effect 类 3) 注册映射
/// - 公共 API 保持不变（ApplyPowerUp、IsReversed、IsSpinning）以确保兼容性
/// </summary>
public class PowerUpEffectManager : MonoBehaviour
{
    /// <summary>
    /// 道具效果注册表 - 键为道具类型，值为对应的策略实现
    /// </summary>
    private Dictionary<PowerUpType, IPowerUpEffect> m_effects;

    /// <summary>
    /// 效果执行上下文 - 为效果策略提供车辆和运行时信息
    /// </summary>
    private PowerUpEffectContext m_context;

    /// <summary>
    /// 可选配置 - 通过 ScriptableObject 设置效果参数
    /// </summary>
    [Header("配置（可选）")]
    public PowerUpConfig powerUpConfig;

    private void Start()
    {
        InitializeContext();
        RegisterDefaultEffects();
    }

    /// <summary>
    /// 初始化效果上下文
    /// </summary>
    private void InitializeContext()
    {
        IVehicleController vehicle = GetComponent<IVehicleController>();
        Rigidbody rb = GetComponent<Rigidbody>();
        m_context = new PowerUpEffectContext(vehicle, rb);
    }

    /// <summary>
    /// 注册默认道具效果 - 新增道具在此添加注册
    /// </summary>
    private void RegisterDefaultEffects()
    {
        m_effects = new Dictionary<PowerUpType, IPowerUpEffect>();

        // 旋转效果
        float spinSpeed = powerUpConfig != null
            ? powerUpConfig.spinAngularSpeed
            : 180f;
        m_effects[PowerUpType.YellowSpin] = new SpinEffect
        {
            AngularSpeedRadians = spinSpeed * Mathf.Deg2Rad
        };

        // 加速效果
        float boostMultiplier = powerUpConfig != null
            ? powerUpConfig.boostMultiplier
            : 2.5f;
        m_effects[PowerUpType.RedBoost] = new BoostEffect
        {
            BoostMultiplier = boostMultiplier
        };

        // 反转效果
        m_effects[PowerUpType.BlueReverse] = new ReverseEffect();
    }

    /// <summary>
    /// 注册自定义道具效果（支持运行时扩展）
    /// </summary>
    public void RegisterEffect(PowerUpType type, IPowerUpEffect effect)
    {
        if (m_effects == null)
        {
            m_effects = new Dictionary<PowerUpType, IPowerUpEffect>();
        }
        m_effects[type] = effect;
    }

    /// <summary>
    /// 应用道具效果 - 停止当前所有效果并开始新效果
    /// </summary>
    /// <param name="type">道具类型</param>
    /// <param name="duration">效果持续时间</param>
    public void ApplyPowerUp(PowerUpType type, float duration)
    {
        // 重置所有效果状态 - 必须在 StopAllCoroutines 之前调用
        // 因为被强制中断的协程不会执行后续的清理代码，
        // 导致 IsSpinning/IsReversed/IsBoosted 等标志残留
        if (m_context != null)
        {
            m_context.ResetAllEffects();
        }

        StopAllCoroutines();

        if (m_effects != null && m_effects.TryGetValue(type, out IPowerUpEffect effect))
        {
            m_context.SetDuration(duration);
            StartCoroutine(effect.Execute(m_context));
        }
        else
        {
            Debug.LogWarning($"未注册的道具类型: {type}");
        }
    }

    /// <summary>
    /// 是否处于输入反转状态
    /// </summary>
    public bool IsReversed()
    {
        return m_context != null && m_context.IsReversed;
    }

    /// <summary>
    /// 是否处于旋转状态（禁用输入）
    /// </summary>
    public bool IsSpinning()
    {
        return m_context != null && m_context.IsSpinning;
    }

    /// <summary>
    /// 是否处于加速状态
    /// </summary>
    public bool IsBoosted()
    {
        return m_context != null && m_context.IsBoosted;
    }

    /// <summary>
    /// 组件被禁用时清理所有效果
    /// </summary>
    private void OnDisable()
    {
        ClearAllEffects();
    }

    /// <summary>
    /// 立即停止所有效果并重置状态（外部调用）
    /// </summary>
    public void ClearAllEffects()
    {
        if (m_context != null)
        {
            m_context.ResetAllEffects();
        }
        StopAllCoroutines();
    }
}
