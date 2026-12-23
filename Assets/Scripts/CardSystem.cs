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
    [SerializeField] CardData[] cardPool = new CardData[0];    // усі карти, доступні для вибору в меню

    public Deck PlayerDeck { get; private set; }
    public IReadOnlyList<CardData> CurrentCards { get; private set; }

    /// <summary>Карти, з яких гравець збирає колоду. Якщо пул не заданий, використовується колода за замовчуванням.</summary>
    public IReadOnlyList<CardData> Pool
    {
        get
        {
            if (cardPool != null && cardPool.Length > 0) return cardPool;
            return deckCards;
        }
    }

    void Awake()
    {
        Instance = this;

        List<CardData> cards = chosenDeck != null ? chosenDeck : new List<CardData>(deckCards);
        string message;
        if (!IsValidDeck(cards, out message))
        {
            Debug.LogError("CardSystem: " + message + " Використано колоду за замовчуванням.");
            cards = new List<CardData>(deckCards);
            if (!IsValidDeck(cards, out message))
            {
                Debug.LogError("CardSystem: колода за замовчуванням некоректна. " + message);
                return;
            }
        }
        Build(cards);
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
