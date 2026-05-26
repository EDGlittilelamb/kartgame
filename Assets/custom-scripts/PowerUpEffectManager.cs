using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpEffectManager : MonoBehaviour
{
    [Tooltip("Optional: assign a PowerUpConfig to override default effect parameters")]
    public PowerUpConfig powerUpConfig;

    private IVehicle vehicle;
    private Dictionary<PowerUpType, IPowerUpEffect> effects;
    private IPowerUpEffect activeEffect;
    private Coroutine activeCoroutine;

    private void Start()
    {
        vehicle = GetComponent<IVehicle>() as IVehicle;
        if (vehicle == null)
        {
            vehicle = GetComponent<CarPhysics>();
        }

        float boostMultiplier = 2.5f;
        float spinAngularVelocity = 180f;

        if (powerUpConfig != null)
        {
            boostMultiplier = powerUpConfig.boostMultiplier;
            spinAngularVelocity = powerUpConfig.spinAngularVelocity;
        }

        effects = new Dictionary<PowerUpType, IPowerUpEffect>
        {
            { PowerUpType.YellowSpin, new SpinEffect(spinAngularVelocity) },
            { PowerUpType.RedBoost, new BoostEffect(boostMultiplier) },
            { PowerUpType.BlueReverse, new ReverseEffect() }
        };
    }

    public void RegisterEffect(PowerUpType type, IPowerUpEffect effect)
    {
        effects[type] = effect;
    }

    public void ApplyPowerUp(PowerUpType type, float duration)
    {
        if (!effects.ContainsKey(type)) return;

        if (activeEffect != null && activeEffect.IsActive)
        {
            activeEffect.ForceStop(vehicle);
        }
        if (activeCoroutine != null)
        {
            StopCoroutine(activeCoroutine);
        }

        activeEffect = effects[type];
        activeCoroutine = StartCoroutine(activeEffect.Apply(vehicle, duration));
    }

    public bool IsReversed()
    {
        if (effects.ContainsKey(PowerUpType.BlueReverse))
        {
            return effects[PowerUpType.BlueReverse].IsActive;
        }
        return false;
    }

    public bool IsSpinning()
    {
        if (effects.ContainsKey(PowerUpType.YellowSpin))
        {
            return effects[PowerUpType.YellowSpin].IsActive;
        }
        return false;
    }
}
