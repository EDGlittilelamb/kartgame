using UnityEngine;

public class CarPhysics : MonoBehaviour, IVehicle
{
    private WheelCollider frontDriverW, frontPassengerW;
    private WheelCollider rearDriverW, rearPassengerW;
    private Transform frontDriverT, frontPassengerT;
    private Transform rearDriverT, rearPassengerT;

    private float maxSteerAngle;
    private float motorForce;
    private Rigidbody rb;

    public float MotorForce
    {
        get => motorForce;
        set => motorForce = value;
    }

    public float MaxSteerAngle => maxSteerAngle;

    public Rigidbody Rigidbody
    {
        get
        {
            if (rb == null) rb = GetComponent<Rigidbody>();
            return rb;
        }
    }

    public void Initialize(
        WheelCollider fdW, WheelCollider fpW, WheelCollider rdW, WheelCollider rpW,
        Transform fdT, Transform fpT, Transform rdT, Transform rpT,
        float steerAngle, float force)
    {
        frontDriverW = fdW;
        frontPassengerW = fpW;
        rearDriverW = rdW;
        rearPassengerW = rpW;
        frontDriverT = fdT;
        frontPassengerT = fpT;
        rearDriverT = rdT;
        rearPassengerT = rpT;
        maxSteerAngle = steerAngle;
        motorForce = force;
        rb = GetComponent<Rigidbody>();
    }

    public void Initialize(CarConfig config,
        WheelCollider fdW, WheelCollider fpW, WheelCollider rdW, WheelCollider rpW,
        Transform fdT, Transform fpT, Transform rdT, Transform rpT)
    {
        Initialize(fdW, fpW, rdW, rpW, fdT, fpT, rdT, rpT,
                   config.maxSteerAngle, config.motorForce);
    }

    public void FixedTick(float horizontalInput, float verticalInput)
    {
        Steer(horizontalInput);
        Accelerate(verticalInput);
        UpdateWheelPoses();
    }

    private void Steer(float horizontalInput)
    {
        float steeringAngle = maxSteerAngle * horizontalInput;
        frontDriverW.steerAngle = steeringAngle;
        frontPassengerW.steerAngle = steeringAngle;
    }

    private void Accelerate(float verticalInput)
    {
        frontDriverW.motorTorque = verticalInput * motorForce;
        frontPassengerW.motorTorque = verticalInput * motorForce;
    }

    private void UpdateWheelPoses()
    {
        UpdateWheelPose(frontDriverW, frontDriverT);
        UpdateWheelPose(frontPassengerW, frontPassengerT);
        UpdateWheelPose(rearDriverW, rearDriverT);
        UpdateWheelPose(rearPassengerW, rearPassengerT);
    }

    private void UpdateWheelPose(WheelCollider collider, Transform wheelTransform)
    {
        Vector3 pos = wheelTransform.position;
        Quaternion quat = wheelTransform.rotation;
        collider.GetWorldPose(out pos, out quat);
        wheelTransform.position = pos;
        wheelTransform.rotation = quat;
    }
}
