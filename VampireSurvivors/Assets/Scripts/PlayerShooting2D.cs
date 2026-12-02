
using UnityEngine;

public class PlayerShooting2D : MonoBehaviour
{
    [Header("Configurações do projétil")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 12f;
    public float spawnDistance = 0.8f;

    [Header("Configurações de tiro")]
    public float fireCooldown = 0.5f;

    [Header("Dano")]
    public int bulletDamage = 1;

    private float nextFireTime = 0f;

    void Update()
    {
        if (Time.time >= nextFireTime)
        {
            Transform nearestEnemy = FindNearestEnemy();

            if (nearestEnemy != null)
            {
                Shoot(nearestEnemy);
                nextFireTime = Time.time + fireCooldown;
            }
        }
    }

    Transform FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        Transform nearestEnemy = null;
        float nearestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy.transform;
            }
        }

        return nearestEnemy;
    }

    void Shoot(Transform target)
    {
        Vector2 shootDirection =
            ((Vector2)target.position - (Vector2)transform.position).normalized;

        Vector3 spawnPosition =
            transform.position + (Vector3)(shootDirection * spawnDistance);

        GameObject bullet = Instantiate(
            bulletPrefab,
            spawnPosition,
            Quaternion.identity
        );

        // Define o dano da bala
        Bullet bulletScript = bullet.GetComponent<Bullet>();

        if (bulletScript != null)
        {
            bulletScript.damage = bulletDamage;
        }

        float angle = Mathf.Atan2(
            shootDirection.y,
            shootDirection.x
        ) * Mathf.Rad2Deg;

        bullet.transform.rotation = Quaternion.Euler(0, 0, angle);

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = shootDirection * bulletSpeed;
        }
    }

    public void IncreaseDamage(int amount)
    {
        bulletDamage += amount;

        Debug.Log("Dano atual: " + bulletDamage);
    }
}
