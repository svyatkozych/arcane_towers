using System.Collections.Generic;
using UnityEngine;

public enum AIDifficulty { Easy, Normal, Hard }

/// <summary>
/// ШІ противника. Грає за тими самими правилами, що й гравець: та сама енергія, колода з 6 карт, цикл черги.
///
/// Раз на кілька секунд ШІ:
///  1) аналізує обидві дороги (загроза від військ гравця, слабкість його башти, власний натиск);
///  2) складає список можливих ходів (карта + дорога або точка для заклинання);
///  3) оцінює кожен хід числом (score) і вибирає найкращий серед тих, на які вистачає енергії;
///  4) якщо нічого не загрожує і сильніша карта майже доступна, чекає й накопичує енергію.
/// </summary>
public class AIController : MonoBehaviour
{
    // Складність, вибрана на екрані результату; діє з наступного матчу (static переживає перезапуск сцени).
    public static AIDifficulty? Selected;
    public static AIDifficulty Current { get; private set; } = AIDifficulty.Normal;

    [SerializeField] CardData[] deckCards = new CardData[6];
    [SerializeField] Lane leftLane;
    [SerializeField] Lane rightLane;
    [SerializeField] AIDifficulty difficulty = AIDifficulty.Normal;
    [SerializeField] float firstDelay = 4f;

    [Header("Мінімальна вигода від заклинання")]
    [SerializeField] float damageSpellMinValue = 700f;   // сумарна реальна шкода по військах гравця
    [SerializeField] float healSpellMinValue = 250f;     // сумарне відсутнє HP своїх військ

    class LaneInfo
    {
        public Lane lane;
        public bool left;
        public float threat;        // HP військ гравця, що вже на половині ШІ
        public bool airThreat;      // серед них є літаючі
        public float ownPush;       // HP власних військ, що вже просунулися
        public float towerMissing;  // скільки HP бракує вежі гравця в цій дорозі
    }

    struct Option
    {
        public int handIndex;
        public CardData card;
        public Lane lane;
        public Vector2 pos;
        public float score;
    }

    // профіль складності
    float minThink, maxThink, noise, saveMargin, minScoreToAct;

    Deck deck;
    float timer;
    bool lastThreatened;
    bool started;
    LaneInfo leftInfo, rightInfo;

    void Start()
    {
        string message;
        List<CardData> cards = deckCards != null ? new List<CardData>(deckCards) : null;
        if (!CardSystem.IsValidDeck(cards, out message))
        {
            Debug.LogWarning("AIController: " + message + " Збираю колоду ШІ автоматично.");
            var pool = CardSystem.Instance != null ? CardSystem.Instance.Pool : null;
            cards = CardSystem.BuildAutoDeck(pool);
            if (cards == null)
            {
                Debug.LogError("AIController: не вдалося зібрати колоду ШІ.");
                return;
            }
        }
        deck = new Deck(cards);
    }

    void ApplyProfile()
    {
        switch (Current)
        {
            case AIDifficulty.Easy:
                minThink = 2.5f; maxThink = 5f; noise = 3f; saveMargin = 999f; minScoreToAct = -999f;
                break;
            case AIDifficulty.Hard:
                minThink = 0.8f; maxThink = 2.2f; noise = 0.8f; saveMargin = 1.5f; minScoreToAct = 4.5f;
                break;
            default:
                minThink = 1.5f; maxThink = 3.5f; noise = 1.5f; saveMargin = 2.5f; minScoreToAct = 3f;
                break;
        }
    }

    void Update()
    {
        if (deck == null) return;
        var gm = GameManager.Instance;
        if (gm == null || gm.State != MatchState.Playing) return;

        if (!started)
        {
            // складність читаємо в момент початку матчу, бо гравець обирає її в меню
            started = true;
            Current = Selected ?? difficulty;
            ApplyProfile();
            timer = firstDelay;
        }

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        Think();
        timer = Random.Range(minThink, maxThink) * (lastThreatened ? 0.6f : 1f); // під загрозою думає швидше
    }

    // ---------- прийняття рішення ----------

    void Think()
    {
        var energy = EnergySystem.Instance;
        float e = energy.Get(Team.Enemy);

        leftInfo = Analyze(leftLane, true);
        rightInfo = Analyze(rightLane, false);
        lastThreatened = leftInfo.threat > 0f || rightInfo.threat > 0f;

        bool found = false;
        Option best = new Option { score = float.MinValue };
        float bestUnaffordable = float.MinValue;

        for (int i = 0; i < Deck.HandSize; i++)
        {
            CardData card = deck.Hand[i];
            bool affordable = energy.CanAfford(Team.Enemy, card.cost);

            var options = new List<Option>();
            Evaluate(i, card, options);

            foreach (var o in options)
            {
                if (affordable)
                {
                    if (o.score > best.score) { best = o; found = true; }
                }
                else if (o.score > bestUnaffordable)
                {
                    bestUnaffordable = o.score;
                }
            }
        }

        if (!found) return;

        // Нічого не загрожує й енергія не переповнена: можна почекати.
        if (!lastThreatened && e < EnergySystem.Max - 0.5f)
        {
            if (bestUnaffordable > best.score + saveMargin) return; // копимо на сильнішу карту
            if (best.score < minScoreToAct) return;                  // хід надто слабкий
        }

        Execute(best);
    }

