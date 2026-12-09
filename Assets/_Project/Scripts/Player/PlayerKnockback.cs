
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[DefaultExecutionOrder(200)]
public class PlayerKnockback : MonoBehaviour
{
    [Header("Knockback Settings")]
    public float knockbackForceX = 6f;
    public float knockbackForceY = 5f;
    public float knockbackDuration = 0.25f;

    [Header("References")]
    public PlayerHealth playerHealth;

    [Header("Runtime Status")]
    public bool isKnockedBack;

    private Rigidbody2D rb;

    private float knockbackTimer;
    private float knockbackDirection;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (playerHealth == null)
        {
            playerHealth =
                GetComponent<PlayerHealth>();
        }
    }

    public void ApplyKnockback(Vector2 enemyPosition)
    {
        if (playerHealth != null &&
            playerHealth.isDead)
            return;

        float difference =
            transform.position.x - enemyPosition.x;

        if (Mathf.Abs(difference) < 0.05f)
        {
            knockbackDirection =
                Random.value < 0.5f ? -1f : 1f;
        }
        else
        {
            knockbackDirection =
                Mathf.Sign(difference);
        }

        isKnockedBack = true;
        knockbackTimer = knockbackDuration;

        rb.linearVelocity = new Vector2(
            knockbackDirection * knockbackForceX,
            knockbackForceY
        );

        Debug.Log("PLAYER KNOCKBACK!");
    }

    void FixedUpdate()
    {
        if (playerHealth != null &&
            playerHealth.isDead)
        {
            isKnockedBack = false;
            knockbackTimer = 0f;
            return;
        }

        if (!isKnockedBack)
            return;

        rb.linearVelocity = new Vector2(
            knockbackDirection * knockbackForceX,
            rb.linearVelocity.y
        );

        knockbackTimer -= Time.fixedDeltaTime;

        if (knockbackTimer <= 0f)
        {
            isKnockedBack = false;
        }
    }

    void OnDisable()
    {
        isKnockedBack = false;
        knockbackTimer = 0f;
    }
}
