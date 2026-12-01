using UnityEngine;
using System.Collections;
public class SpawnMedKIt : MonoBehaviour
{
    public GameObject MedKitPrefab;
    public float spawnRangeX;
    public float spawnRangeY;
    public bool isSpawning = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // note I changed the health pack script to get this abomination to work
    // Hours lost down this rabbit hole = 5
    void Start()
    {
        StartCoroutine(SpawnMedKitNow());
    }
    // Update is called once per frame
    void Update()
    {
    }
    IEnumerator SpawnMedKitNow()
    {
        while (isSpawning == true)
        {
            Spawn();
            yield return new WaitForSeconds(3f);
        }
    }
    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);
        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY,
        0f);
        Destroy(Instantiate(MedKitPrefab, spawnPosition, Quaternion.identity), 5f);
    }
}