    void Execute(Option o)
    {
        if (!EnergySystem.Instance.CanAfford(Team.Enemy, o.card.cost)) return;
        if (!CardSystem.Deploy(o.card, Team.Enemy, o.lane, o.pos)) return;
        EnergySystem.Instance.TrySpend(Team.Enemy, o.card.cost);
        deck.Cycle(o.handIndex);
    }

    void Evaluate(int index, CardData card, List<Option> result)
    {
        var unit = card as UnitData;
        if (unit != null)
        {
            AddUnitOption(index, unit, leftInfo, result);
            AddUnitOption(index, unit, rightInfo, result);
            return;
        }

        var spell = card as SpellData;
        if (spell != null)
        {
            Vector2 pos;
            float score;
            if (ScoreSpell(spell, out pos, out score))
                result.Add(new Option { handIndex = index, card = card, pos = pos, score = score + Noise() });
        }
    }

    void AddUnitOption(int index, UnitData unit, LaneInfo info, List<Option> result)
    {
        result.Add(new Option
        {
            handIndex = index,
            card = unit,
            lane = info.lane,
            score = ScoreUnit(unit, info) + Noise()
        });
    }

    float Noise() => Random.Range(-noise, noise);

    // ---------- оцінка ходів ----------

    float ScoreUnit(UnitData u, LaneInfo info)
    {
        float dps = u.damage / Mathf.Max(0.1f, u.attackInterval);
        float power = Mathf.Sqrt(u.maxHP * dps) * u.spawnCount / 20f;   // загальна сила юніта
        float score = power / Mathf.Sqrt(u.cost);                        // дешеві й сильні карти вигідніші

        bool hitsUnits = (u.canTarget & (TargetMask.Ground | TargetMask.Air)) != 0;
        bool hitsAir = (u.canTarget & TargetMask.Air) != 0;

        if (info.threat > 0f)
        {
            // оборона
            if (!hitsUnits) score -= 6f;                                   // Голем не захищає
            else score += Mathf.Min(info.threat / 250f, 6f);               // чим більша загроза, тим цінніший захист
            if (info.airThreat) score += hitsAir ? 3f : -2f;               // проти літаючих потрібні стрільці
        }
        else
        {
            // атака
            if (!hitsUnits) score += 3f;                                   // чистий прорив по спорудах
            if (u.isFlying) score += 1.5f;
            score += Mathf.Min(info.towerMissing / 400f, 3.5f);            // тиснемо на слабку башту
            score += Mathf.Min(info.ownPush / 600f, 2f);                   // підтримуємо своїх
        }
        return score;
    }

    bool ScoreSpell(SpellData spell, out Vector2 pos, out float score)
    {
        pos = Vector2.zero;
        score = 0f;

        bool damage = spell.effect == SpellEffectType.Damage;
        Team wanted = damage ? Team.Player : Team.Enemy;   // по кому б'ємо / кого лікуємо
        float bestValue = 0f;

        foreach (var centerObj in Damageable.All)
        {
            var center = centerObj as Unit;
            if (center == null || !center.IsAlive || center.Team != wanted) continue;

            Vector2 p = center.transform.position;
            float value = 0f;
            foreach (var d in Damageable.All)
            {
                var u = d as Unit;
                if (u == null || !u.IsAlive || u.Team != wanted) continue;
                if (u.DistanceFrom(p) > spell.radius) continue;
                value += damage ? Mathf.Min(u.CurrentHP, spell.amount) : (u.MaxHP - u.CurrentHP);
            }

            if (value > bestValue)
            {
                bestValue = value;
                pos = p;
            }
        }

        float min = damage ? damageSpellMinValue : healSpellMinValue;
        if (bestValue < min) return false;

        score = bestValue / (damage ? 100f : 40f);
        if (damage && pos.y > 0f) score += 2f;   // б'ємо тих, хто вже біля наших башт
        return true;
    }

    // ---------- аналіз доріг ----------

    LaneInfo Analyze(Lane lane, bool left)
    {
        var info = new LaneInfo { lane = lane, left = left };

        float towerMax = 1500f;
        float towerHp = 0f;

        foreach (var d in Damageable.All)
        {
            if (!d.IsAlive) continue;
            if ((d.transform.position.x < 0f) != left) continue;

            var u = d as Unit;
            if (u != null)
            {
                if (u.Team == Team.Player && u.transform.position.y > 0f)
                {
                    info.threat += u.CurrentHP;
                    if (u.Kind == TargetMask.Air) info.airThreat = true;
                }
                else if (u.Team == Team.Enemy && u.transform.position.y < 1f)
                {
                    info.ownPush += u.CurrentHP;
                }
                continue;
            }

            var t = d as Tower;
            if (t != null && t.Team == Team.Player && !t.IsMainFortress)
            {
                towerMax = t.MaxHP;
                towerHp = t.CurrentHP;
            }
        }

        info.towerMissing = towerMax - towerHp;   // знищена башта = повна відсутність HP
        return info;
    }
}
