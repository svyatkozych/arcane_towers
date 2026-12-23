using UnityEngine;

public enum SpellEffectType { Damage, Heal }

/// <summary>Характеристики заклинання. Нове заклинання = новий ассет.</summary>
[CreateAssetMenu(menuName = "Arcane Towers/Spell Data", fileName = "NewSpell")]
public class SpellData : CardData
{
    [Header("Заклинання")]
    public SpellEffectType effect = SpellEffectType.Damage;
    public float radius = 2f;
    public float amount = 400f;              // шкода або лікування (загалом)
    public float buildingMultiplier = 0.4f;  // множник шкоди по спорудах
    public bool affectsAir = true;

    [Header("Дія в часі")]
    public float duration = 0f;              // 0 = миттєво; >0 = розтягується на цей час
    public float tickInterval = 0.5f;

    [Header("Вигляд")]
    public Color color = new Color(1f, 0.5f, 0.1f, 0.6f);
}
