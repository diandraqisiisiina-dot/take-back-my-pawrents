using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnRate = 2f;
    private float timer = 0f;
    public float heightOffset = 1f;
    public float fixedHeight = 1f;
    public float minSpawnTime = 1f;
    public float maxSpawnTime = 3f;

    void Start()
    {
        SpawnPipe();
    }

    void Update()
    {
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            SpawnPipe();
            timer = 0;
        }
    }

    void SpawnPipe()
    {
        float randomX = transform.position.x + Random.Range(-2f, 2f);

        Vector3 spawnPosition = new Vector3(
            fixedHeight, 
            fixedHeight, 
            0
        );
        Instantiate(pipePrefab, spawnPosition, transform.rotation);
    }
}
