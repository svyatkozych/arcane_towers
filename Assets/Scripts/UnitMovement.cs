using UnityEngine;

/// <summary>
/// Рух по waypoint-ах і до довільної точки. Рішення про те, куди йти, приймає UnitCombat.
/// Юніти м'яко розштовхують одне одного, щоб не накладатися в одну купу.
/// </summary>
public class UnitMovement : MonoBehaviour
{
    float speed;
    Vector2[] path;
    int index;
    Unit unit;
    int lastMoveFrame = -10;

    /// <summary>true, якщо юніт рухався в цьому або попередньому кадрі (для анімації ходьби).</summary>
    public bool IsMoving => Time.frameCount - lastMoveFrame <= 1;

    void Awake() => unit = GetComponent<Unit>();

    public void Init(float moveSpeed, Vector2[] route)
    {
        speed = moveSpeed;
        path = route;
        index = 0;
    }

    public void MoveAlongPath()
    {
        if (path == null || index >= path.Length) return;
        SkipPassedWaypoints();
        Vector2 point = path[index];
        MoveToward(point);
        if (Vector2.Distance(transform.position, point) < 0.05f) index++;
    }

    // Після бою юніт міг опинитися далі за наступну точку маршруту. Пропускаємо вже пройдені точки,
    // щоб він не повертався назад, а йшов до ворожої башти й фортеці.
    void SkipPassedWaypoints()
    {
        if (path.Length < 2) return;
        float dir = Mathf.Sign(path[path.Length - 1].y - path[0].y);
        float y = transform.position.y;
        while (index < path.Length - 1 && (y - path[index].y) * dir > 0.1f) index++;
    }

    public void MoveToward(Vector2 target)
    {
        Vector2 pos = transform.position;
        Vector2 next = Vector2.MoveTowards(pos, target, speed * Time.deltaTime);
        FaceTowards(target);
        if ((next - pos).sqrMagnitude > 0.000001f) lastMoveFrame = Time.frameCount;
        transform.position = new Vector3(next.x, next.y, transform.position.z);
    }

    public void FaceTowards(Vector2 point)
    {
        float dx = point.x - transform.position.x;
        if (Mathf.Abs(dx) > 0.01f && unit != null) unit.SetFacing(dx < 0f); // арт за замовчуванням дивиться праворуч
    }

    void LateUpdate()
    {
        if (unit == null || !unit.IsAlive || unit.Data == null) return;

        Vector2 push = Separation();
        if (push.sqrMagnitude < 0.000001f) return;

        Vector2 offset = Vector2.ClampMagnitude(push, 0.25f) * (Time.deltaTime * 2f);
        transform.position += new Vector3(offset.x, offset.y, 0f);
    }

    // Відштовхування від сусідніх юнітів того ж шару (наземні від наземних, літаючі від літаючих).
    Vector2 Separation()
    {
        Vector2 push = Vector2.zero;
        Vector2 pos = transform.position;
        bool air = unit.Kind == TargetMask.Air;

        foreach (var d in Damageable.All)
        {
            var other = d as Unit;
            if (other == null || other == unit || !other.IsAlive) continue;
            if ((other.Kind == TargetMask.Air) != air) continue;

            Vector2 diff = pos - (Vector2)other.transform.position;
            float min = (unit.Radius + other.Radius) * 0.9f;
            float dist = diff.magnitude;
            if (dist >= min) continue;

            if (dist < 0.001f)
            {
                diff = Random.insideUnitCircle;
                dist = Mathf.Max(diff.magnitude, 0.001f);
            }
            push += (diff / dist) * (min - dist);
        }
        return push;
    }
}
