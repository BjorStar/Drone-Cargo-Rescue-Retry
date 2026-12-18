using UnityEngine;
using System.Collections.Generic;

public class ElasticRope : MonoBehaviour
{
    [Header("Rope")]
    public int segmentCount = 6;
    public float segmentLength = 0.32f;
    public float springConstant = 900f;
    public float damping = 35f;
    public float massPerSegment = 0.04f;
    public float maxForce = 2500f;

    [Header("Correction")]
    [Range(0.5f, 1f)]
    public float correctionStrength = 0.95f;   // Higher = snaps back harder
    public float maxSwingAngle = 35f;          // Limits how far it can swing

    [Header("References")]
    public GameObject segmentPrefab;
    public Transform droneAttachmentPoint;

    private List<Rigidbody> segments = new List<Rigidbody>();
    private LineRenderer line;
    private float currentMaxForce;
    private bool isBroken;

    public float CurrentMaxForce => currentMaxForce;
    public float GetCurrentMaxForce() => currentMaxForce;
    public bool IsBroken => isBroken;

    void Start()
    {
        if (segmentPrefab == null || droneAttachmentPoint == null)
        {
            Debug.LogError("Missing Segment Prefab or Attachment Point");
            enabled = false;
            return;
        }

        BuildRope();
        SetupLine();
        IgnoreDroneCollision();
    }

    void BuildRope()
    {
        for (int i = 0; i < segmentCount; i++)
        {
            Vector3 pos = droneAttachmentPoint.position + Vector3.down * (i * segmentLength);
            GameObject go = Instantiate(segmentPrefab, pos, Quaternion.identity);
            go.name = "RopeSeg_" + i;

            Rigidbody rb = go.GetComponent<Rigidbody>();
            rb.mass = massPerSegment;
            rb.linearDamping = 2f;
            rb.angularDamping = 2f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            if (i == 0)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }

            segments.Add(rb);
        }

        segments[segments.Count - 1].gameObject.AddComponent<Magnet>();
    }

    void SetupLine()
    {
        line = gameObject.AddComponent<LineRenderer>();
        line.positionCount = segmentCount;
        line.startWidth = line.endWidth = 0.04f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = new Color(0.2f, 0.2f, 0.2f);
        line.endColor = new Color(0.35f, 0.35f, 0.35f);
    }

    void IgnoreDroneCollision()
    {
        Collider droneCol = droneAttachmentPoint.GetComponentInParent<Collider>();
        if (droneCol == null) return;

        foreach (var rb in segments)
        {
            Collider c = rb.GetComponent<Collider>();
            if (c != null)
                Physics.IgnoreCollision(c, droneCol, true);
        }
    }

    void FixedUpdate()
    {
        if (isBroken || segments.Count < 2) return;

        // Hard lock top segment
        segments[0].position = droneAttachmentPoint.position;


        currentMaxForce = 0f;

        // === Strong position correction (keeps it hanging straight) ===
        for (int i = 0; i < segments.Count - 1; i++)
        {
            Rigidbody a = segments[i];
            Rigidbody b = segments[i + 1];

            Vector3 idealPos = a.position + Vector3.down * segmentLength;
            Vector3 toIdeal = idealPos - b.position;

            // Pull strongly toward the ideal hanging position
            b.MovePosition(b.position + toIdeal * correctionStrength);

            // Kill excessive sideways velocity
            Vector3 vel = b.linearVelocity;
            vel.x *= 0.3f;
            vel.z *= 0.3f;
            b.linearVelocity = vel;
        }

        // === Spring forces (for stretch + breaking) ===
        for (int i = 0; i < segments.Count - 1; i++)
        {
            Rigidbody a = segments[i];
            Rigidbody b = segments[i + 1];

            Vector3 delta = b.position - a.position;
            float dist = delta.magnitude;
            if (dist < 0.001f) continue;

            Vector3 dir = delta.normalized;
            float stretch = dist - segmentLength;

            Vector3 force = dir * (stretch * springConstant);
            Vector3 relVel = b.linearVelocity - a.linearVelocity;
            force += relVel * damping;

            currentMaxForce = Mathf.Max(currentMaxForce, force.magnitude);

            if (force.magnitude > maxForce)
            {
                BreakRope(i);
                return;
            }

            if (!a.isKinematic)
                a.AddForce(force);

            b.AddForce(-force);
        }
    }

    void LateUpdate()
    {
        if (segments.Count > 0 && droneAttachmentPoint != null)
            segments[0].position = droneAttachmentPoint.position;

        if (line == null) return;
        for (int i = 0; i < segments.Count; i++)
            line.SetPosition(i, segments[i].position);
    }

    void BreakRope(int index)
    {
        isBroken = true;
        for (int i = index + 1; i < segments.Count; i++)
            segments[i].isKinematic = false;

        FindAnyObjectByType<GameManager>()?.RopeBroke();
    }

    public Rigidbody GetBottomSegment()
    {
        return segments.Count > 0 ? segments[segments.Count - 1] : null;
    }
}