using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public Transform player;
    public GameObject groundEnemyPrefab;
    public GameObject flyingEnemyPrefab;

    public float spawnInterval = 3f;
    public int maxActiveEnemies = 6;
    public float flyingEnemyChance = 0.4f;

    public float spawnDistanceFromPlayer = 12f;
    public float groundSpawnY = -2f;
    public float flyingSpawnY = 0.5f;
    public bool spawnFromBothSides = true;

    private float timer = 0f;
    private List<GameObject> activeEnemies = new List<GameObject>();

    void Update()
    {
        if (player != null)
        {
            for (int i = activeEnemies.Count - 1; i >= 0; i--)
            {
                if (activeEnemies[i] == null)
                {
                    activeEnemies.RemoveAt(i);
                }
            }

            timer += Time.deltaTime;

            if (timer >= spawnInterval && activeEnemies.Count < maxActiveEnemies)
            {
                SpawnEnemy();
                timer = 0f;
            }
        }
    }

    void SpawnEnemy()
    {
        bool spawnFlying = Random.value < flyingEnemyChance;
        GameObject prefabToSpawn;
        float spawnY;

        if (spawnFlying == true)
        {
            prefabToSpawn = flyingEnemyPrefab;
            spawnY = flyingSpawnY;
        }
        else
        {
            prefabToSpawn = groundEnemyPrefab;
            spawnY = groundSpawnY;
        }

        if (prefabToSpawn != null)
        {
            int side = 1;
            if (spawnFromBothSides == true && Random.value < 0.5f)
            {
                side = -1;
            }

            float spawnX = player.position.x + (side * spawnDistanceFromPlayer);
            Vector3 spawnPos = new Vector3(spawnX, spawnY, 0f);

            GameObject newEnemy = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
            activeEnemies.Add(newEnemy);
        }
    }
}