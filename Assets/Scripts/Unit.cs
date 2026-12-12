using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(UnitMovement), typeof(UnitCombat))]
public class Unit : Damageable
{
    public UnitData Data { get; private set; }
    public override TargetMask Kind => Data != null && Data.isFlying ? TargetMask.Air : TargetMask.Ground;

    SpriteRenderer sr;

    void Awake() => sr = GetComponent<SpriteRenderer>();

    public void Init(UnitData data, Team team, Vector2[] path)
    {
        Data = data;
        InitHealth(team, data.maxHP);
        SetRadius(data.bodyRadius);

        sr.sprite = data.sprite;
        // тимчасовий відмінник команд, поки немає арту
        sr.color = team == Team.Player ? new Color(0.7f, 0.85f, 1f) : new Color(1f, 0.7f, 0.7f);

        GetComponent<UnitMovement>().Init(data.moveSpeed, path);
        GetComponent<UnitCombat>().Init(this);
    }

    void LateUpdate()
    {
        // юніти нижче на екрані малюються поверх тих, що вище
        sr.sortingOrder = Mathf.RoundToInt(-transform.position.y * 100f);
    }
}
