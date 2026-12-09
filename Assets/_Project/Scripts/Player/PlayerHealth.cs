
using UnityEngine;
using System;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Sound Settings")]
    public PlayerSound playerSound;

    [Header("Health Settings")]
    public int maxHealth = 5;
    public float invincibleDuration = 1f;

    [Header("Respawn Settings")]
    public float respawnDelay = 1f;

    [Header("Visual Settings")]
    public SpriteRenderer spriteRenderer;
    public Color damageColor = Color.red;

    [Header("References")]
    public PlayerMovement playerMovement;
    public PlayerAttack playerAttack;
    public PlayerBreath playerBreath;
    public PlayerClap playerClap;
    public PlayerEcho playerEcho;

    [Header("Runtime Status")]
    public int currentHealth;
    public bool isDead;
    public bool isInvincible;
    public Vector3 respawnPosition;

    public event Action<int, int> OnHealthChanged;

    private Rigidbody2D rb;
    private Color originalColor;

    private Coroutine damageCoroutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        currentHealth = maxHealth;
        respawnPosition = transform.position;

        if (spriteRenderer == null)
            spriteRenderer =
                GetComponentInChildren<SpriteRenderer>();

        if (playerMovement == null)
            playerMovement =
                GetComponent<PlayerMovement>();

        if (playerAttack == null)
            playerAttack =
                GetComponent<PlayerAttack>();

        if (playerBreath == null)
            playerBreath =
                GetComponent<PlayerBreath>();

        if (playerClap == null)
            playerClap =
                GetComponent<PlayerClap>();

        if (playerEcho == null)
            playerEcho =
                GetComponent<PlayerEcho>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

        if (playerSound == null)
        {
            playerSound = GetComponent<PlayerSound>();
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || isInvincible ||
            damage <= 0 || Time.timeScale == 0f)
            return;

        currentHealth = Mathf.Max(
            0, currentHealth - damage
        );

        NotifyHealthChanged();

        Debug.Log(
            "PLAYER HP: " +
            currentHealth + "/" + maxHealth
        );

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        playerSound?.PlayHurtSound();
        damageCoroutine =
            StartCoroutine(DamageFeedback());
    }

    IEnumerator DamageFeedback()
    {
        isInvincible = true;

        float timer = 0f;

        while (timer < invincibleDuration)
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.color =
                    Mathf.FloorToInt(timer / 0.1f) % 2 == 0
                    ? damageColor
                    : originalColor;
            }

            timer += Time.deltaTime;

            yield return null;
        }

        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;

        isInvincible = false;
        damageCoroutine = null;
    }

    public void Kill()
    {
        if (isDead)
            return;

        currentHealth = 0;

        NotifyHealthChanged();

        Die();
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;
        playerSound?.PlayDeathSound();
        isInvincible = false;

        if (damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
            damageCoroutine = null;
        }

        SetControls(false);

        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
            spriteRenderer.enabled = false;
        }

        Debug.Log("PLAYER DIED!");

        StartCoroutine(RespawnRoutine());
    }

    IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(respawnDelay);

        transform.position = respawnPosition;

        rb.position = new Vector2(
            respawnPosition.x,
            respawnPosition.y
        );

        rb.simulated = true;
        rb.linearVelocity = Vector2.zero;

        currentHealth = maxHealth;

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
            spriteRenderer.color = originalColor;
        }

        if (playerSound != null)
        {
            playerSound.PlayRespawnSound();
        }

        isDead = false;

        SetControls(true);

        NotifyHealthChanged();

        damageCoroutine =
            StartCoroutine(DamageFeedback());

        Debug.Log("PLAYER RESPAWNED!");
    }

    public void SetCheckpoint(Vector3 position)
    {
        respawnPosition = position;

        Debug.Log(
            "CHECKPOINT SAVED: " + position
        );
    }

    void SetControls(bool value)
    {
        if (playerMovement != null)
            playerMovement.enabled = value;

        if (playerAttack != null)
            playerAttack.enabled = value;

        if (playerBreath != null)
            playerBreath.enabled = value;

        if (playerClap != null)
            playerClap.enabled = value;

        if (playerEcho != null)
            playerEcho.enabled = value;
    }

    void NotifyHealthChanged()
    {
        OnHealthChanged?.Invoke(
            currentHealth,
            maxHealth
        );
    }
}
