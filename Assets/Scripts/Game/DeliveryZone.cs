using UnityEngine;

public class DeliveryZone : MonoBehaviour
{
    public GameManager gameManager;
    public Vector3 zoneSize = new Vector3(8f, 3f, 8f);   // Adjust to match your zone

    void Update()
    {
        // Manual check every frame (more reliable than trigger for testing)
        Collider[] hits = Physics.OverlapBox(transform.position, zoneSize / 2f, transform.rotation);

        foreach (var hit in hits)
        {
            Crate crate = hit.GetComponent<Crate>();
            if (crate == null || crate.isDelivered) continue;

            Debug.Log("Found crate in zone: " + crate.name);

            crate.SetDelivered();
            gameManager?.RegisterDelivery(crate);

            Rigidbody rb = crate.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(Vector3.zero, zoneSize);
    }
}