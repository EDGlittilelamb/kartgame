using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PowerUpEffectManager : MonoBehaviour
{
    private IVehicleController vehicleController;
    private Dictionary<PowerUpType, IPowerUpEffect> effects = new Dictionary<PowerUpType, IPowerUpEffect>();
    private Coroutine currentEffectCoroutine;

    private void Awake()
    {
        vehicleController = GetComponent<IVehicleController>();
    }

    private void Start()
    {
        RegisterEffects();
    }

    private void RegisterEffects()
    {
        // Auto-discover all IPowerUpEffect components on this GameObject
        IPowerUpEffect[] allEffects = GetComponents<IPowerUpEffect>();
        foreach (var effect in allEffects)
        {
            effects[effect.Type] = effect;
        }

        // Auto-create default effects if none were found (ensures zero-config setup)
        if (!effects.ContainsKey(PowerUpType.YellowSpin))
            effects[PowerUpType.YellowSpin] = gameObject.AddComponent<SpinPowerUpEffect>();
        if (!effects.ContainsKey(PowerUpType.RedBoost))
            effects[PowerUpType.RedBoost] = gameObject.AddComponent<BoostPowerUpEffect>();
        if (!effects.ContainsKey(PowerUpType.BlueReverse))
            effects[PowerUpType.BlueReverse] = gameObject.AddComponent<ReversePowerUpEffect>();
    }

    public void ApplyPowerUp(PowerUpType type, float duration)
    {
        if (currentEffectCoroutine != null)
        {
            StopCoroutine(currentEffectCoroutine);
            currentEffectCoroutine = null;
        }

        if (effects.TryGetValue(type, out IPowerUpEffect effect))
        {
            currentEffectCoroutine = StartCoroutine(effect.Execute(gameObject, duration, vehicleController));
        }
    }

    /// <summary>
    /// Query whether any active effect reports the given tag.
    /// No concrete type references needed — fully decoupled.
    /// </summary>
    public bool HasActiveTag(string tag)
    {
        foreach (var kvp in effects)
        {
            if (kvp.Value.ActiveTags.Contains(tag))
                return true;
        }
        return false;
    }

    public bool IsReversed()
    {
        return HasActiveTag("Reversed");
    }

    public bool IsSpinning()
    {
        return HasActiveTag("Spinning");
    }
}
