// credit: https://github.com/coderDarren/Unity3D-Cars

using UnityEngine;

public class carMovement : MonoBehaviour
{
    public WheelCollider frontDriverW, frontPassengerW;
    public WheelCollider rearDriverW, rearPassengerW;
    public Transform frontDriverT, frontPassengerT;
    public Transform rearDriverT, rearPassengerT;
    public float maxSteerAngle = 15;
    public float motorForce = 500;

    [Tooltip("Optional: assign a CarConfig ScriptableObject to override maxSteerAngle and motorForce")]
    public CarConfig carConfig;

    private CarPhysics carPhysics;
    private ICarInput input;
    private PowerUpEffectManager effectManager;

    private void Start()
    {
        carPhysics = GetComponent<CarPhysics>();
        if (carPhysics == null)
            carPhysics = gameObject.AddComponent<CarPhysics>();

        if (carConfig != null)
        {
            carPhysics.Initialize(carConfig,
                frontDriverW, frontPassengerW, rearDriverW, rearPassengerW,
                frontDriverT, frontPassengerT, rearDriverT, rearPassengerT);
        }
        else
        {
            carPhysics.Initialize(
                frontDriverW, frontPassengerW, rearDriverW, rearPassengerW,
                frontDriverT, frontPassengerT, rearDriverT, rearPassengerT,
                maxSteerAngle, motorForce);
        }

        input = GetComponent<PlayerKeyboardInput>();
        if (input == null)
            input = gameObject.AddComponent<PlayerKeyboardInput>();

        effectManager = GetComponent<PowerUpEffectManager>();
    }

    private void FixedUpdate()
    {
        float h, v;

        if (effectManager != null && effectManager.IsSpinning())
        {
            h = 0;
            v = 0;
        }
        else
        {
            h = input.GetHorizontal();
            v = input.GetVertical();

            if (effectManager != null && effectManager.IsReversed())
            {
                h = -h;
                v = -v;
            }
        }

        carPhysics.FixedTick(h, v);
    }
}
