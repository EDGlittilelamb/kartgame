using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReversePowerUpEffect : MonoBehaviour, IPowerUpEffect
{
    public PowerUpType Type { get { return PowerUpType.BlueReverse; } }

    private bool isReversed;

    public IEnumerable<string> ActiveTags
    {
        get
        {
            if (isReversed) yield return "Reversed";
        }
    }

    public IEnumerator Execute(GameObject target, float duration, IVehicleController vehicle)
    {
        isReversed = true;

        try
        {
            yield return new WaitForSeconds(duration);
        }
        finally
        {
            isReversed = false;
        }
    }
}
