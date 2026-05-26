using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoostPowerUpEffect : MonoBehaviour, IPowerUpEffect
{
    public PowerUpType Type { get { return PowerUpType.RedBoost; } }

    [Tooltip("Override: read from PowerUpConfigAsset if not set")]
    public float boostMultiplier = 2.5f;

    public PowerUpConfigAsset config;

    public IEnumerable<string> ActiveTags
    {
        get { yield break; }
    }

    private float GetMultiplier()
    {
        if (config != null) return config.boostMultiplier;
        return boostMultiplier;
    }

    public IEnumerator Execute(GameObject target, float duration, IVehicleController vehicle)
    {
        float multiplier = GetMultiplier();
        float originalForce = vehicle.MotorForce;
        vehicle.MotorForce = originalForce * multiplier;

        try
        {
            yield return new WaitForSeconds(duration);
        }
        finally
        {
            vehicle.MotorForce = originalForce;
        }
    }
}
