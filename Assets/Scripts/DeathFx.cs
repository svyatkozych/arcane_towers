using UnityEngine;

public static class DeathFx
{
    /// <summary>Створює копію спрайта, яка зникає після знищення оригіналу.</summary>
    public static void SpawnGhost(SpriteRenderer source, float duration, float sinkDistance)
    {
        if (source == null || source.sprite == null) return;

        var go = new GameObject("Ghost");
        go.transform.position = source.transform.position;
        go.transform.localScale = source.transform.lossyScale;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = source.sprite;
        sr.flipX = source.flipX;
        sr.color = source.color;
        sr.sortingOrder = source.sortingOrder;

        go.AddComponent<GhostFade>().Init(sr, duration, sinkDistance);
    }
}
