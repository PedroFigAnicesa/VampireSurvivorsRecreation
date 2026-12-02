
using UnityEngine;

public class LevelSystem : MonoBehaviour
{
    public static LevelSystem Instance;

    [Header("Progressão")]
    public int currentLevel = 1;
    public int killsPerLevel = 10;
    public int enemiesKilled = 0;

    [Header("Bônus por nível")]
    public int damagePerLevel = 2;
    public float spawnReductionPerLevel = 0.1f;

    [Header("Referências")]
    public PlayerShooting2D playerShooting;
    public EnemySpawner enemySpawner;

    void Awake()
    {
        Instance = this;
    }

    public void RegisterKill()
    {
        enemiesKilled++;

        if (enemiesKilled >= killsPerLevel)
        {
            LevelUp();
        }
    }

    void LevelUp()
    {
        enemiesKilled -= killsPerLevel;
        currentLevel++;

        // Aumenta o dano do jogador
        playerShooting.IncreaseDamage(damagePerLevel);

        // Aumenta a frequência de geração dos inimigos
        enemySpawner.DecreaseSpawnInterval(spawnReductionPerLevel);

        Debug.Log("LEVEL UP! Nível atual: " + currentLevel);
    }
}
