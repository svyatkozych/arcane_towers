using UnityEngine;

/// <summary>Спільні процедурні спрайти для ефектів, ассети не потрібні.</summary>
public static class FxUtil
{
    static Sprite circle;
    static Sprite dot;

    /// <summary>Кільце з напівпрозорою заливкою; діаметр = 1 світова одиниця.</summary>
    public static Sprite GetCircle()
    {
        if (circle != null) return circle;

        const int size = 128;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f;
                float dy = (y + 0.5f) / size * 2f - 1f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float edge = Mathf.Clamp01((1f - d) * 20f);
                float ring = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.78f, 0.95f, d));
                float a = Mathf.Lerp(0.35f, 1f, ring) * edge;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        circle = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return circle;
    }

    /// <summary>М'яка кругла цятка (для снарядів); діаметр = 1 світова одиниця.</summary>
    public static Sprite GetDot()
    {
        if (dot != null) return dot;

        const int size = 32;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f;
                float dy = (y + 0.5f) / size * 2f - 1f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01((1f - d) * 2.5f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        dot = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return dot;
    }
}
