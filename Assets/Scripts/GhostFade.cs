using UnityEngine;

/// <summary>Копія спрайта, що повільно опускається й зникає (ефект смерті).</summary>
public class GhostFade : MonoBehaviour
{
    SpriteRenderer sr;
    float life;
    float sink;
    float t;
    Vector3 startPos;
    Vector3 startScale;
    Color startColor;

    public void Init(SpriteRenderer renderer, float duration, float sinkDistance)
    {
        sr = renderer;
        life = Mathf.Max(0.1f, duration);
        sink = sinkDistance;
        startPos = transform.position;
        startScale = transform.localScale;
        startColor = renderer.color;
    }

    void Update()
    {
        t += Time.unscaledDeltaTime;
        float k = Mathf.Clamp01(t / life);

        Color c = startColor;
        c.a = startColor.a * (1f - k);
        sr.color = c;
        transform.position = startPos + Vector3.down * (sink * k);
        transform.localScale = startScale * (1f - 0.12f * k);

        if (k >= 1f) Destroy(gameObject);
    }
}
