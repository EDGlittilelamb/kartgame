public interface IVehicleController
{
    float MotorForce { get; set; }
    float MaxSteerAngle { get; }
    void ApplySteering(float horizontalInput);
    void ApplyAcceleration(float verticalInput);
    void UpdateWheelPoses();
}
