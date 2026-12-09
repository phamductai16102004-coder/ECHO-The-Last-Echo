
using UnityEngine;

public class EnemyContactDamage : MonoBehaviour
{
    [Header("Damage Settings")]
    public int contactDamage = 1;
    public float contactCooldown = 1f;

    [Header("References")]
    public EnemyHealth enemyHealth;

    private float nextDamageTime;

    void Awake()
    {
        if (enemyHealth == null)
        {
            enemyHealth =
                GetComponent<EnemyHealth>();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        DamagePlayer(collision.collider);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        DamagePlayer(collision.collider);
    }

    void DamagePlayer(Collider2D other)
    {
        if (enemyHealth != null &&
            enemyHealth.isDead)
            return;

        if (Time.timeScale == 0f)
            return;

        if (Time.time < nextDamageTime)
            return;

        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
            return;

        if (playerHealth.isDead ||
            playerHealth.isInvincible)
            return;

        int previousHealth =
            playerHealth.currentHealth;

        playerHealth.TakeDamage(contactDamage);

        if (playerHealth.currentHealth >= previousHealth)
            return;

        nextDamageTime =
            Time.time + contactCooldown;

        if (playerHealth.isDead)
            return;

        PlayerKnockback knockback =
            playerHealth.GetComponent<PlayerKnockback>();

        if (knockback != null)
        {
            knockback.ApplyKnockback(
                transform.position
            );
        }

        Debug.Log("ENEMY CONTACT DAMAGE!");
    }
}
