using UnityEngine;
using System.Collections;
public class SpawnMedKIt : MonoBehaviour
{
    public GameObject ShieldPackPrefab;
    public float spawnRangeX;
    public float spawnRangeY;
    public bool isSpawning = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // note I changed the health pack script to get this abomination to work
    // Hours lost down this rabbit hole = 5
    void Start()
    {
        StartCoroutine(SpawnShieldPackNow());
    }
    // Update is called once per frame
    void Update()
    {
    }
    IEnumerator SpawnShieldPackNow()
    {
        while (isSpawning == true)
        {
            Spawn();
            yield return new WaitForSeconds(20f);
        }
    }
    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);
        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY,
        0f);
        Destroy(Instantiate(ShieldPackPrefab, spawnPosition, Quaternion.identity), 5f);
    }
}
