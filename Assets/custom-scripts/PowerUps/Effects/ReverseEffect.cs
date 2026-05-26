using System.Collections;
using UnityEngine;

public class ReverseEffect : IPowerUpEffect
{
    public bool IsActive { get; private set; }

    public IEnumerator Apply(IVehicle vehicle, float duration)
    {
        IsActive = true;
        yield return new WaitForSeconds(duration);
        IsActive = false;
    }

    public void ForceStop(IVehicle vehicle)
    {
        IsActive = false;
    }
}
