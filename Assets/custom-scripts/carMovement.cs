// credit: https://github.com/coderDarren/Unity3D-Cars

using UnityEngine;

public class carMovement : MonoBehaviour
{
    [HideInInspector] public VehiclePhysicsController physicsController;
    private IInputProvider inputProvider;

    private void Awake()
    {
        physicsController = GetComponent<VehiclePhysicsController>();
        inputProvider = GetComponent<IInputProvider>();
    }

    private void FixedUpdate()
    {
        if (inputProvider != null)
            inputProvider.UpdateInput();

        if (physicsController != null)
        {
            float h = inputProvider != null ? inputProvider.HorizontalInput : 0f;
            float v = inputProvider != null ? inputProvider.VerticalInput : 0f;
            physicsController.ApplySteering(h);
            physicsController.ApplyAcceleration(v);
            physicsController.UpdateWheelPoses();
        }
    }
}
