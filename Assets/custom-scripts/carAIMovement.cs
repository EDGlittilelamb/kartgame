// credit: https://github.com/coderDarren/Unity3D-Cars

using UnityEngine;
using Unity.MLAgents;

public class carAIMovement : Agent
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
    private AIInput aiInput;
    private PowerUpEffectManager effectManager;
    private bool mlAgentsActive = false;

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

        aiInput = GetComponent<AIInput>();
        if (aiInput == null)
            aiInput = gameObject.AddComponent<AIInput>();

        effectManager = GetComponent<PowerUpEffectManager>();
    }

    private void Update()
    {
        if (!mlAgentsActive)
        {
            aiInput.SetActions(Input.GetAxis("Horizontal"), -Input.GetAxis("Vertical"));
        }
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
            h = aiInput.GetHorizontal();
            v = aiInput.GetVertical();

            if (effectManager != null && effectManager.IsReversed())
            {
                h = -h;
                v = -v;
            }
        }

        carPhysics.FixedTick(h, v);
    }

    public override void OnActionReceived(float[] vectorAction)
    {
        if (vectorAction != null && vectorAction.Length >= 2)
        {
            aiInput.SetActions(vectorAction[0], vectorAction[1]);
            mlAgentsActive = true;
        }
    }

    public override void Heuristic(float[] actionsOut)
    {
        actionsOut[0] = Input.GetAxis("Horizontal");
        actionsOut[1] = -Input.GetAxis("Vertical");
    }
}
