using UnityEngine;

/// <summary>Характеристики юніта. Нова карта = новий ассет, без змін у коді.</summary>
[CreateAssetMenu(menuName = "Arcane Towers/Unit Data", fileName = "NewUnit")]
public class UnitData : CardData
{
    [Header("Вигляд")]
    public Sprite sprite;            // для поля бою
    public float visualHeight = 1.2f; // висота юніта на арені (світові одиниці)
    public float bodyRadius = 0.4f;

    [Header("Виклик")]
    public int spawnCount = 1;           // для легіонів > 1

    [Header("Бойові характеристики")]
    public float maxHP = 600f;
    public float damage = 80f;
    public float attackInterval = 1f;    // секунд між ударами
    public float moveSpeed = 1.2f;       // одиниць за секунду
    public float attackRange = 0.7f;     // від краю цілі
    public float detectionRange = 3.5f;

    [Header("Цілі")]
    public bool isFlying = false;
    public TargetMask canTarget = TargetMask.Ground | TargetMask.Building;
}
