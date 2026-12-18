using UnityEngine;

public class CrateSpawner : MonoBehaviour
{
    public GameObject cratePrefab;          // Your crate prefab
    public int numberOfCrates = 6;
    public Vector2 areaSize = new Vector2(40f, 40f);  // How big the spawn area is
    public float spawnHeight = 2f;          // Height above water
    public float[] possibleWeights = { 10f, 50f, 100f };

    void Start()
    {
        SpawnCrates();
    }

    void SpawnCrates()
    {
        if (cratePrefab == null)
        {
            Debug.LogError("Assign a Crate Prefab!");
            return;
        }

        for (int i = 0; i < numberOfCrates; i++)
        {
            // Random position
            float x = Random.Range(-areaSize.x / 2f, areaSize.x / 2f);
            float z = Random.Range(-areaSize.y / 2f, areaSize.y / 2f);
            Vector3 pos = new Vector3(x, spawnHeight, z) + transform.position;

            GameObject crate = Instantiate(cratePrefab, pos, Quaternion.identity);

            // Random weight
            Crate crateScript = crate.GetComponent<Crate>();
            if (crateScript != null)
            {
                float weight = possibleWeights[Random.Range(0, possibleWeights.Length)];
                crateScript.weight = weight;
            }
        }
    }
}