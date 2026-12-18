using UnityEngine;

public class DistanceScaler : MonoBehaviour
{
    public float minScale = 0.3f;
    public float maxScale = 2.5f;
    public float minDistance = 5f;
    public float maxDistance = 40f;

    private Transform cam;

    void Start()
    {
        cam = Camera.main.transform;
    }

    void LateUpdate()
    {
        if (cam == null) return;

        float dist = Vector3.Distance(transform.position, cam.position);
        float t = Mathf.InverseLerp(minDistance, maxDistance, dist);
        float scale = Mathf.Lerp(minScale, maxScale, t);

        transform.localScale = Vector3.one * scale;
    }
}
