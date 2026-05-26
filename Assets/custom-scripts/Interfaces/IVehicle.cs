using UnityEngine;

public interface IVehicle
{
    float MotorForce { get; set; }
    float MaxSteerAngle { get; }
    Rigidbody Rigidbody { get; }
}
