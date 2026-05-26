using System.Collections;
using UnityEngine;

public class BoostEffect : IPowerUpEffect
{
    private float boostMultiplier;
    private float originalMotorForce;

    public bool IsActive { get; private set; }

    public BoostEffect(float multiplier = 2.5f)
    {
        boostMultiplier = multiplier;
    }

    public IEnumerator Apply(IVehicle vehicle, float duration)
    {
        IsActive = true;
        originalMotorForce = vehicle.MotorForce;
        vehicle.MotorForce = originalMotorForce * boostMultiplier;

        yield return new WaitForSeconds(duration);

        vehicle.MotorForce = originalMotorForce;
        IsActive = false;
    }

    public void ForceStop(IVehicle vehicle)
    {
        if (IsActive)
        {
            vehicle.MotorForce = originalMotorForce;
            IsActive = false;
        }
    }
}
