using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpinPowerUpEffect : MonoBehaviour, IPowerUpEffect
{
    public PowerUpType Type { get { return PowerUpType.YellowSpin; } }

    private bool isSpinning;

    public IEnumerable<string> ActiveTags
    {
        get
        {
            if (isSpinning) yield return "Spinning";
        }
    }

    public IEnumerator Execute(GameObject target, float duration, IVehicleController vehicle)
    {
        isSpinning = true;
        Rigidbody rb = target.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.angularVelocity = new Vector3(0, 180f * Mathf.Deg2Rad, 0);
        }

        try
        {
            yield return new WaitForSeconds(duration);
        }
        finally
        {
            if (rb != null)
            {
                rb.angularVelocity = Vector3.zero;
            }
            isSpinning = false;
        }
    }
}
