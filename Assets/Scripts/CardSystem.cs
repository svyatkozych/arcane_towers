using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Колода гравця та розіграш карт. Розіграш = перевірка енергії -> виклик -> зміна карт.
/// Колоду можна обрати в меню з набору cardPool; вибір зберігається між матчами.
/// </summary>
public class CardSystem : MonoBehaviour
{
    public static CardSystem Instance { get; private set; }

    // колода, обрана в меню; static, щоб пережити перезавантаження сцени
    static List<CardData> chosenDeck;

    [SerializeField] CardData[] deckCards = new CardData[6];   // колода за замовчуванням
    [SerializeField] CardData[] cardPool = new CardData[0];    // необов'язково: додаткові карти для вибору в меню

    readonly List<CardData> pool = new List<CardData>();

    public Deck PlayerDeck { get; private set; }
    public IReadOnlyList<CardData> CurrentCards { get; private set; }

    /// <summary>
    /// Усі карти, з яких гравець збирає колоду. Збирається автоматично: ассети з папки Resources/Cards,
    /// карти зі списку cardPool і колода за замовчуванням (без дублікатів). Спершу війська, потім заклинання.
    /// </summary>
    public IReadOnlyList<CardData> Pool => pool;

    void Awake()
    {
        Instance = this;
        BuildPool();

        List<CardData> cards = chosenDeck != null
            ? chosenDeck
            : (deckCards != null ? new List<CardData>(deckCards) : new List<CardData>());

        string message;
        if (!IsValidDeck(cards, out message))
        {
            Debug.LogWarning("CardSystem: " + message + " Збираю колоду автоматично з доступних карт.");
            cards = BuildAutoDeck(pool);
            if (cards == null || !IsValidDeck(cards, out message))
            {
                Debug.LogError("CardSystem: не вдалося зібрати колоду. Додай карти в Assets/Resources/Cards (мінімум 4 війська й 1 заклинання).");
                return;
            }
        }
        Build(cards);
    }

    void BuildPool()
    {
        pool.Clear();
        var seen = new HashSet<CardData>();

        if (cardPool != null)
            foreach (var c in cardPool)
                if (c != null && seen.Add(c)) pool.Add(c);

        foreach (var c in Resources.LoadAll<CardData>("Cards"))
            if (c != null && seen.Add(c)) pool.Add(c);

        if (deckCards != null)
            foreach (var c in deckCards)
                if (c != null && seen.Add(c)) pool.Add(c);

        pool.Sort(CompareCards);
    }

    static int CompareCards(CardData a, CardData b)
    {
        int typeA = a is SpellData ? 1 : 0;
        int typeB = b is SpellData ? 1 : 0;
        if (typeA != typeB) return typeA.CompareTo(typeB);
        int byCost = a.cost.CompareTo(b.cost);
        return byCost != 0 ? byCost : string.CompareOrdinal(a.displayName, b.displayName);
    }

    /// <summary>
    /// Збирає збалансовану колоду з доступних карт: до 2 заклинань і 4-5 військ різних ролей
    /// (дальнобійне, літаюче, руйнівник споруд, решта за порядком). Повертає null, якщо карт не вистачає.
    /// </summary>
    public static List<CardData> BuildAutoDeck(IEnumerable<CardData> source)
    {
        if (source == null) return null;

        var units = new List<UnitData>();
        var spells = new List<SpellData>();
        foreach (var c in source)
        {
            var u = c as UnitData;
            if (u != null) { units.Add(u); continue; }
            var sp = c as SpellData;
            if (sp != null) spells.Add(sp);
        }
        if (spells.Count < 1 || units.Count < 4) return null;

        int spellCount = Mathf.Min(2, spells.Count);
        int unitCount = 6 - spellCount;
        if (units.Count < unitCount)
        {
            unitCount = units.Count;
            spellCount = 6 - unitCount;
            if (spellCount > spells.Count) return null;
        }

        var chosenUnits = new List<UnitData>();
        System.Action<UnitData> take = u =>
        {
            if (u != null && chosenUnits.Count < unitCount && !chosenUnits.Contains(u)) chosenUnits.Add(u);
        };
        take(units.Find(u => u.attackRange > 1.5f));                                         // дальнобійний
        take(units.Find(u => u.isFlying));                                                   // літаючий
        take(units.Find(u => (u.canTarget & (TargetMask.Ground | TargetMask.Air)) == 0));    // руйнівник споруд
        foreach (var u in units) take(u);

        var deck = new List<CardData>();
        foreach (var u in chosenUnits) deck.Add(u);
        for (int i = 0; i < spellCount; i++) deck.Add(spells[i]);
        return deck;
    }

