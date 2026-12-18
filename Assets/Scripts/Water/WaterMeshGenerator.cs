using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class WaterMeshGenerator : MonoBehaviour
{
    [Header("Resolution")]
    public int xSegments = 80;
    public int zSegments = 80;
    public float width = 50f;
    public float length = 50f;

    private Mesh mesh;
    private Vector3[] vertices;

    void Awake()
    {
        GenerateMesh();
    }

    public void GenerateMesh()
    {
        mesh = new Mesh { name = "WaterMesh" };
        GetComponent<MeshFilter>().mesh = mesh;

        int vertCount = (xSegments + 1) * (zSegments + 1);
        vertices = new Vector3[vertCount];
        int[] triangles = new int[xSegments * zSegments * 6];

        int i = 0;
        for (int z = 0; z <= zSegments; z++)
        {
            for (int x = 0; x <= xSegments; x++)
            {
                float xPos = ((float)x / xSegments - 0.5f) * width;
                float zPos = ((float)z / zSegments - 0.5f) * length;
                vertices[i] = new Vector3(xPos, 0, zPos);
                i++;
            }
        }

        int tri = 0;
        for (int z = 0; z < zSegments; z++)
        {
            for (int x = 0; x < xSegments; x++)
            {
                int start = z * (xSegments + 1) + x;
                triangles[tri++] = start;
                triangles[tri++] = start + xSegments + 1;
                triangles[tri++] = start + 1;
                triangles[tri++] = start + 1;
                triangles[tri++] = start + xSegments + 1;
                triangles[tri++] = start + xSegments + 2;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
    }

    public Vector3[] GetVertices() => vertices;

    public void UpdateVertices(Vector3[] newVerts)
    {
        if (mesh == null || newVerts == null) return;
        vertices = newVerts;
        mesh.vertices = vertices;
        mesh.RecalculateNormals();
    }
}