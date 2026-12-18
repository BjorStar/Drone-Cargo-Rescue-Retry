using UnityEngine;
using System.Collections.Generic;

public class Magnet : MonoBehaviour
{
    [Header("Pickup")]
    public float attractRange = 2.2f;
    public float attachDistance = 1.1f;
    public float pullStrength = 1.5f;
    public KeyCode releaseKey = KeyCode.Space;
    public float pickupCooldown = 3f;

    private readonly List<Crate> attached = new List<Crate>();
    private float cooldownTimer;

    public int AttachedCount => attached.Count;

    void Update()
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        if (Input.GetKeyDown(releaseKey))
            ReleaseAll();
    }

    void FixedUpdate()
    {
        if (cooldownTimer <= 0f)
            Attract();
    }

    void Attract()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, attractRange);

        foreach (var hit in hits)
        {
            Crate crate = hit.GetComponent<Crate>();
            if (crate == null || crate.isAttached || crate.isDelivered) continue;

            float dist = Vector3.Distance(transform.position, crate.transform.position);

            if (dist <= attachDistance)
                Attach(crate);
            else
            {
                Rigidbody rb = crate.GetComponent<Rigidbody>();
                if (rb != null && !rb.isKinematic)
                {
                    Vector3 dir = (transform.position - crate.transform.position).normalized;
                    rb.AddForce(dir * pullStrength, ForceMode.Acceleration);
                }
            }
        }
    }

    void Attach(Crate crate)
    {
        if (attached.Contains(crate)) return;

        crate.Attach();
        attached.Add(crate);

        // Stick to the rope
        crate.transform.SetParent(transform);
        crate.transform.localPosition = Vector3.down * (0.5f + attached.Count * 0.6f);

        Rigidbody rb = crate.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    public void ReleaseAll()
    {
        foreach (var crate in attached)
        {
            if (crate == null) continue;

            crate.Detach();
            crate.transform.SetParent(null);

            Rigidbody rb = crate.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.WakeUp();
            }
        }

        attached.Clear();
        cooldownTimer = pickupCooldown;
    }
}