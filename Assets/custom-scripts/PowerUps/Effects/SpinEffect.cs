using System.Collections;
using UnityEngine;

/// <summary>
/// 旋转道具效果 - 让玩家车辆在持续时间内原地旋转。
/// 对应原 PowerUpEffectManager.SpinEffect() 协程。
/// </summary>
public class SpinEffect : IPowerUpEffect
{
    /// <summary>
    /// 旋转角速度（弧度/秒），默认 180 度/秒
    /// </summary>
    public float AngularSpeedRadians { get; set; } = 180f * Mathf.Deg2Rad;

    public IEnumerator Execute(PowerUpEffectContext context)
    {
        context.IsSpinning = true;
        float elapsed = 0f;

        while (elapsed < context.Duration)
        {
            elapsed += Time.deltaTime;
            if (context.Rigidbody != null)
            {
                context.Rigidbody.angularVelocity = new Vector3(0, AngularSpeedRadians, 0);
            }
            yield return null;
        }

        if (context.Rigidbody != null)
        {
            context.Rigidbody.angularVelocity = Vector3.zero;
        }
        context.IsSpinning = false;
    }
}
