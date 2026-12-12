using UnityEngine;

/// <summary>Рух по waypoint-ах і до довільної точки. Рішення про те, куди йти, приймає UnitCombat.</summary>
public class UnitMovement : MonoBehaviour
{
    float speed;
    Vector2[] path;
    int index;
    SpriteRenderer sr;

    void Awake() => sr = GetComponent<SpriteRenderer>();

    public void Init(float moveSpeed, Vector2[] route)
    {
        speed = moveSpeed;
        path = route;
        index = 0;
    }

    public void MoveAlongPath()
    {
        if (path == null || index >= path.Length) return;
        Vector2 point = path[index];
        MoveToward(point);
        if (Vector2.Distance(transform.position, point) < 0.05f) index++;
    }

    public void MoveToward(Vector2 target)
    {
        Vector2 pos = transform.position;
        Vector2 next = Vector2.MoveTowards(pos, target, speed * Time.deltaTime);
        FaceTowards(target);
        transform.position = new Vector3(next.x, next.y, transform.position.z);
    }

    public void FaceTowards(Vector2 point)
    {
        float dx = point.x - transform.position.x;
        if (Mathf.Abs(dx) > 0.01f) sr.flipX = dx < 0f; // арт за замовчуванням дивиться праворуч
    }
}
