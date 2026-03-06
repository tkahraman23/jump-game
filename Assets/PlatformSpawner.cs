using UnityEngine;
using System.Collections.Generic;

public class PlatformSpawner : MonoBehaviour
{
    [Header("Prefab Ayarları")]
    [SerializeField] private GameObject platformPrefab;
    [SerializeField] private GameObject movingPlatformPrefab;
    [SerializeField] private GameObject trapPrefab;
    [SerializeField] private GameObject rocketPrefab;

    [Header("Spawn Olasılıkları (%)")]
    [SerializeField] [Range(0, 100)] private float platformChance = 60f;
    [SerializeField] [Range(0, 100)] private float movingPlatformChance = 15f;
    [SerializeField] [Range(0, 100)] private float trapChance = 15f;
    [SerializeField] [Range(0, 100)] private float rocketChance = 10f;

    [Header("Platform Ayarları")]
    [SerializeField] private int numberOfPlatforms = 25;

    [Header("Spawn Alanı")]
    [SerializeField] private float levelWidth = 2f;
    [SerializeField] private float movingPlatformWidth = 1.2f;
    [SerializeField] private float minY = 1.0f;
    [SerializeField] private float maxY = 1.8f;

    [Header("İlk Platformlar")]
    [SerializeField] private float initialMinY = 0.8f;
    [SerializeField] private float initialMaxY = 1.4f;

    [Header("Özel Obje Mesafeleri")]
    [SerializeField] private int minPlatformsBetweenSpecials = 3;
    [SerializeField] private float powerUpYOffset = 0.5f;
    private int platformsSinceLastSpecial = 0;

    [Header("Optimizasyon")]
    [SerializeField] private float despawnDistance = 10f;
    [SerializeField] private float spawnCheckInterval = 0.2f;

    [Header("Referanslar")]
    [SerializeField] private Transform player;

    private List<GameObject> activePlatforms = new List<GameObject>();
    private float highestPlatformY;
    private float lastCheckTime;
    private bool hasSpawnedInitial = false;

    private void Awake()
    {
        FindPlayerIfNeeded();
    }

    private void Start()
    {
        FindPlayerIfNeeded();
        
        if (!hasSpawnedInitial)
        {
            ClearAllPlatforms();
            SpawnInitialPlatforms();
            hasSpawnedInitial = true;
        }
    }

    private void ClearAllPlatforms()
    {
        foreach (GameObject platform in activePlatforms)
        {
            if (platform != null)
            {
                Destroy(platform);
            }
        }
        activePlatforms.Clear();
    }

    private void FindPlayerIfNeeded()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }
    }

    private void Update()
    {
        if (player == null)
        {
            FindPlayerIfNeeded();
            return;
        }

        if (Time.time - lastCheckTime >= spawnCheckInterval)
        {
            lastCheckTime = Time.time;
            CheckAndSpawnPlatforms();
            CleanupOldPlatforms();
        }
    }

    private void SpawnInitialPlatforms()
    {
        float startY = 0f;
        if (player != null)
        {
            startY = player.position.y - 0.5f;
        }

        Vector3 firstPlatformPos = new Vector3(0f, startY, 0f);
        GameObject firstPlatform = Instantiate(platformPrefab, firstPlatformPos, Quaternion.identity);
        activePlatforms.Add(firstPlatform);
        Debug.Log("İlk platform oluşturuldu: " + firstPlatformPos);

        float currentY = startY + Random.Range(initialMinY, initialMaxY);

        for (int i = 1; i < numberOfPlatforms; i++)
        {
            float randomX = Random.Range(-levelWidth, levelWidth);
            Vector3 spawnPos = new Vector3(randomX, currentY, 0f);

            GameObject platform = Instantiate(platformPrefab, spawnPos, Quaternion.identity);
            activePlatforms.Add(platform);
            Debug.Log("Platform " + i + " oluşturuldu: " + spawnPos);

            currentY += Random.Range(initialMinY, initialMaxY);
        }

        highestPlatformY = currentY;
        
        Debug.Log("Toplam platform: " + activePlatforms.Count + " | En yüksek Y: " + highestPlatformY);
    }

    private void CheckAndSpawnPlatforms()
    {
        if (player == null) return;

        float playerY = player.position.y;
        float spawnThreshold = playerY + 8f;

        while (highestPlatformY < spawnThreshold)
        {
            SpawnPlatform();
        }
    }

    private void SpawnPlatform()
    {
        float newY = highestPlatformY + Random.Range(minY, maxY);
        
        bool isMoving = ShouldSpawnMovingPlatform();
        
        float spawnWidth = isMoving ? movingPlatformWidth : levelWidth;
        float randomX = Random.Range(-spawnWidth, spawnWidth);

        Vector3 spawnPos = new Vector3(randomX, newY, 0f);
        
        GameObject platformPrefabToUse = isMoving ? movingPlatformPrefab : platformPrefab;
        if (platformPrefabToUse == null) platformPrefabToUse = platformPrefab;
        
        GameObject platform = Instantiate(platformPrefabToUse, spawnPos, Quaternion.identity);
        activePlatforms.Add(platform);

        TrySpawnPowerUp(spawnPos);

        highestPlatformY = newY;
    }

    private bool ShouldSpawnMovingPlatform()
    {
        float roll = Random.Range(0f, 100f);
        return roll < movingPlatformChance && movingPlatformPrefab != null;
    }

    private void TrySpawnPowerUp(Vector3 platformPos)
    {
        platformsSinceLastSpecial++;

        if (platformsSinceLastSpecial < minPlatformsBetweenSpecials)
        {
            return;
        }

        float roll = Random.Range(0f, 100f);
        float totalSpecialChance = trapChance + rocketChance;

        if (roll >= totalSpecialChance)
        {
            return;
        }

        GameObject powerUpPrefab = null;

        if (roll < trapChance)
        {
            powerUpPrefab = trapPrefab;
        }
        else
        {
            powerUpPrefab = rocketPrefab;
        }

        if (powerUpPrefab != null)
        {
            Vector3 powerUpPos = new Vector3(platformPos.x, platformPos.y + powerUpYOffset, 0f);
            GameObject powerUp = Instantiate(powerUpPrefab, powerUpPos, Quaternion.identity);
            activePlatforms.Add(powerUp);
            platformsSinceLastSpecial = 0;
        }
    }

    private void CleanupOldPlatforms()
    {
        if (player == null) return;

        float cleanupY = player.position.y - despawnDistance;

        for (int i = activePlatforms.Count - 1; i >= 0; i--)
        {
            if (activePlatforms[i] == null)
            {
                activePlatforms.RemoveAt(i);
                continue;
            }

            if (activePlatforms[i].transform.position.y < cleanupY)
            {
                Destroy(activePlatforms[i]);
                activePlatforms.RemoveAt(i);
            }
        }
    }
}
