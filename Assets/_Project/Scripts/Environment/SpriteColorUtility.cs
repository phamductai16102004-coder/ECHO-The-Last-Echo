
using UnityEngine;

public static class SpriteColorUtility
{
    public static Sprite CreateGrayscale(Sprite source)
    {
        return CreateModifiedSprite(source, false);
    }

    public static Sprite CreateWhite(Sprite source)
    {
        return CreateModifiedSprite(source, true);
    }

    private static Sprite CreateModifiedSprite(
        Sprite source, bool white)
    {
        if (source == null)
            return null;

        if (!source.texture.isReadable)
        {
            Debug.LogError(
                "Hay bat Read/Write cho Sprite: "
                + source.name
            );

            return null;
        }

        Rect rect = source.rect;

        int width = (int)rect.width;
        int height = (int)rect.height;

        Color[] pixels = source.texture.GetPixels(
            (int)rect.x,
            (int)rect.y,
            width,
            height
        );

        for (int i = 0; i < pixels.Length; i++)
        {
            Color pixel = pixels[i];

            if (white)
            {
                pixels[i] = new Color(
                    1f, 1f, 1f, pixel.a
                );
            }
            else
            {
                float gray = pixel.grayscale;

                pixels[i] = new Color(
                    gray, gray, gray, pixel.a
                );
            }
        }

        Texture2D texture = new Texture2D(
            width,
            height,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;

        texture.SetPixels(pixels);
        texture.Apply();

        Vector2 pivot = new Vector2(
            source.pivot.x / width,
            source.pivot.y / height
        );

        return Sprite.Create(
            texture,
            new Rect(0, 0, width, height),
            pivot,
            source.pixelsPerUnit,
            0,
            SpriteMeshType.FullRect
        );
    }

    public static void Release(Sprite generatedSprite)
    {
        if (generatedSprite == null)
            return;

        Texture2D texture = generatedSprite.texture;

        Object.Destroy(generatedSprite);
        Object.Destroy(texture);
    }
}
