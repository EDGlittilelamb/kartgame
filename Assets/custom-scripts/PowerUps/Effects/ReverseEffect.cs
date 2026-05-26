using System.Collections;
using UnityEngine;

/// <summary>
/// 反转道具效果 - 在持续时间内反转玩家输入方向。
/// 对应原 PowerUpEffectManager.ReverseEffect() 协程。
/// </summary>
public class ReverseEffect : IPowerUpEffect
{
    public IEnumerator Execute(PowerUpEffectContext context)
    {
        context.IsReversed = true;
        yield return new WaitForSeconds(context.Duration);
        context.IsReversed = false;
    }
}
