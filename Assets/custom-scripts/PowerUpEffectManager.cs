using System.Collections;
using UnityEngine;

public class PowerUpEffectManager : MonoBehaviour
{
    private carMovement movement;
    private bool isReversed = false;
    private bool isBoosted = false;
    private bool isSpinning = false;
    private float originalMotorForce;

    private void Start()
    {
        movement = GetComponent<carMovement>();
        if (movement != null)
        {
            originalMotorForce = movement.motorForce;
        }
    }

    public void ApplyPowerUp(PowerUpType type, float duration)
    {
        switch (type)
        {
            case PowerUpType.YellowSpin:
                StopAllCoroutines();
                StartCoroutine(SpinEffect(duration));
                break;
            case PowerUpType.RedBoost:
                StopAllCoroutines();
                StartCoroutine(BoostEffect(duration));
                break;
            case PowerUpType.BlueReverse:
                StopAllCoroutines();
                StartCoroutine(ReverseEffect(duration));
                break;
        }
    }

    private IEnumerator SpinEffect(float duration)
    {
        isSpinning = true;
        float elapsed = 0f;
        Rigidbody rb = GetComponent<Rigidbody>();

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            if (rb != null)
            {
                rb.angularVelocity = new Vector3(0, 180f * Mathf.Deg2Rad, 0);
            }
            yield return null;
        }

        if (rb != null)
        {
            rb.angularVelocity = Vector3.zero;
        }
        isSpinning = false;
    }

    private IEnumerator BoostEffect(float duration)
    {
        isBoosted = true;
        if (movement != null)
        {
            movement.motorForce = originalMotorForce * 2.5f;
        }

        yield return new WaitForSeconds(duration);

        if (movement != null)
        {
            movement.motorForce = originalMotorForce;
        }
        isBoosted = false;
    }

    private IEnumerator ReverseEffect(float duration)
    {
        isReversed = true;
        yield return new WaitForSeconds(duration);
        isReversed = false;
    }

    public bool IsReversed()
    {
        return isReversed;
    }

    public bool IsSpinning()
    {
        return isSpinning;
    }
}
