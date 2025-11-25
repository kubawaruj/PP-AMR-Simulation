using UnityEngine;
using UnityEngine.InputSystem;

public class VehicleController : MonoBehaviour
{
    private Rigidbody rb;
    public int vehicleId = 0;
    
    [Header("Manual Control")]
    public bool isControlled = false;

    [Header("Wheels (colliders)")]
    public WheelCollider colliderF;
    public WheelCollider colliderBL;
    public WheelCollider colliderBR;

    [Header("Wheels (visual meshes)")]
    public Transform meshF;
    public Transform meshBL;
    public Transform meshBR;


    [Header("Velocity")]
    public float currentSpeed; // m/s
    public float maxSpeed = 5f;

    [Header("Braking")]
    public float rollingResistanceBrake = 1000f;
    public float maxBrakeTorque = 3000f;


    public float motorTorque = 500f; 
    public float steerAngle = 25f;   // max steer angle

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("No rigidbody detected");
        }
    }

    void FixedUpdate()
    {
        float move = 0f;
        float turn = 0f;
        //MoveToGoalAgent will be choosing the values on the future else
        if (isControlled)
        {
            if (Keyboard.current.wKey.isPressed) move = 1f;
            if (Keyboard.current.sKey.isPressed) move = -1f;
            if (Keyboard.current.aKey.isPressed) turn = -1f;
            if (Keyboard.current.dKey.isPressed) turn = 1f;
        }
        float actualMotorTorque = motorTorque;

        //just zero the torque, trust
        if (rb.linearVelocity.magnitude >= maxSpeed && move > 0)
        {
            actualMotorTorque = 0f;
        }

        colliderBL.motorTorque = move * actualMotorTorque;
        colliderBR.motorTorque = move * actualMotorTorque;
        colliderF.steerAngle = turn * steerAngle;


        float brakeToApply = 0f;
        if (move == 0f) 
        {
            if (rb.linearVelocity.magnitude > 0.1f)
            {
                brakeToApply = rollingResistanceBrake;
            }
        }
        
        colliderF.brakeTorque = brakeToApply;
        colliderBL.brakeTorque = brakeToApply;
        colliderBR.brakeTorque = brakeToApply;


        UpdateWheel(colliderF, meshF);
        UpdateWheel(colliderBL, meshBL);
        UpdateWheel(colliderBR, meshBR);
        if (rb != null)
        {
            currentSpeed = rb.linearVelocity.magnitude;
            //Debug.Log($"Current velocity {currentSpeed}");
        }
    }

    void UpdateWheel(WheelCollider col, Transform mesh)
    {
        
        Vector3 pos;
        Quaternion rot;
        col.GetWorldPose(out pos, out rot);

        mesh.position = pos;
        mesh.rotation = rot;
    }
}