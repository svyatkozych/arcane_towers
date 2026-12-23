using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Застосовує заклинання: знаходить цілі в радіусі й завдає шкоди або лікує.</summary>
public class SpellCaster : MonoBehaviour
{
    static SpellCaster instance;

    /// <summary>Якщо компонента немає на сцені, він створюється сам, тому заклинання працюють завжди.</summary>
    public static SpellCaster Instance
    {
        get
        {
            if (instance == null) instance = new GameObject("SpellCaster").AddComponent<SpellCaster>();
            return instance;
        }
    }

    void Awake() => instance = this;

    public void Cast(SpellData spell, Team casterTeam, Vector2 position)
    {
        float fxTime = spell.duration > 0f ? spell.duration : 0.6f;
        SpellFx.Spawn(position, spell.radius, spell.color, fxTime);
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySpell(spell.effect);
        StartCoroutine(Run(spell, casterTeam, position));
    }

    IEnumerator Run(SpellData spell, Team casterTeam, Vector2 position)
    {
        if (spell.duration <= 0f)
        {
            Apply(spell, casterTeam, position, spell.amount);
            yield break;
        }

        float perTick = spell.amount * spell.tickInterval / spell.duration;
        float elapsed = 0f;
        while (elapsed < spell.duration)
        {
            Apply(spell, casterTeam, position, perTick);
            yield return new WaitForSeconds(spell.tickInterval);
            elapsed += spell.tickInterval;
        }
    }

    void Apply(SpellData spell, Team casterTeam, Vector2 position, float amount)
    {
        var targets = new List<Damageable>();
        foreach (var d in Damageable.All)
        {
            if (!d.IsAlive) continue;
            if (d.DistanceFrom(position) > spell.radius) continue;

            bool isEnemy = d.Team != casterTeam;
            if (spell.effect == SpellEffectType.Damage && !isEnemy) continue;
            if (spell.effect == SpellEffectType.Heal && (isEnemy || d.Kind == TargetMask.Building)) continue;
            if (!spell.affectsAir && d.Kind == TargetMask.Air) continue;

            targets.Add(d);
        }

        foreach (var d in targets)
        {
            if (spell.effect == SpellEffectType.Damage)
                d.TakeDamage(d.Kind == TargetMask.Building ? amount * spell.buildingMultiplier : amount);
            else
                d.Heal(amount);
        }
    }
}
