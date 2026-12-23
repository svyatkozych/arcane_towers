using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Спільні будівельні блоки інтерфейсу: шрифти, кольори, закруглені панелі (малюються кодом),
/// підписи з обведенням, кнопки та карти. Використовується HUD, меню й екраном результату.
/// </summary>
public static class UiKit
{
    public static Font BodyFont;
    public static Font TitleFont;

    public static readonly Color Gold = new Color(1f, 0.82f, 0.30f);
    public static readonly Color DarkPanel = new Color(0.07f, 0.09f, 0.16f, 0.97f);
    public static readonly Color UnitCard = new Color(0.32f, 0.42f, 0.70f);
    public static readonly Color SpellCard = new Color(0.62f, 0.34f, 0.74f);
    public static readonly Color DisabledCard = new Color(0.24f, 0.25f, 0.30f);
    public static readonly Color Green = new Color(0.25f, 0.68f, 0.38f);
    public static readonly Color Slate = new Color(0.27f, 0.32f, 0.48f);

    static Font fallbackFont;
    static readonly Dictionary<int, Sprite> sprites = new Dictionary<int, Sprite>();

    static Font GetFont(bool title)
    {
        Font f = title ? (TitleFont != null ? TitleFont : BodyFont) : BodyFont;
        if (f != null) return f;
        if (fallbackFont == null) fallbackFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return fallbackFont;
    }

    // ---------- спрайти ----------

    /// <summary>Закруглений прямокутник (9-slice) із м'яким градієнтом і темною обводкою.</summary>
    public static Sprite Rounded(int radius = 24) => GetSprite(Mathf.Clamp(radius, 4, 30), true);

    /// <summary>Круг із такою самою обводкою.</summary>
    public static Sprite Circle() => GetSprite(32, false);

    static Sprite GetSprite(int radius, bool sliced)
    {
        int key = radius * 2 + (sliced ? 1 : 0);
        Sprite cached;
        if (sprites.TryGetValue(key, out cached) && cached != null) return cached;

        const int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        float half = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float px = x + 0.5f - half;
                float py = y + 0.5f - half;
                float qx = Mathf.Abs(px) - (half - radius);
                float qy = Mathf.Abs(py) - (half - radius);
                float outside = new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qy, 0f)).magnitude;
                float inside = Mathf.Min(Mathf.Max(qx, qy), 0f);
                float d = outside + inside - radius;       // < 0 всередині фігури
                float alpha = Mathf.Clamp01(0.5f - d);
                float depth = -d;                           // відстань від краю всередину

                float shade;
                if (depth < 2.5f) shade = 0.32f;                                  // темна обводка
                else if (depth < 4.5f && py > 0f) shade = 1f;                     // світлий блік зверху
                else shade = Mathf.Lerp(0.78f, 0.97f, (py + half) / size);        // вертикальний градієнт

                tex.SetPixel(x, y, new Color(shade, shade, shade, alpha));
            }
        }
        tex.Apply();

        Vector4 border = sliced ? new Vector4(radius, radius, radius, radius) : Vector4.zero;
        Sprite s = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
            SpriteMeshType.FullRect, border);
        sprites[key] = s;
        return s;
    }

    // ---------- елементи ----------

    public static RectTransform Rect(string name, Transform parent, Vector2 aMin, Vector2 aMax)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return rt;
    }

    public static Image Panel(string name, Transform parent, Vector2 aMin, Vector2 aMax, Color color,
        int radius = 24, bool raycast = true)
    {
        var rt = Rect(name, parent, aMin, aMax);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = Rounded(radius);
        img.type = Image.Type.Sliced;
        img.color = color;
        img.raycastTarget = raycast;
        return img;
    }

    public static Image Disc(string name, Transform parent, Vector2 aMin, Vector2 aMax, Color color)
    {
        var rt = Rect(name, parent, aMin, aMax);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = Circle();
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    public static Text Label(string name, Transform parent, Vector2 aMin, Vector2 aMax, string text, int size,
        TextAnchor anchor, Color color, bool title = false, bool outline = true)
    {
        var rt = Rect(name, parent, aMin, aMax);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = GetFont(title);
        t.fontSize = size;
        t.alignment = anchor;
        t.color = color;
        t.text = text;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;

        if (outline)
        {
            var o = rt.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0f, 0f, 0f, 0.65f);
            o.effectDistance = new Vector2(2f, -2f);
        }
        return t;
    }

    public static Image MakeButton(string name, Transform parent, Vector2 aMin, Vector2 aMax, string label,
        int fontSize, Color color, UnityAction onClick)
    {
        var img = Panel(name, parent, aMin, aMax, color, 28);
        var btn = img.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.ColorTint;

        ColorBlock cb = ColorBlock.defaultColorBlock;
        cb.normalColor = Color.white;
        cb.highlightedColor = Color.white;
        cb.selectedColor = Color.white;
        cb.pressedColor = new Color(0.75f, 0.75f, 0.75f, 1f);
        cb.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.75f);
        cb.fadeDuration = 0.05f;
        btn.colors = cb;
        btn.onClick.AddListener(onClick);

        Label("Label", img.transform, Vector2.zero, Vector2.one, label, fontSize, TextAnchor.MiddleCenter, Color.white);
        return img;
    }

    /// <summary>Іконка карти: власна, спрайт юніта або кольорове коло для заклинання.</summary>
    public static Sprite GetIcon(CardData card, out Color tint)
    {
        tint = Color.white;
        if (card.icon != null) return card.icon;

        var unit = card as UnitData;
        if (unit != null) return unit.sprite;

        var spell = card as SpellData;
        if (spell != null)
        {
            tint = new Color(spell.color.r, spell.color.g, spell.color.b, 1f);
            return Circle();
        }
        return null;
    }

    public static CardView MakeCard(string name, Transform parent, Vector2 aMin, Vector2 aMax, UnityAction onClick)
    {
        var v = new CardView();
        v.Bg = Panel(name, parent, aMin, aMax, UnitCard, 24);
        v.Root = (RectTransform)v.Bg.transform;

        var btn = v.Bg.gameObject.AddComponent<Button>();
        btn.targetGraphic = v.Bg;
        btn.transition = Selectable.Transition.None;
        btn.onClick.AddListener(onClick);

        Panel("Frame", v.Root, new Vector2(0.07f, 0.27f), new Vector2(0.93f, 0.95f),
            new Color(0.06f, 0.08f, 0.14f, 0.92f), 18, false);

        var iconRT = Rect("Icon", v.Root, new Vector2(0.10f, 0.28f), new Vector2(0.90f, 0.94f));
        v.Icon = iconRT.gameObject.AddComponent<Image>();
        v.Icon.preserveAspect = true;
        v.Icon.raycastTarget = false;

        Panel("NamePlate", v.Root, new Vector2(0.06f, 0.03f), new Vector2(0.94f, 0.24f),
            new Color(0.05f, 0.06f, 0.10f, 0.92f), 16, false);
        v.Name = Label("Name", v.Root, new Vector2(0.06f, 0.03f), new Vector2(0.94f, 0.24f), "", 32,
            TextAnchor.MiddleCenter, Color.white);

        Disc("CostBadge", v.Root, new Vector2(-0.05f, 0.78f), new Vector2(0.33f, 1.05f), new Color(0.62f, 0.30f, 0.92f));
        v.Cost = Label("Cost", v.Root, new Vector2(-0.05f, 0.78f), new Vector2(0.33f, 1.05f), "", 44,
            TextAnchor.MiddleCenter, Color.white, true);

        return v;
    }
}
