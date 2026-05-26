using UnityEngine;

public enum PowerUpType
{
    YellowSpin,
    RedBoost,
    BlueReverse
}

public class PowerUp : MonoBehaviour
{
    public PowerUpType type;
    public float duration = 3f;
    public float rotationSpeed = 90f;

    private void Start()
    {
        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            collider.isTrigger = true;
        }
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PowerUpEffectManager effectManager = other.GetComponent<PowerUpEffectManager>();
            if (effectManager != null)
            {
                effectManager.ApplyPowerUp(type, duration);
                Destroy(gameObject);
            }
        }
    }
}
