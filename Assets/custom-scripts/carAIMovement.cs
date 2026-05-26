// credit: https://github.com/coderDarren/Unity3D-Cars

using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;

public class carAIMovement : Agent
{
    [HideInInspector] public VehiclePhysicsController physicsController;
    private float[] pendingActions = new float[2];

    private void Awake()
    {
        physicsController = GetComponent<VehiclePhysicsController>();
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            sensor.AddObservation(rb.velocity);
            sensor.AddObservation(rb.angularVelocity);
        }

        if (physicsController != null)
        {
            sensor.AddObservation(physicsController.frontDriverW.steerAngle);
            sensor.AddObservation(physicsController.frontDriverW.rpm);
        }
    }

    public override void OnActionReceived(float[] vectorAction)
    {
        // vectorAction[0] = steering (-1 to 1)
        // vectorAction[1] = acceleration (-1 to 1)
        pendingActions[0] = Mathf.Clamp(vectorAction[0], -1f, 1f);
        pendingActions[1] = Mathf.Clamp(vectorAction[1], -1f, 1f);
    }

    public override void Heuristic(in ActionsOut actionsOut)
    {
        // Fallback to keyboard input when Behavior Type is set to "Heuristic Only" in Inspector.
        // ML-Agents calls this automatically, then feeds result into OnActionReceived.
        var actions = new float[2];
        actions[0] = Input.GetAxis("Horizontal");
        actions[1] = -Input.GetAxis("Vertical");
        actionsOut.ContinuousActions = actions;
    }

    private void FixedUpdate()
    {
        if (physicsController != null)
        {
            physicsController.ApplySteering(pendingActions[0]);
            physicsController.ApplyAcceleration(pendingActions[1]);
            physicsController.UpdateWheelPoses();
        }
    }
}
