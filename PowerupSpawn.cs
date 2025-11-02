using System.Collections.Generic;
using UnityEngine;

using Random = System.Random;

public class PowerupSpawn : MonoBehaviour
{
    public GameObject powerupAmmoPrefb;
    public GameObject powerupHealthPrefb;
    public int desiredAmmoCount = 6;
    public int desiredHealthCount = 3;

    private List<GameObject> liveAmmoPowerups = new List<GameObject>();
    private List<GameObject> liveHealthPowerups = new List<GameObject>();
    Random rand = new Random();

    void Start()
    {
        for (int i = 0; i < desiredAmmoCount; i++)
        {
            spawnAmmo();
        }

        for (int i = 0; i < desiredHealthCount; i++)
        {
            spawnHealth();
        }
    }

    void Update()
    {
        for (int i = liveAmmoPowerups.Count - 1; i >= 0; i--)
        {
            if (liveAmmoPowerups[i] == null)
            {
                liveAmmoPowerups.RemoveAt(i);
            }
        }

        for (int i = liveHealthPowerups.Count - 1; i >= 0; i--)
        {
            if (liveHealthPowerups[i] == null)
            {
                liveHealthPowerups.RemoveAt(i);
            }
        }

        if (liveAmmoPowerups.Count < desiredAmmoCount)
        {
            spawnAmmo();
        }

        if (liveHealthPowerups.Count < desiredHealthCount)
        {
            spawnHealth();
        }
    }

    void spawnAmmo()
    {

        int mapWidth = 100;
        int mapHeight = 100;

        int ammoX = rand.Next(-mapWidth / 2, mapWidth / 2);
        int ammoZ = rand.Next(-mapHeight / 2, mapHeight / 2);

        GameObject newAmmo = Instantiate(powerupAmmoPrefb, new Vector3(ammoX, 0.3f, ammoZ), Quaternion.identity) as GameObject;
        liveAmmoPowerups.Add(newAmmo);
    }


    void spawnHealth()
    {
        int mapWidth = 100;
        int mapHeight = 100;

        int healthX = rand.Next(-mapWidth / 2, mapWidth / 2);
        int healthZ = rand.Next(-mapHeight / 2, mapHeight / 2);

        GameObject newHealth = Instantiate(powerupHealthPrefb, new Vector3(healthX, 0.3f, healthZ), Quaternion.identity) as GameObject;
        liveHealthPowerups.Add(newHealth);
    }
}