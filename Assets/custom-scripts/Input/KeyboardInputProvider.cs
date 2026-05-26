using UnityEngine;

public class KeyboardInputProvider : MonoBehaviour, IInputProvider
{
    public float HorizontalInput { get; private set; }
    public float VerticalInput { get; private set; }

    private PowerUpEffectManager effectManager;

    private void Awake()
    {
        effectManager = GetComponent<PowerUpEffectManager>();
    }

    public void UpdateInput()
    {
        if (effectManager != null && effectManager.IsSpinning())
        {
            HorizontalInput = 0;
            VerticalInput = 0;
            return;
        }

        HorizontalInput = Input.GetAxis("Horizontal");
        VerticalInput = -Input.GetAxis("Vertical");

        if (effectManager != null && effectManager.IsReversed())
        {
            HorizontalInput = -HorizontalInput;
            VerticalInput = -VerticalInput;
        }
    }
}
