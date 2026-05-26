using UnityEngine;

public class VehiclePhysicsController : MonoBehaviour, IVehicleController
{
    [Header("Wheel Colliders")]
    public WheelCollider frontDriverW;
    public WheelCollider frontPassengerW;
    public WheelCollider rearDriverW;
    public WheelCollider rearPassengerW;

    [Header("Wheel Transforms")]
    public Transform frontDriverT;
    public Transform frontPassengerT;
    public Transform rearDriverT;
    public Transform rearPassengerT;

    [Header("Vehicle Settings")]
    public float maxSteerAngle = 15f;
    public float motorForce = 500f;

    [Tooltip("Optional: override settings from a ScriptableObject config")]
    public CarConfigAsset config;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (config != null)
        {
            maxSteerAngle = config.maxSteerAngle;
            motorForce = config.motorForce;

            if (rb != null)
            {
                Vector3 com = rb.centerOfMass;
                com.y = config.centerOfMassYOffset;
                rb.centerOfMass = com;
            }
        }
    }

    public float MotorForce
    {
        get { return motorForce; }
        set { motorForce = value; }
    }

    public float MaxSteerAngle
    {
        get { return maxSteerAngle; }
    }

    public void ApplySteering(float horizontalInput)
    {
        float steeringAngle = maxSteerAngle * horizontalInput;
        frontDriverW.steerAngle = steeringAngle;
        frontPassengerW.steerAngle = steeringAngle;
    }

    public void ApplyAcceleration(float verticalInput)
    {
        frontDriverW.motorTorque = verticalInput * motorForce;
        frontPassengerW.motorTorque = verticalInput * motorForce;
    }

    public void UpdateWheelPoses()
    {
        UpdateWheelPose(frontDriverW, frontDriverT);
        UpdateWheelPose(frontPassengerW, frontPassengerT);
        UpdateWheelPose(rearDriverW, rearDriverT);
        UpdateWheelPose(rearPassengerW, rearPassengerT);
    }

    private void UpdateWheelPose(WheelCollider _collider, Transform _transform)
    {
        Vector3 _pos = _transform.position;
        Quaternion _quat = _transform.rotation;

        _collider.GetWorldPose(out _pos, out _quat);

        _transform.position = _pos;
        _transform.rotation = _quat;
    }
}
