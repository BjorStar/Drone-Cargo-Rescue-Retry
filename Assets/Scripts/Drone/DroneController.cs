using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DroneController : MonoBehaviour
{
    [Header("Thrust")]
    public float thrustPower = 55f;
    public float verticalSensitivity = 1.8f;

    [Header("Rotation")]
    public float turnSpeed = 100f;
    public float maxTiltAngle = 30f;
    public float tiltSmooth = 8f;
    public float stabilizationSpeed = 5f;

    private Rigidbody rb;
    private float thrustInput;
    private float targetPitch;
    private float targetRoll;
    private float currentYaw;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 3.5f;
        rb.linearDamping = 0.8f;
        rb.angularDamping = 8f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        currentYaw = transform.eulerAngles.y;
    }

    void Update()
    {
        // W/S
        thrustInput = 0f;
        if (Input.GetKey(KeyCode.W)) thrustInput = 1f;
        if (Input.GetKey(KeyCode.S)) thrustInput = -1f;

        // A/D yaw — accumulate safely (no 360 jump)
        float yawInput = 0f;
        if (Input.GetKey(KeyCode.A)) yawInput = -1f;
        if (Input.GetKey(KeyCode.D)) yawInput = 1f;
        currentYaw += yawInput * turnSpeed * Time.deltaTime;

        // Arrows
        float pitchIn = 0f;
        float rollIn = 0f;
        if (Input.GetKey(KeyCode.UpArrow)) pitchIn = 1f;
        if (Input.GetKey(KeyCode.DownArrow)) pitchIn = -1f;
        if (Input.GetKey(KeyCode.LeftArrow)) rollIn = 1f;
        if (Input.GetKey(KeyCode.RightArrow)) rollIn = -1f;

        targetPitch = pitchIn * maxTiltAngle;
        targetRoll = rollIn * maxTiltAngle;

        if (Mathf.Abs(pitchIn) < 0.1f)
            targetPitch = Mathf.Lerp(targetPitch, 0f, Time.deltaTime * stabilizationSpeed);
        if (Mathf.Abs(rollIn) < 0.1f)
            targetRoll = Mathf.Lerp(targetRoll, 0f, Time.deltaTime * stabilizationSpeed);
    }

    void FixedUpdate()
    {
        ApplyThrust();
        ApplyRotation();
    }

    void ApplyThrust()
    {
        float finalThrust;

        if (Mathf.Abs(thrustInput) > 0.1f)
            finalThrust = thrustInput * verticalSensitivity;
        else
        {
            float angle = Vector3.Angle(transform.up, Vector3.up);
            float needed = rb.mass * Physics.gravity.magnitude;
            finalThrust = (needed / Mathf.Max(0.35f, Mathf.Cos(angle * Mathf.Deg2Rad))) / thrustPower;
        }

        rb.AddForce(transform.up * finalThrust * thrustPower);
    }

    void ApplyRotation()
    {
        // Build rotation from our own yaw + smoothed pitch/roll
        // This avoids Euler 360° wrapping issues
        float pitch = Mathf.LerpAngle(GetPitch(), targetPitch, Time.deltaTime * tiltSmooth);
        float roll = Mathf.LerpAngle(GetRoll(), targetRoll, Time.deltaTime * tiltSmooth);

        Quaternion desired = Quaternion.Euler(pitch, currentYaw, roll);
        rb.MoveRotation(Quaternion.Slerp(rb.rotation, desired, Time.deltaTime * 12f));
    }

    float GetPitch()
    {
        float p = transform.eulerAngles.x;
        return p > 180f ? p - 360f : p;
    }

    float GetRoll()
    {
        float r = transform.eulerAngles.z;
        return r > 180f ? r - 360f : r;
    }
}