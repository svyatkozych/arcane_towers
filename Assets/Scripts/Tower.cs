using System;
using UnityEngine;

/// <summary>Башта або головна фортеця. Автоматично б'є найближчого ворога (наземного й повітряного).</summary>
public class Tower : Damageable
{
    [SerializeField] Team team;
    [SerializeField] bool isMainFortress;
    [SerializeField] float maxHp = 1500f;     // фортеця: 3000
    [SerializeField] float damage = 60f;
    [SerializeField] float attackInterval = 0.8f;
    [SerializeField] float attackRange = 5f;

    public bool IsMainFortress => isMainFortress;
    public override TargetMask Kind => TargetMask.Building;

    public event Action<Damageable> Fired; // для візуальних ефектів пострілу

    float cooldown;

    void Awake() => InitHealth(team, maxHp);

    void Update()
    {
        cooldown -= Time.deltaTime;
        if (cooldown > 0f) return;

        var target = FindNearest(transform.position, Team, attackRange, TargetMask.Ground | TargetMask.Air);
        if (target == null) return;

        cooldown = attackInterval;
        target.TakeDamage(damage);
        Fired?.Invoke(target);
    }

    // Пізніше тут будуть ефект руйнування та звук.
    protected override void Die() => base.Die();

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
