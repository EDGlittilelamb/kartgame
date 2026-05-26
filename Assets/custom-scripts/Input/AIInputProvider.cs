using UnityEngine;

public class AIInputProvider : MonoBehaviour, IInputProvider
{
    public float HorizontalInput { get; private set; }
    public float VerticalInput { get; private set; }

    public void UpdateInput()
    {
        // Current behavior: reads from Input.GetAxis (same as original carAIMovement.GetInput)
        // Future: ML-Agents OnActionReceived can call SetInput() to override
        HorizontalInput = Input.GetAxis("Horizontal");
        VerticalInput = -Input.GetAxis("Vertical");
    }

    /// <summary>
    /// Allows external systems (e.g., ML-Agents) to set input values directly.
    /// </summary>
    public void SetInput(float horizontal, float vertical)
    {
        HorizontalInput = horizontal;
        VerticalInput = vertical;
    }
}
