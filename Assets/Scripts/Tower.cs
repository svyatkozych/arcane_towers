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
    [SerializeField] float attackRange = 3f;

    public bool IsMainFortress => isMainFortress;
    public override TargetMask Kind => TargetMask.Building;

    public event Action<Damageable> Fired; // для візуальних ефектів пострілу

    float cooldown;
    SpriteRenderer sr;

    void Awake()
    {
        InitHealth(team, maxHp);
        sr = GetComponent<SpriteRenderer>();
        if (GetComponent<HitFlash>() == null) gameObject.AddComponent<HitFlash>();
    }

    void Update()
    {
        cooldown -= Time.deltaTime;
        if (cooldown > 0f) return;

        var target = FindNearest(transform.position, Team, attackRange, TargetMask.Ground | TargetMask.Air);
        if (target == null) return;

        cooldown = attackInterval;
        target.TakeDamage(damage);
        Fired?.Invoke(target);

        // візуальний снаряд з верхівки башти
        Vector3 origin = transform.position + Vector3.up * (sr != null ? sr.bounds.extents.y * 0.55f : 0.5f);
        Color c = team == Team.Player ? new Color(0.6f, 0.85f, 1f) : new Color(1f, 0.55f, 0.35f);
        ProjectileFx.Spawn(origin, target.transform.position, c, 0.2f);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayHit(true);
    }

    // Руйнування: вибух, згасаючий силует і звук.
    protected override void Die()
    {
        float size = isMainFortress ? 2f : 1.4f;
        DeathFx.SpawnGhost(sr, 1.0f, 0.5f);
        SpellFx.Spawn(transform.position, size, new Color(1f, 0.6f, 0.2f, 0.7f), 0.7f);
        SpellFx.Spawn(transform.position + Vector3.up * 0.3f, size * 0.65f, new Color(0.45f, 0.4f, 0.35f, 0.7f), 1.0f);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayTowerDestroyed();

        base.Die();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
