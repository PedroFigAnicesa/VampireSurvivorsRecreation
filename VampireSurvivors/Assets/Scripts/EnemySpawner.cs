
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Referências")]
    public GameObject enemyPrefab;
    public Transform player;
    public Camera mainCamera;

    [Header("Configurações de geração")]
    public float spawnInterval = 2f;
    public float spawnDistance = 2f;
    public float minSpawnInterval = 0.3f;

    private float nextSpawnTime;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        nextSpawnTime = Time.time + spawnInterval;
    }

    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnEnemy();
            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null || player == null || mainCamera == null)
            return;

        float cameraHeight = mainCamera.orthographicSize;
        float cameraWidth = cameraHeight * mainCamera.aspect;

        Vector2 cameraCenter = mainCamera.transform.position;

        float halfWidth = cameraWidth;
        float halfHeight = cameraHeight;

        int side = Random.Range(0, 4);

        Vector2 spawnPosition;

        switch (side)
        {
            case 0:
                spawnPosition = new Vector2(
                    Random.Range(-halfWidth, halfWidth),
                    halfHeight + spawnDistance
                );
                break;

            case 1:
                spawnPosition = new Vector2(
                    Random.Range(-halfWidth, halfWidth),
                    -halfHeight - spawnDistance
                );
                break;

            case 2:
                spawnPosition = new Vector2(
                    halfWidth + spawnDistance,
                    Random.Range(-halfHeight, halfHeight)
                );
                break;

            default:
                spawnPosition = new Vector2(
                    -halfWidth - spawnDistance,
                    Random.Range(-halfHeight, halfHeight)
                );
                break;
        }

        spawnPosition += cameraCenter;

        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }

    public void DecreaseSpawnInterval(float amount)
    {
        spawnInterval = Mathf.Max(
            minSpawnInterval,
            spawnInterval - amount
        );

        Debug.Log("Spawn Interval atual: " + spawnInterval);
    }
}
