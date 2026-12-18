using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float height = 3.2f;
    public float distance = 8.5f;
    public float mouseSensitivity = 3f;
    public float zoomSpeed = 7f;
    public float minDistance = 4f;
    public float maxDistance = 16f;
    public float followSpeed = 6f;

    private float yaw;
    private float pitch = 14f;
    private float currentDistance;
    private bool mouseLookActive;

    void Start()
    {
        currentDistance = distance;
        if (target != null)
            yaw = target.eulerAngles.y;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Mouse look override
        if (Input.GetMouseButton(1))
        {
            mouseLookActive = true;
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, -10f, 45f);
        }
        else
        {
            mouseLookActive = false;
        }

        // Zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        currentDistance = Mathf.Clamp(currentDistance - scroll * zoomSpeed, minDistance, maxDistance);

        // Always stay behind the drone unless mouse is held
        if (!mouseLookActive)
        {
            yaw = Mathf.LerpAngle(yaw, target.eulerAngles.y, Time.deltaTime * followSpeed);
            pitch = Mathf.Lerp(pitch, 14f, Time.deltaTime * followSpeed * 0.6f);
        }

        // Apply camera
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desiredPos = target.position + rot * new Vector3(0f, height, -currentDistance);

        transform.position = desiredPos;
        transform.LookAt(target.position + Vector3.up * 0.5f);
    }
}