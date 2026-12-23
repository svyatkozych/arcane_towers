using UnityEngine;

/// <summary>Базовий клас карти. Від нього успадковуються UnitData та (на Етапі 3) SpellData.</summary>
public abstract class CardData : ScriptableObject
{
    [Header("Карта")]
    public string displayName = "Card";
    public Sprite icon;
    public int cost = 3;
}
