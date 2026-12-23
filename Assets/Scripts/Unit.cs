using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(UnitMovement), typeof(UnitCombat))]
public class Unit : Damageable
{
    public UnitData Data { get; private set; }
    public override TargetMask Kind => Data != null && Data.isFlying ? TargetMask.Air : TargetMask.Ground;

    /// <summary>Дочірній об'єкт зі спрайтом юніта (саме його анімуємо).</summary>
    public SpriteRenderer Visual { get; private set; }
    public bool FacingLeft { get; private set; }

    static Sprite ellipseSprite;

    SpriteRenderer rootSr;
    SpriteRenderer ringSr;

    void Awake() => rootSr = GetComponent<SpriteRenderer>();

    public void SetFacing(bool left)
    {
        FacingLeft = left;
        if (Visual != null) Visual.flipX = left;
    }

    public void Init(UnitData data, Team team, Vector2[] path)
    {
        Data = data;
        InitHealth(team, data.maxHP);
        SetRadius(data.bodyRadius);

        // Спрайт живе на дочірньому об'єкті Visual, щоб його можна було анімувати,
        // не чіпаючи логічну позицію юніта. Спрайт на корені вимикаємо.
        rootSr.enabled = false;
        transform.localScale = Vector3.one;

        var visualGO = new GameObject("Visual");
        visualGO.transform.SetParent(transform, false);
        Visual = visualGO.AddComponent<SpriteRenderer>();
        Visual.sprite = data.sprite;
        if (data.sprite != null)
        {
            float h = data.sprite.bounds.size.y;
            if (h > 0.0001f) visualGO.transform.localScale = Vector3.one * (data.visualHeight / h);
        }

        CreateTeamRing(team, data.visualHeight);

        var bar = GetComponent<HealthBar>();
        if (bar != null) bar.SetYOffset(data.visualHeight * 0.5f + 0.15f);

        GetComponent<UnitMovement>().Init(data.moveSpeed, path);
        GetComponent<UnitCombat>().Init(this);
        gameObject.AddComponent<UnitAnimator>().Init(this);
    }

    // Овал під ногами показує команду: синій — гравець, червоний — ворог.
    void CreateTeamRing(Team team, float height)
    {
        var go = new GameObject("TeamRing");
        go.transform.SetParent(transform, false);

        ringSr = go.AddComponent<SpriteRenderer>();
        ringSr.sprite = GetEllipse();
        ringSr.color = team == Team.Player
            ? new Color(0.25f, 0.6f, 1f, 0.6f)
            : new Color(0.95f, 0.25f, 0.25f, 0.6f);

        float w = Mathf.Max(0.5f, height * 0.7f);
        float h = w * 0.45f;
        go.transform.localScale = new Vector3(w, h, 1f);
        go.transform.localPosition = new Vector3(0f, -height * 0.5f, 0f);
    }

    static Sprite GetEllipse()
    {
        if (ellipseSprite != null) return ellipseSprite;

        const int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f;
                float dy = (y + 0.5f) / size * 2f - 1f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01((1f - d) * 8f); // м'який край
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        ellipseSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return ellipseSprite;
    }

    void LateUpdate()
    {
        if (Visual == null) return;

        // сортуємо по "ногах": хто нижче на екрані, той малюється поверх
        float feetY = transform.position.y - (Data != null ? Data.visualHeight * 0.5f : 0f);
        Visual.sortingOrder = Mathf.RoundToInt(-feetY * 100f);
        if (ringSr != null) ringSr.sortingOrder = Visual.sortingOrder - 1;
    }
}
