using UnityEngine;

public class RopeSegment : MonoBehaviour
{
    public Rigidbody rb;
    public int index;
    public bool isFixed;          // true only for the top segment

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();
    }

    public void SetFixed(bool value)
    {
        isFixed = value;
        rb.isKinematic = value;
    }
}