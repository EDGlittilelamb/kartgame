using System.Collections;
using UnityEngine;

/// <summary>
/// 加速道具效果 - 在持续时间内提升车辆电机力。
/// 对应原 PowerUpEffectManager.BoostEffect() 协程。
/// </summary>
public class BoostEffect : IPowerUpEffect
{
    /// <summary>
    /// 加速倍率，默认 2.5 倍
    /// </summary>
    public float BoostMultiplier { get; set; } = 2.5f;

    public IEnumerator Execute(PowerUpEffectContext context)
    {
        context.IsBoosted = true;

        if (context.Vehicle != null)
        {
            context.Vehicle.MotorForce = context.Vehicle.OriginalMotorForce * BoostMultiplier;
        }

        yield return new WaitForSeconds(context.Duration);

        if (context.Vehicle != null)
        {
            context.Vehicle.MotorForce = context.Vehicle.OriginalMotorForce;
        }

        context.IsBoosted = false;
    }
}
