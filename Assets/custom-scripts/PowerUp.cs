using UnityEngine;

/// <summary>
/// 道具拾取组件 - 挂载在道具物体上，处理玩家碰撞拾取逻辑。
/// 道具类型枚举已分离到 PowerUpType.cs。
/// </summary>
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
