using UnityEngine;

/// <summary>
/// Анімація юніта кодом: підскок при ході, випад при ударі, червоне миготіння при влучанні,
/// згасання при смерті. Рухає лише дочірній об'єкт Visual, а логічна позиція юніта не змінюється.
/// </summary>
public class UnitAnimator : MonoBehaviour
{
    const float AttackDuration = 0.22f;
    const float FlashDuration = 0.14f;

    Unit unit;
    UnitMovement movement;
    UnitCombat combat;
    SpriteRenderer sr;
    Transform visual;
    Vector3 baseScale;

    float walkPhase;
    float attackTimer;
    float flashTimer;
    float lastHp;
    Vector2 attackDir = Vector2.right;

    public void Init(Unit owner)
    {
        unit = owner;
        movement = GetComponent<UnitMovement>();
        combat = GetComponent<UnitCombat>();
        sr = owner.Visual;
        visual = sr.transform;
        baseScale = visual.localScale;
        lastHp = owner.CurrentHP;

        combat.Attacked += OnAttacked;
        owner.HealthChanged += OnHealthChanged;
        owner.Died += OnDied;
    }

    void LateUpdate()
    {
        if (visual == null || unit == null || unit.Data == null) return;
        float dt = Time.deltaTime;

        Vector3 pos = Vector3.zero;
        Vector3 scale = baseScale;

        // ходьба: підскок і легке стискання
        if (movement != null && movement.IsMoving)
        {
            walkPhase += dt * (7f + unit.Data.moveSpeed * 4f);
            float s = Mathf.Abs(Mathf.Sin(walkPhase));
            pos.y += s * 0.07f;
            float squash = 0.03f * (1f - s);
            scale = new Vector3(baseScale.x * (1f + squash), baseScale.y * (1f - squash), 1f);
        }
        else
        {
            walkPhase = 0f;
        }

        // удар: випад у бік цілі
        if (attackTimer > 0f)
        {
            attackTimer -= dt;
            float k = 1f - Mathf.Clamp01(attackTimer / AttackDuration);
            float push = Mathf.Sin(k * Mathf.PI);
            pos += (Vector3)(attackDir * (0.28f * push));
            scale *= 1f + 0.12f * push;
        }

        // влучання: червоний відблиск
        if (flashTimer > 0f)
        {
            flashTimer -= dt;
            sr.color = Color.Lerp(Color.white, new Color(1f, 0.3f, 0.3f), Mathf.Clamp01(flashTimer / FlashDuration));
        }
        else if (sr.color != Color.white)
        {
            sr.color = Color.white;
        }

        visual.localPosition = pos;
        visual.localScale = scale;
    }

    void OnAttacked(Damageable target)
    {
        if (target == null) return;

        Vector2 dir = (Vector2)target.transform.position - (Vector2)transform.position;
        attackDir = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.right;
        attackTimer = AttackDuration;

        bool ranged = unit.Data.attackRange > 1.5f;
        if (ranged)
        {
            Color c = unit.Team == Team.Player ? new Color(0.7f, 0.9f, 1f) : new Color(1f, 0.6f, 0.4f);
            ProjectileFx.Spawn(transform.position + Vector3.up * 0.1f, target.transform.position, c, 0.18f);
        }

        if (AudioManager.Instance != null) AudioManager.Instance.PlayHit(ranged);
    }

    void OnHealthChanged(Damageable d)
    {
        if (d.CurrentHP < lastHp - 0.01f) flashTimer = FlashDuration;
        lastHp = d.CurrentHP;
    }

    void OnDied(Damageable d)
    {
        DeathFx.SpawnGhost(sr, 0.5f, 0.15f);
        SpellFx.Spawn(transform.position, 0.45f, new Color(0.95f, 0.95f, 0.95f, 0.45f), 0.35f);
    }
}