    /// <summary>Правила колоди: 6 карт, щонайменше 4 різні війська й 1 заклинання.</summary>
    public static bool IsValidDeck(IList<CardData> cards, out string message)
    {
        message = "";
        if (cards == null || cards.Count != 6)
        {
            message = "Pick exactly 6 cards.";
            return false;
        }

        int spells = 0;
        var unitTypes = new HashSet<CardData>();
        foreach (var c in cards)
        {
            if (c == null)
            {
                message = "The deck has an empty slot.";
                return false;
            }
            if (c is SpellData) spells++;
            else if (c is UnitData) unitTypes.Add(c);
        }

        if (spells < 1)
        {
            message = "Add at least 1 spell.";
            return false;
        }
        if (unitTypes.Count < 4)
        {
            message = "Add at least 4 different units.";
            return false;
        }
        return true;
    }

    /// <summary>Встановлює колоду, обрану в меню.</summary>
    public bool SetDeck(IList<CardData> cards)
    {
        string message;
        if (!IsValidDeck(cards, out message)) return false;
        chosenDeck = new List<CardData>(cards);
        Build(chosenDeck);
        return true;
    }

    void Build(IList<CardData> cards)
    {
        CurrentCards = new List<CardData>(cards);
        PlayerDeck = new Deck(cards);
    }

    /// <summary>Текст останньої помилки розіграшу (показується гравцю підказкою).</summary>
    public static string LastError;

    /// <summary>Юніт потребує дороги (lane), заклинання потребує точки на арені (targetPos).</summary>
    public bool TryPlay(int handIndex, Lane lane, Vector2 targetPos)
    {
        if (PlayerDeck == null) return false;
        if (GameManager.Instance != null && GameManager.Instance.State != MatchState.Playing) return false;

        CardData card = PlayerDeck.Hand[handIndex];
        if (card is UnitData && lane == null) return false;
        if (!EnergySystem.Instance.CanAfford(Team.Player, card.cost)) return false;

        // Спочатку виклик, і лише при успіху списуємо енергію та міняємо карту.
        if (!Deploy(card, Team.Player, lane, targetPos)) return false;

        EnergySystem.Instance.TrySpend(Team.Player, card.cost);
        PlayerDeck.Cycle(handIndex);
        return true;
    }

    /// <summary>
    /// Спільна точка виклику карти (гравець і ШІ). Повертає true, якщо карту застосовано.
    /// Помилка не пропускається далі: вона логується, а енергія не списується.
    /// </summary>
    public static bool Deploy(CardData card, Team team, Lane lane, Vector2 targetPos)
    {
        try
        {
            var unit = card as UnitData;
            if (unit != null)
            {
                if (lane == null || UnitSpawner.Instance == null)
                {
                    LastError = "no lane or spawner";
                    return false;
                }
                UnitSpawner.Instance.Spawn(unit, team, lane);
            }
            else
            {
                var spell = card as SpellData;
                if (spell == null)
                {
                    LastError = "unknown card type";
                    return false;
                }
                SpellCaster.Instance.Cast(spell, team, targetPos);
            }

            if (GameManager.Instance != null) GameManager.Instance.CardsPlayed[(int)team]++;
            return true;
        }
        catch (System.Exception ex)
        {
            LastError = ex.GetType().Name + ": " + ex.Message;
            Debug.LogException(ex);
            return false;
        }
    }
}
