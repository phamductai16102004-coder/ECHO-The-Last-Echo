
using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [Header("References")]
    public EnemySound enemySound;
    public Animator animator;

    [Header("Health Settings")]
    [Min(1)]
    public int maxHealth = 2;

    [Header("Visual Settings")]
    public SpriteRenderer spriteRenderer;
    public Color damageColor = Color.white;

    [Min(0f)]
    public float flashDuration = 0.15f;

    [Header("Death Settings")]
    [Min(0f)]
    public float deathFlashDuration = 0.15f;

    [Min(0f)]
    public float deathFadeDuration = 0.35f;

    [Header("Runtime Status")]
    public int currentHealth;
    public bool isDead;

    private Color originalColor;
    private Coroutine flashCoroutine;

    private Rigidbody2D rb;
    private EnemyAI enemyAI;

    void Awake()
    {
        currentHealth = maxHealth;
        isDead = false;

        rb = GetComponent<Rigidbody2D>();
        enemyAI = GetComponent<EnemyAI>();

        if (enemySound == null)
        {
            enemySound = GetComponent<EnemySound>();
        }

        Transform visual = transform.Find("Visual");

        if (visual != null)
        {
            if (spriteRenderer == null ||
                spriteRenderer.transform == transform)
            {
                spriteRenderer =
                    visual.GetComponent<SpriteRenderer>();
            }

            if (animator == null)
            {
                animator =
                    visual.GetComponent<Animator>();
            }
        }

        if (spriteRenderer == null)
        {
            spriteRenderer =
                GetComponentInChildren<SpriteRenderer>();
        }

        if (animator == null)
        {
            animator =
                GetComponentInChildren<Animator>();
        }

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );

        Debug.Log(
            gameObject.name +
            " | HP: " + currentHealth +
            "/" + maxHealth
        );

        // Neu het mau thi chuyen sang Death.
        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        // Phat am thanh nhan sat thuong.
        if (enemySound != null)
        {
            enemySound.PlayHurtSound();
        }

        // Dung hieu ung cu neu dang chay.
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }

        flashCoroutine =
            StartCoroutine(DamageFlash());
    }

    IEnumerator DamageFlash()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = damageColor;

            // Nhay an hien ngan de thay ro sat thuong.
            spriteRenderer.enabled = false;

            yield return new WaitForSeconds(
                flashDuration * 0.5f
            );

            spriteRenderer.enabled = true;

            yield return new WaitForSeconds(
                flashDuration * 0.5f
            );

            spriteRenderer.color = originalColor;
        }

        flashCoroutine = null;
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;
        currentHealth = 0;

        Debug.Log(
            gameObject.name + " DEFEATED!"
        );

        // Dung hieu ung nhan sat thuong.
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }

        // Dung AI va huy don tan cong.
        if (enemyAI != null)
        {
            enemyAI.StopEnemy();
            enemyAI.enabled = false;
        }

        // Dung Animation tai frame hien tai.
        if (animator != null)
        {
            animator.enabled = false;
        }

        // Tat tat ca Collider cua Enemy.
        Collider2D[] colliders =
            GetComponentsInChildren<Collider2D>(true);

        foreach (Collider2D col in colliders)
        {
            col.enabled = false;
        }

        // Dung vat ly, tranh Enemy roi xuong dat.
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.simulated = false;
        }

        // Phat am thanh chet.
        if (enemySound != null)
        {
            enemySound.PlayDeathSound();
        }

        // Bat dau hieu ung bien mat.
        StartCoroutine(DeathEffect());
    }

    IEnumerator DeathEffect()
    {
        if (spriteRenderer != null)
        {
            // Dam bao Sprite hien thi.
            spriteRenderer.enabled = true;
            spriteRenderer.color = damageColor;

            // Nhip nhay dau tien khi chet.
            spriteRenderer.enabled = false;

            yield return new WaitForSeconds(
                deathFlashDuration * 0.5f
            );

            spriteRenderer.enabled = true;

            yield return new WaitForSeconds(
                deathFlashDuration * 0.5f
            );

            // Mo dan Sprite.
            float timer = 0f;

            while (timer < deathFadeDuration)
            {
                timer += Time.deltaTime;

                float progress = Mathf.Clamp01(
                    timer / deathFadeDuration
                );

                Color fadeColor = originalColor;

                fadeColor.a = Mathf.Lerp(
                    originalColor.a,
                    0f,
                    progress
                );

                spriteRenderer.color = fadeColor;

                yield return null;
            }

            Color finalColor = originalColor;
            finalColor.a = 0f;

            spriteRenderer.color = finalColor;
        }

        Destroy(gameObject);
    }
}
