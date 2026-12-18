using UnityEngine;

public class Crate : MonoBehaviour
{
    [Header("Stats")]
    public float weight = 10f;
    public bool isAttached;
    public bool isDelivered;

    [Header("Visuals")]
    public GameObject indicator;

    [Header("Respawn")]
    public Transform safeRespawnPoint;
    public float fallLimit = -25f;

    private Rigidbody rb;
    private Vector3 originalPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        originalPosition = transform.position;

        // Auto-find indicator
        if (indicator == null)
        {
            Transform found = transform.Find("Indicator");
            if (found != null)
                indicator = found.gameObject;
            else
            {
                foreach (Transform child in transform)
                {
                    string n = child.name.ToLower();
                    if (n.Contains("indicator") || n.Contains("marker") || n.Contains("arrow"))
                    {
                        indicator = child.gameObject;
                        break;
                    }
                }
            }
        }

        ApplyColor();
        UpdateIndicator();
    }

    void Update()
    {
        if (!isAttached && !isDelivered && transform.position.y < fallLimit)
            Respawn();

        // Keep indicator off once delivered
        if (isDelivered && indicator != null && indicator.activeSelf)
            indicator.SetActive(false);
    }

    void ApplyColor()
    {
        Renderer rend = GetComponent<Renderer>();
        if (rend == null) return;

        if (weight <= 15f)
            rend.material.color = Color.yellow;
        else if (weight <= 60f)
            rend.material.color = new Color(1f, 0.5f, 0f);
        else
            rend.material.color = Color.red;
    }

    public void Attach()
    {
        isAttached = true;
        if (rb != null) rb.isKinematic = true;
        UpdateIndicator();
    }

    public void Detach()
    {
        isAttached = false;
        if (rb != null) rb.isKinematic = false;
        UpdateIndicator();
    }

    public void SetDelivered()
    {
        isDelivered = true;
        isAttached = false;
        transform.SetParent(null);

        // Force indicator off
        if (indicator != null)
            indicator.SetActive(false);

        // Also search children just in case
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            string n = child.name.ToLower();
            if (n.Contains("indicator") || n.Contains("marker") || n.Contains("arrow"))
                child.gameObject.SetActive(false);
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }

    void UpdateIndicator()
    {
        if (indicator != null)
            indicator.SetActive(!isAttached && !isDelivered);
    }

    public void Respawn()
    {
        Vector3 target = safeRespawnPoint != null ? safeRespawnPoint.position : originalPosition;

        transform.position = target;
        transform.rotation = Quaternion.identity;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = false;
        }

        isAttached = false;
        isDelivered = false;
        UpdateIndicator();
    }
}