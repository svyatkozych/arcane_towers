using System;
using UnityEngine;

/// <summary>
/// Логіка з розділу 7 завдання:
/// 1) шукає найближчу допустиму ціль у радіусі виявлення;
/// 2) ціль у радіусі атаки -> б'є; 3) інакше йде до неї;
/// 4) цілей немає -> рухається своєю дорогою.
/// </summary>
public class UnitCombat : MonoBehaviour
{
    const float RetargetInterval = 0.2f;
    const float LoseTargetMultiplier = 1.25f; // щоб юніт не смикався на межі радіуса

    public event Action<Damageable> Attacked; // сюди пізніше підключимо анімацію та звук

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

        cooldown -= Time.deltaTime;
        retargetTimer -= Time.deltaTime;

        if (target != null && (!target.IsAlive ||
            target.DistanceFrom(transform.position) > data.detectionRange * LoseTargetMultiplier))
            target = null;

        if (target == null && retargetTimer <= 0f)
        {
            retargetTimer = RetargetInterval;
            target = Damageable.FindNearest(transform.position, unit.Team, data.detectionRange, data.canTarget);
        }

        if (target == null)
        {
            movement.MoveAlongPath();
            return;
        }

        if (target.DistanceFrom(transform.position) <= data.attackRange)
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
}
