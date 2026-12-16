using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float velMulti = 20f;
    public float maxMulti = 200f;
    public float breakFactor = 0f;
    public float pitchSpeed = 60f;     
    public float yawSpeed = 50f;      
    public float maxPitchAngle = 45f; 
    public float maxRollAngle = 35f;   
    public float rotationSmooth = 8f; 

    private Rigidbody rb;
    private InputAction leverAction;
    private InputAction stickAction;

    private Vector2 smoothInput;
    private float speed;
    private float targetPitch;
    private float targetYaw;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        var playerInput = GetComponent<PlayerInput>();
        leverAction = playerInput.actions["SpeedLever"];
        stickAction = playerInput.actions["Movement"];

        targetYaw = transform.eulerAngles.y;
    }

    private void Update()
    {
        
        float speedFactor = leverAction.ReadValue<float>();
        Vector2 rawMovement = stickAction.ReadValue<Vector2>();

        speed = Mathf.Max(0f, speedFactor - breakFactor);

        smoothInput = Vector2.Lerp(smoothInput, rawMovement, Time.deltaTime * rotationSmooth);
    }

    private void FixedUpdate()
    {
        rb.linearVelocity += transform.forward * speed * velMulti;
        if (rb.linearVelocity.magnitude > 20.0f) rb.linearVelocity = transform.forward * speed * maxMulti;
        rb.useGravity = rb.linearVelocity.magnitude <= 1.0f;

        targetPitch += smoothInput.y * pitchSpeed * Time.fixedDeltaTime;
        //targetPitch = Mathf.Clamp(targetPitch, -maxPitchAngle, maxPitchAngle);

        targetYaw += smoothInput.x * yawSpeed * Time.fixedDeltaTime;
        float targetRoll = -smoothInput.x * maxRollAngle;

        Quaternion targetRotation = Quaternion.Euler(targetPitch, targetYaw, targetRoll);
        Quaternion nextRotation = Quaternion.Slerp(rb.rotation, targetRotation, Time.fixedDeltaTime * rotationSmooth);

        rb.MoveRotation(nextRotation);
    }
}
