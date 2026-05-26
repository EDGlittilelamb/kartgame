using System.Collections;
using UnityEngine;

public class SpinEffect : IPowerUpEffect
{
    private float angularVelocity;

    public bool IsActive { get; private set; }

    public SpinEffect(float angularVelocityDegrees = 180f)
    {
        angularVelocity = angularVelocityDegrees;
    }

    public IEnumerator Apply(IVehicle vehicle, float duration)
    {
        IsActive = true;
        float elapsed = 0f;
        Rigidbody rb = vehicle.Rigidbody;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            if (rb != null)
            {
                rb.angularVelocity = new Vector3(0, angularVelocity * Mathf.Deg2Rad, 0);
            }
            yield return null;
        }

        if (rb != null)
        {
            rb.angularVelocity = Vector3.zero;
        }
        IsActive = false;
    }

    public void ForceStop(IVehicle vehicle)
    {
        if (IsActive)
        {
            Rigidbody rb = vehicle.Rigidbody;
            if (rb != null)
            {
                rb.angularVelocity = Vector3.zero;
            }
            IsActive = false;
        }
    }
}
