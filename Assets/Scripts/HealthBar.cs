using UnityEngine;

/// <summary>Смужка HP над юнітом чи спорудою. Сама створює спрайти, ассети не потрібні.</summary>
public class HealthBar : MonoBehaviour
{
    static Sprite whiteSprite;

    [SerializeField] Vector2 size = new Vector2(0.9f, 0.12f);
    [SerializeField] float yOffset = 0.7f; // у світових одиницях

    Damageable target;
    Transform fill;

    public void SetYOffset(float value) => yOffset = value; // викликається до Start()

    static Sprite White()
    {
        if (whiteSprite == null)
        {
            var tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            whiteSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }
        return whiteSprite;
    }

    static Transform CreateQuad(string name, Transform parent, Color color, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = White();
        sr.color = color;
        sr.sortingOrder = order;
        return go.transform;
    }

    void Start()
    {
        target = GetComponent<Damageable>();
        if (target == null) { enabled = false; return; }

        // компенсуємо масштаб батька, щоб смужка мала однаковий розмір
        Vector3 lossy = transform.lossyScale;
        var root = new GameObject("HealthBar").transform;
        root.SetParent(transform, false);
        root.localPosition = new Vector3(0f, yOffset / lossy.y, 0f);
        root.localScale = new Vector3(1f / lossy.x, 1f / lossy.y, 1f);

        CreateQuad("BG", root, new Color(0f, 0f, 0f, 0.65f), 5000).localScale =
            new Vector3(size.x + 0.04f, size.y + 0.04f, 1f);

        Color c = target.Team == Team.Player ? new Color(0.25f, 0.6f, 1f) : new Color(0.9f, 0.25f, 0.25f);
        fill = CreateQuad("Fill", root, c, 5001);

        target.HealthChanged += Refresh;
        Refresh(target);
    }

    void OnDestroy()
    {
        if (target != null) target.HealthChanged -= Refresh;
    }

    void Refresh(Damageable d)
    {
        float pct = d.MaxHP > 0f ? Mathf.Clamp01(d.CurrentHP / d.MaxHP) : 0f;
        fill.localScale = new Vector3(size.x * pct, size.y, 1f);
        fill.localPosition = new Vector3(-size.x * (1f - pct) / 2f, 0f, 0f);
    }
}
