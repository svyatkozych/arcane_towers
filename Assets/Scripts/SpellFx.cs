using UnityEngine;

/// <summary>Простий візуальний ефект: кільце, що розширюється й згасає. Працює навіть на паузі (кінець матчу).</summary>
public class SpellFx : MonoBehaviour
{
    SpriteRenderer sr;
    float life;
    float radius;
    float t;
    Color baseColor;

    public static void Spawn(Vector2 position, float radius, Color color, float lifetime)
    {
        var go = new GameObject("SpellFx");
        go.transform.position = position;

        var fx = go.AddComponent<SpellFx>();
        fx.sr = go.AddComponent<SpriteRenderer>();
        fx.sr.sprite = FxUtil.GetCircle();
        fx.sr.sortingOrder = 4000; // над юнітами, під смужками HP
        fx.radius = radius;
        fx.life = Mathf.Max(0.2f, lifetime);
        fx.baseColor = color;
        fx.Apply(0f);
    }

    void Update()
    {
        t += Time.unscaledDeltaTime;
        if (t >= life) { Destroy(gameObject); return; }
        Apply(t);
    }

    void Apply(float time)
    {
        float grow = Mathf.Clamp01(time / 0.25f);
        float eased = 1f - (1f - grow) * (1f - grow);
        float scale = radius * 2f * Mathf.Lerp(0.3f, 1f, eased);
        transform.localScale = new Vector3(scale, scale, 1f);

        Color c = baseColor;
        c.a = baseColor.a * (1f - time / life);
        sr.color = c;
    }
}
