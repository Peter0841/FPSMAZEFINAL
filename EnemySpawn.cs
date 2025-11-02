using System.Collections.Generic;
using UnityEngine;

using Random = System.Random;

public class EnemySpawn : MonoBehaviour
{
    public GameObject enemyPrefab;   
    public int desiredEnemyCount = 10;    

    private List<GameObject> liveEnemies = new List<GameObject>();
    Random rand = new Random();

    void Start()
    {
        for (int i = 0; i < desiredEnemyCount; i++)
        {
            SpawnEnemy();
        }
    }

    void Update()
    {
        for (int i = liveEnemies.Count - 1; i >= 0; i--)
        {
            if (liveEnemies[i] == null)
            {
                liveEnemies.RemoveAt(i);
            }
        }

        if (liveEnemies.Count < desiredEnemyCount)
        {
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        int mapWidth = 100; 
        int mapHeight = 100; 

        int enemyX = rand.Next(-mapWidth / 2, mapWidth / 2);
        int enemyZ = rand.Next(-mapHeight / 2, mapHeight / 2);

        GameObject newEnemy = Instantiate(enemyPrefab, new Vector3(enemyX, 1f, enemyZ), Quaternion.identity) as GameObject;
        liveEnemies.Add(newEnemy);
    }
}