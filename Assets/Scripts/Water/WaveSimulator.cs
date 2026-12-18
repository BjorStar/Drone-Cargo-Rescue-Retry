using UnityEngine;

[RequireComponent(typeof(WaterMeshGenerator))]
public class WaveSimulator : MonoBehaviour
{
    public float amplitude = 0.4f;
    public float frequency = 0.5f;
    public float wavelength = 8f;
    public Vector2 direction = Vector2.right;

    private WaterMeshGenerator meshGen;
    private Vector3[] baseVertices;

    void Start()
    {
        meshGen = GetComponent<WaterMeshGenerator>();
        if (meshGen != null)
            baseVertices = meshGen.GetVertices();
    }

    void Update()
    {
        if (baseVertices == null || meshGen == null) return;

        Vector3[] verts = new Vector3[baseVertices.Length];
        float k = 2f * Mathf.PI / wavelength;
        Vector2 dir = direction.normalized;

        for (int i = 0; i < baseVertices.Length; i++)
        {
            Vector3 v = baseVertices[i];
            float phase = k * (dir.x * v.x + dir.y * v.z) - 2f * Mathf.PI * frequency * Time.time;
            v.y = amplitude * Mathf.Sin(phase);
            verts[i] = v;
        }

        meshGen.UpdateVertices(verts);
    }
}