using System;
using UnityEngine;

/// <summary>
/// Бойова логіка юніта (розділ 7 завдання):
/// 1) обирає ціль: пріоритет у ворожих військ, потім споруди; ціль перевіряється кожні 0.2 с,
///    тож юніт не "залипає" на башті, коли поруч з'явився ворог;
/// 2) ціль у радіусі атаки -> б'є; 3) інакше йде до неї;
/// 4) цілей немає -> рухається своєю дорогою.
/// </summary>
public class UnitCombat : MonoBehaviour
{
    const float RetargetInterval = 0.2f;
    const float LoseTargetMultiplier = 1.25f; // гістерезис: ціль не втрачається на самій межі радіуса
    const float SwitchMargin = 0.5f;          // нова ціль-юніт має бути ближчою на стільки, щоб змінити поточну

    public event Action<Damageable> Attacked; // сюди підключені анімація, снаряди й звук

    [Header("Налагодження (лише для читання)")]
    [SerializeField] Damageable currentTarget; // кого юніт зараз вважає ціллю

    Unit unit;
    UnitMovement movement;
    Damageable target;
    float cooldown;
    float retargetTimer;

    public void Init(Unit owner)
    {
        unit = owner;
        movement = GetComponent<UnitMovement>();
    }

    void Update()
    {
        if (unit == null || unit.Data == null || !unit.IsAlive) return;
        UnitData data = unit.Data;
        Vector2 pos = transform.position;

        cooldown -= Time.deltaTime;
        retargetTimer -= Time.deltaTime;

        // мертва або надто далека ціль більше не потрібна
        if (target != null && (!target.IsAlive || target.DistanceFrom(pos) > data.detectionRange * LoseTargetMultiplier))
            target = null;

        // регулярно перевіряємо, чи немає кращої цілі, а не чекаємо, поки стара зникне
        if (retargetTimer <= 0f)
        {
            retargetTimer = RetargetInterval;
            target = ChooseTarget(data, target, pos);
        }

        currentTarget = target;

        if (target == null)
        {
            movement.MoveAlongPath();
            return;
        }

        if (target.DistanceFrom(pos) <= data.attackRange)
        {
            movement.FaceTowards(target.transform.position);
            if (cooldown <= 0f)
            {
                cooldown = data.attackInterval;
                target.TakeDamage(data.damage);
                Attacked?.Invoke(target);
            }
        }
        else
        {
            movement.MoveToward(target.transform.position);
        }
    }

    /// <summary>
    /// Правила вибору цілі:
    ///  1. найближчий допустимий ворожий юніт (наземний або літаючий, залежно від маски юніта);
    ///     поточного юніта міняємо на іншого лише якщо новий помітно ближчий;
    ///  2. якщо юнітів поблизу немає, лишаємо поточну ціль-юніта, поки вона в зоні;
    ///  3. інакше ворожа споруда (поточну тримаємо, поки вона в зоні).
    /// Юніти без права атакувати військ (Голем) одразу переходять до споруд.
    /// </summary>
    Damageable ChooseTarget(UnitData data, Damageable current, Vector2 pos)
    {
        float keepRange = data.detectionRange * LoseTargetMultiplier;
        bool currentAlive = current != null && current.IsAlive;
        bool currentIsUnit = currentAlive && current.Kind != TargetMask.Building;

        TargetMask unitMask = data.canTarget & (TargetMask.Ground | TargetMask.Air);
        if (unitMask != TargetMask.None)
        {
            Damageable nearestUnit = Damageable.FindNearest(pos, unit.Team, data.detectionRange, unitMask);
            if (nearestUnit != null)
            {
                if (currentIsUnit && current.DistanceFrom(pos) <= keepRange)
                {
                    float currentDist = current.DistanceFrom(pos);
                    float newDist = nearestUnit.DistanceFrom(pos);
                    if (newDist > currentDist - SwitchMargin) return current;
                }
                return nearestUnit;
            }

            if (currentIsUnit && (data.canTarget & current.Kind) != 0 && current.DistanceFrom(pos) <= keepRange)
                return current;
        }

        if ((data.canTarget & TargetMask.Building) != 0)
        {
            if (currentAlive && current.Kind == TargetMask.Building && current.DistanceFrom(pos) <= keepRange)
                return current;
            return Damageable.FindNearest(pos, unit.Team, data.detectionRange, TargetMask.Building);
        }

        return null;
    }

    // У вікні Scene (Gizmos увімкнені): червоне коло = радіус виявлення, жовте = радіус атаки.
    void OnDrawGizmosSelected()
    {
        if (unit == null || unit.Data == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, unit.Data.detectionRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, unit.Data.attackRange);
    }
}
