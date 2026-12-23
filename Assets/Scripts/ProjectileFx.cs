using UnityEngine;

/// <summary>Візуальний снаряд (стріла, постріл башти). Шкода застосовується миттєво, снаряд лише для вигляду.</summary>
public class ProjectileFx : MonoBehaviour
{
    Vector3 from;
    Vector3 to;
    float duration;
    float t;

    public static void Spawn(Vector3 from, Vector3 to, Color color, float duration)
    {
        var go = new GameObject("Projectile");
        go.transform.position = from;
        go.transform.localScale = Vector3.one * 0.28f;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = FxUtil.GetDot();
        sr.color = color;
        sr.sortingOrder = 4500;

        var fx = go.AddComponent<ProjectileFx>();
        fx.from = from;
        fx.to = to;
        fx.duration = Mathf.Max(0.05f, duration);
    }

    void Update()
    {
        t += Time.deltaTime;
        float k = Mathf.Clamp01(t / duration);

        Vector3 p = Vector3.Lerp(from, to, k);
        p.y += Mathf.Sin(k * Mathf.PI) * 0.25f; // невелика дуга
        p.z = 0f;
        transform.position = p;

        if (k >= 1f) Destroy(gameObject);
    }
}
