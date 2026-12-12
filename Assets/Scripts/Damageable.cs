using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Базовий клас усього, що має HP і може бути ціллю: юніти та споруди.
/// Тримає статичний список усіх живих об'єктів, щоб пошук цілей не потребував фізики.
/// </summary>
public abstract class Damageable : MonoBehaviour
{
    public static readonly List<Damageable> All = new List<Damageable>();

    [SerializeField] protected float radius = 0.4f; // "розмір тіла": відстань рахується до краю, а не до центру

    public Team Team { get; private set; }
    public float MaxHP { get; private set; }
    public float CurrentHP { get; private set; }
    public float Radius => radius;
    public bool IsAlive => CurrentHP > 0f;
    public abstract TargetMask Kind { get; }   // Ground / Air / Building

    public event Action<Damageable> HealthChanged;
    public event Action<Damageable> Died;

    protected virtual void OnEnable() => All.Add(this);
    protected virtual void OnDisable() => All.Remove(this);

    protected void InitHealth(Team team, float maxHp)
    {
        Team = team;
        MaxHP = maxHp;
        CurrentHP = maxHp;
        HealthChanged?.Invoke(this);
    }

    public void SetRadius(float r) => radius = r;

    public void TakeDamage(float amount)
    {
        if (!IsAlive) return;
        CurrentHP = Mathf.Max(0f, CurrentHP - amount);
        HealthChanged?.Invoke(this);
        if (CurrentHP <= 0f) Die();
    }

    public void Heal(float amount)
    {
        if (!IsAlive) return;
        CurrentHP = Mathf.Min(MaxHP, CurrentHP + amount);
        HealthChanged?.Invoke(this);
    }

    protected virtual void Die()
    {
        Died?.Invoke(this);
        Destroy(gameObject);
    }

    public float DistanceFrom(Vector2 point)
        => Mathf.Max(0f, Vector2.Distance(point, transform.position) - radius);

    /// <summary>Найближча жива ворожа ціль потрібного типу в радіусі range.</summary>
    public static Damageable FindNearest(Vector2 from, Team attackerTeam, float range, TargetMask mask)
    {
        Damageable best = null;
        float bestDist = range;
        for (int i = 0; i < All.Count; i++)
        {
            var d = All[i];
            if (!d.IsAlive || d.Team == attackerTeam || (d.Kind & mask) == 0) continue;
            float dist = d.DistanceFrom(from);
            if (dist <= bestDist)
            {
                best = d;
                bestDist = dist;
            }
        }
        return best;
    }
}
