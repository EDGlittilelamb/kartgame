using System.Collections;
using UnityEngine;

public class PowerUpEffectManager : MonoBehaviour
{
    private carMovement movement;
    private Rigidbody rb;
    private bool isReversed = false;
    private bool isBoosted = false;
    private bool isSpinning = false;
    private float originalMotorForce;
    private Vector3 originalVelocity;
    private float rotationSpeed = 360f;

    private void Start()
    {
        movement = GetComponent<carMovement>();
        rb = GetComponent<Rigidbody>();
        if (movement != null)
        {
            originalMotorForce = movement.motorForce;
        }
    }

    public void ApplyPowerUp(PowerUpType type, float duration)
    {
        StopAllCoroutines();
        ResetAllEffects();

        switch (type)
        {
            case PowerUpType.YellowSpin:
                StartCoroutine(SpinEffect(duration));
                break;
            case PowerUpType.RedBoost:
                StartCoroutine(BoostEffect(duration));
                break;
            case PowerUpType.BlueReverse:
                StartCoroutine(ReverseEffect(duration));
                break;
        }
    }

    private void ResetAllEffects()
    {
        if (movement != null)
        {
            movement.motorForce = originalMotorForce;
        }
        isReversed = false;
        isBoosted = false;
        isSpinning = false;
    }

    private IEnumerator SpinEffect(float duration)
    {
        isSpinning = true;
        float elapsed = 0f;

        if (rb != null)
        {
            originalVelocity = rb.velocity;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            if (rb != null)
            {
                transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
            }
            yield return null;
        }

        if (rb != null)
        {
            rb.angularVelocity = Vector3.zero;
            rb.velocity = originalVelocity * 0.3f;
        }
        isSpinning = false;
    }

    private IEnumerator BoostEffect(float duration)
    {
        isBoosted = true;
        if (movement != null)
        {
            movement.motorForce = originalMotorForce * 3f;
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

    public bool IsBoosted()
    {
        return isBoosted;
    }
}
