using UnityEngine;

/// <summary>
/// Підганяє спрайт під потрібний розмір на арені (у світових одиницях) і задає порядок малювання.
/// Працює і в редакторі, тож результат видно одразу після зміни значень.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteFit : MonoBehaviour
{
    public enum SortMode { Manual, ByBottomY }

    [SerializeField] float targetHeight = 2f;
    [Tooltip("0 = зберегти пропорції картинки")]
    [SerializeField] float targetWidth = 0f;

    [Tooltip("Manual: фіксований Order in Layer. ByBottomY: чим нижче об'єкт на екрані, тим ближче він до глядача.")]
    [SerializeField] SortMode sorting = SortMode.Manual;
    [SerializeField] int manualOrder = 0;

    void OnEnable() => Apply();
    void OnValidate() => Apply();

    public void Apply()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr == null || sr.sprite == null) return;

        Vector2 size = sr.sprite.bounds.size;
        if (size.x < 0.0001f || size.y < 0.0001f) return;

        float sy = targetHeight / size.y;
        float sx = targetWidth > 0f ? targetWidth / size.x : sy;
        transform.localScale = new Vector3(sx, sy, 1f);

        sr.sortingOrder = sorting == SortMode.ByBottomY
            ? Mathf.RoundToInt(-(transform.position.y - targetHeight * 0.5f) * 100f)
            : manualOrder;
    }
}
