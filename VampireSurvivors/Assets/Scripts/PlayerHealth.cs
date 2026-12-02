
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida do jogador")]
    public int maxHealth = 50;
    public int currentHealth;

    [Header("Dano recebido")]
    public int damagePerHit = 2;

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
        currentHealth = Mathf.Max(currentHealth, 0);

        Debug.Log("Vida atual: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(damagePerHit);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            TakeDamage(damagePerHit);
        }
    }

    void Die()
    {
        isDead = true;

        PlayerMovement movement = GetComponent<PlayerMovement>();
        PlayerShooting2D shooting = GetComponent<PlayerShooting2D>();

        if (movement != null)
            movement.enabled = false;

        if (shooting != null)
            shooting.enabled = false;

        Debug.Log("PLAYER MORREU!");
    }
}
