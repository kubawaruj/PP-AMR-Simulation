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
    public float maxSpeed = 8f; //mo¿na zmieniæ na 10f ; by³o 5f

    [Header("Braking")]
    public float rollingResistanceBrake = 1000f;
    public float maxBrakeTorque = 3000f;


    public float motorTorque = 500f; //mo¿na zmieniæ na wiêkszy :D by³o 500f
    public float steerAngle = 30f;   // max steer angle 25f

    private float moveInput = 0f;
    private float turnInput = 0f;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("No rigidbody detected");
        }
    }

    public void SetAgentInputs(float moveInput, float turnInput)
    {
        this.moveInput = moveInput;
        this.turnInput = turnInput;
    }

    void FixedUpdate()
    {
        //MoveToGoalAgent will be choosing the values on the future else
        if (isControlled)
        {
            if (Keyboard.current.wKey.isPressed) moveInput = 1f;
            if (Keyboard.current.sKey.isPressed) moveInput = -1f;
            if (Keyboard.current.aKey.isPressed) turnInput = -1f;
            if (Keyboard.current.dKey.isPressed) turnInput = 1f;
        }
        float actualMotorTorque = motorTorque;

        //just zero the torque, trust
        if (rb.linearVelocity.magnitude >= maxSpeed && moveInput > 0)
        {
            actualMotorTorque = 0f;
        }

        colliderBL.motorTorque = moveInput * actualMotorTorque;
        colliderBR.motorTorque = moveInput * actualMotorTorque;
        colliderF.steerAngle = turnInput * steerAngle;


        float brakeToApply = 0f;
        if (moveInput == 0f)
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