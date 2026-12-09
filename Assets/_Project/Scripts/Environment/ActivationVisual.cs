
using UnityEngine;

public class ActivationVisual : MonoBehaviour
{
    [Header("References")]
    public SpriteRenderer spriteRenderer;

    [Header("Settings")]
    public bool startActivated = false;

    [Header("Runtime Status")]
    public bool isActivated;

    private Sprite originalSprite;
    private Sprite grayscaleSprite;

    void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer =
                GetComponentInChildren<SpriteRenderer>();
        }

        if (spriteRenderer == null)
        {
            Debug.LogWarning(
                "Sprite Renderer is missing!"
            );

            return;
        }

        originalSprite = spriteRenderer.sprite;

        grayscaleSprite =
            SpriteColorUtility.CreateGrayscale(
                originalSprite
            );

        SetActivated(startActivated);
    }

    public void SetActivated(bool activated)
    {
        isActivated = activated;

        if (spriteRenderer == null ||
            originalSprite == null)
        {
            return;
        }

        spriteRenderer.color = Color.white;

        if (activated || grayscaleSprite == null)
        {
            spriteRenderer.sprite = originalSprite;
        }
        else
        {
            spriteRenderer.sprite = grayscaleSprite;
        }
    }

    public void Activate()
    {
        SetActivated(true);
    }

    public void Deactivate()
    {
        SetActivated(false);
    }

    void OnDestroy()
    {
        SpriteColorUtility.Release(grayscaleSprite);
    }
}
