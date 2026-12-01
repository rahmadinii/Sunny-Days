using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public GameObject[] itemPrefabs;
    public float spawnInterval = 1f;
    public float spawnXMin = -8f;
    public float spawnXMax = 8f;
    public float spawnY = -3.4187f; 

    void Start()
    {
        InvokeRepeating(nameof(SpawnItem), 1f, spawnInterval);
    }

    void SpawnItem()
    {
        if (itemPrefabs.Length == 0) return;

        int index = Random.Range(0, itemPrefabs.Length);
        GameObject item = itemPrefabs[index];

        if (item == null)
        {
            Debug.LogWarning("ItemPrefab null pada index: " + index);
            return;
        }

        float randomX = Random.Range(spawnXMin, spawnXMax);
        Vector2 spawnPos = new Vector2(randomX, spawnY);

        Instantiate(item, spawnPos, Quaternion.identity);
    }
}
