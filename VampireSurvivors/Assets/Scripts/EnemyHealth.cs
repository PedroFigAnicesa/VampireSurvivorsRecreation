
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Configurações de vida")]
    public int maxHealth = 3;

    private int currentHealth;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        // Registra a eliminação
        if (LevelSystem.Instance != null)
        {
            LevelSystem.Instance.RegisterKill();
        }

        Destroy(gameObject);
    }
}
