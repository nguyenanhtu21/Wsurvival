using UnityEngine;
using System.Collections.Generic;

public class ItemAreaSpawner : MonoBehaviour
{
    [Header("Spawn Config")]
    public GameObject[] itemPrefabs;
    public int spawnAmount = 50;
    public Vector2 spawnRadius = new Vector2(50, 50);

    [Header("Respawn")]
    public bool respawn = false;
    public float respawnInterval = 120f;

    private List<GameObject> spawnedItems = new List<GameObject>();
    private float respawnTimer;

    void Start()
    {
        SpawnItems();
    }

    void SpawnItems()
    {
        for (int i = 0; i < spawnAmount; i++)
        {
            Vector3 pos = GetRandomPosition();
            GameObject prefab = itemPrefabs[Random.Range(0, itemPrefabs.Length)];

            GameObject item = Instantiate(prefab, pos, Quaternion.identity);
            spawnedItems.Add(item);
        }
    }

    Vector3 GetRandomPosition()
    {
        float x = Random.Range(-spawnRadius.x, spawnRadius.x);
        float z = Random.Range(-spawnRadius.y, spawnRadius.y);

        Vector3 pos = transform.position + new Vector3(x, 10f, z);

        if (Physics.Raycast(pos, Vector3.down, out RaycastHit hit, 50f))
            return hit.point;

        return transform.position;
    }

    private void Update()
    {
        if (!respawn) return;

        respawnTimer += Time.deltaTime;
        if (respawnTimer >= respawnInterval)
        {
            respawnTimer = 0;
            TryRespawnMissingItems();
        }
    }

    void TryRespawnMissingItems()
    {
        for (int i = 0; i < spawnedItems.Count; i++)
        {
            if (spawnedItems[i] == null)
            {
                Vector3 pos = GetRandomPosition();
                GameObject prefab = itemPrefabs[Random.Range(0, itemPrefabs.Length)];

                GameObject item = Instantiate(prefab, pos, Quaternion.identity);
                spawnedItems[i] = item;
            }
        }
    }
}
