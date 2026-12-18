
using UnityEngine;
using System.Collections;

public class StarSpawner : MonoBehaviour
{
    public GameObject starPrefab;
    public int totalStars = 15;
    public float spawnInterval = 1.5f;
    public float spawnRangeX = 7f;

    void Start()
    {
        StartCoroutine(SpawnStars());
    }

    IEnumerator SpawnStars()
    {
        for (int i = 0; i < totalStars; i++)
        {
            float randomX = Random.Range(-spawnRangeX, spawnRangeX);
            Vector3 spawnPosition = new Vector3(randomX, 5f, 0f);

            Instantiate(starPrefab, spawnPosition, Quaternion.identity);

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
