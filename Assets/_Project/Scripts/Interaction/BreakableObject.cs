
using UnityEngine;
using System.Collections;

public class BreakableObject : MonoBehaviour, IDamageable
{
    [Header("Health")]
    public int maxHealth = 1;
    public int currentHealth;

    [Header("Visual")]
    public SpriteRenderer spriteRenderer;

    [Header("Break Effect")]
    public Color flashColor = new Color32(217, 164, 65, 255);

    [Min(1)]
    public int flashCount = 3;

    [Min(0.01f)]
    public float flashInterval = 0.06f;

    [Header("Runtime Status")]
    public bool isDestroyed;

    private Sprite originalSprite;
    private Sprite whiteSprite;
    private Color originalColor;

    void Awake()
    {
        currentHealth = maxHealth;
        isDestroyed = false;

        if (spriteRenderer == null)
        {
            Transform visual = transform.Find("Visual");

            if (visual != null)
            {
                spriteRenderer =
                    visual.GetComponent<SpriteRenderer>();
            }
        }

        if (spriteRenderer != null)
        {
            originalSprite = spriteRenderer.sprite;
            originalColor = spriteRenderer.color;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDestroyed || damage <= 0)
            return;

        currentHealth = Mathf.Max(
            0, currentHealth - damage
        );

        Debug.Log(
            gameObject.name +
            " | HP: " + currentHealth
        );

        if (currentHealth <= 0)
        {
            Break();
        }
    }

    private void Break()
    {
        if (isDestroyed)
            return;

        isDestroyed = true;

        // Tat va cham
        Collider2D[] colliders =
            GetComponentsInChildren<Collider2D>();

        foreach (Collider2D col in colliders)
        {
            col.enabled = false;
        }

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.simulated = false;
        }

        StartCoroutine(BreakEffect());
    }

    private IEnumerator BreakEffect()
    {
        if (spriteRenderer != null &&
            originalSprite != null)
        {
            whiteSprite =
                SpriteColorUtility.CreateWhite(
                    originalSprite
                );

            if (whiteSprite != null)
            {
                for (int i = 0; i < flashCount; i++)
                {
                    // Hien thi mau tuy chon
                    spriteRenderer.sprite = whiteSprite;
                    spriteRenderer.color = flashColor;

                    yield return new WaitForSeconds(
                        flashInterval
                    );

                    // Khoi phuc hinh anh ban dau
                    spriteRenderer.sprite = originalSprite;
                    spriteRenderer.color = originalColor;

                    yield return new WaitForSeconds(
                        flashInterval
                    );
                }
            }
        }

        Debug.Log(
            gameObject.name + " DESTROYED!"
        );

        Destroy(gameObject);
    }

    void OnDestroy()
    {
        SpriteColorUtility.Release(whiteSprite);
    }
}
