using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Головне меню перед матчем: вибір складності ШІ та колоди (6 карт з доступних).
/// Кнопка START перевіряє колоду, передає її в CardSystem і запускає матч.
/// </summary>
public class MenuScreen
{
    const int MaxTiles = 8;

    readonly GameObject panel;
    readonly Image[] difficultyButtons = new Image[3];
    readonly List<CardView> tiles = new List<CardView>();
    readonly List<CardData> pool = new List<CardData>();
    readonly HashSet<int> chosen = new HashSet<int>();
    readonly Text deckLabel;
    readonly Text message;
    readonly Image startImage;
    readonly Button startButton;

    public MenuScreen(Transform root)
    {
        var rt = UiKit.Rect("MenuPanel", root, Vector2.zero, Vector2.one);
        panel = rt.gameObject;
        var bg = panel.AddComponent<Image>();
        bg.color = new Color(0.03f, 0.04f, 0.08f, 0.94f); // затемнює арену й блокує кліки по ній

        UiKit.Label("Title", rt, new Vector2(0f, 0.85f), new Vector2(1f, 0.95f), "ARCANE TOWERS", 100,
            TextAnchor.MiddleCenter, UiKit.Gold, true);
        UiKit.Label("Subtitle", rt, new Vector2(0f, 0.80f), new Vector2(1f, 0.85f), "Tactical real-time card battle",
            36, TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.8f));
        var line = UiKit.Rect("Divider", rt, new Vector2(0.2f, 0.797f), new Vector2(0.8f, 0.8f));
        line.gameObject.AddComponent<Image>().color = new Color(UiKit.Gold.r, UiKit.Gold.g, UiKit.Gold.b, 0.6f);

        // складність ШІ
        UiKit.Label("DiffTitle", rt, new Vector2(0f, 0.74f), new Vector2(1f, 0.78f), "AI DIFFICULTY", 40,
            TextAnchor.MiddleCenter, UiKit.Gold, true);
        string[] names = { "Easy", "Normal", "Hard" };
        for (int i = 0; i < 3; i++)
        {
            int index = i;
            float minX = 0.10f + i * 0.30f;
            difficultyButtons[i] = UiKit.MakeButton("Diff" + names[i], rt,
                new Vector2(minX, 0.665f), new Vector2(minX + 0.26f, 0.73f), names[i], 44, UiKit.Slate,
                () => SelectDifficulty((AIDifficulty)index));
        }

        // колода
        deckLabel = UiKit.Label("DeckTitle", rt, new Vector2(0f, 0.615f), new Vector2(1f, 0.655f), "", 40,
            TextAnchor.MiddleCenter, UiKit.Gold, true);

        var cardSystem = CardSystem.Instance;
        if (cardSystem != null)
        {
            foreach (var c in cardSystem.Pool)
                if (c != null && pool.Count < MaxTiles) pool.Add(c);

            for (int i = 0; i < pool.Count; i++)
            {
                int index = i;
                int col = i % 4;
                int row = i / 4;
                float minX = 0.04f + col * 0.2375f;
                float maxY = row == 0 ? 0.60f : 0.42f;
                tiles.Add(UiKit.MakeCard("Tile" + i, rt, new Vector2(minX, maxY - 0.165f),
                    new Vector2(minX + 0.21f, maxY), () => ToggleCard(index)));
            }

            // початковий вибір = поточна колода
            if (cardSystem.CurrentCards != null)
            {
                foreach (var c in cardSystem.CurrentCards)
                {
                    int idx = pool.IndexOf(c);
                    if (idx >= 0) chosen.Add(idx);
                }
            }
        }

        message = UiKit.Label("Message", rt, new Vector2(0.04f, 0.205f), new Vector2(0.96f, 0.25f), "", 36,
            TextAnchor.MiddleCenter, Color.white);

        startImage = UiKit.MakeButton("StartButton", rt, new Vector2(0.12f, 0.085f), new Vector2(0.88f, 0.18f),
            "START BATTLE", 60, UiKit.Green, OnStart);
        startButton = startImage.GetComponent<Button>();

        panel.SetActive(false);
    }

    public void Show()
    {
        if (AIController.Selected == null) AIController.Selected = AIDifficulty.Normal;
        panel.SetActive(true);
        Refresh();
    }

    public void Hide() => panel.SetActive(false);

    void SelectDifficulty(AIDifficulty d)
    {
        AIController.Selected = d;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
        Refresh();
    }

    void ToggleCard(int index)
    {
        if (chosen.Contains(index))
        {
            chosen.Remove(index);
        }
        else
        {
            if (chosen.Count >= 6)
            {
                SetMessage("The deck is full. Remove a card first.", new Color(1f, 0.6f, 0.4f));
                if (AudioManager.Instance != null) AudioManager.Instance.PlayNoEnergy();
                return;
            }
            chosen.Add(index);
        }
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
        Refresh();
    }

    List<CardData> ChosenCards()
    {
        var list = new List<CardData>();
        for (int i = 0; i < pool.Count; i++)
            if (chosen.Contains(i)) list.Add(pool[i]);
        return list;
    }

    void Refresh()
    {
        AIDifficulty current = AIController.Selected ?? AIDifficulty.Normal;
        for (int i = 0; i < difficultyButtons.Length; i++)
            difficultyButtons[i].color = i == (int)current ? UiKit.Gold : UiKit.Slate;

        for (int i = 0; i < tiles.Count; i++)
            tiles[i].Show(pool[i], chosen.Contains(i), false);

        deckLabel.text = "YOUR DECK   " + chosen.Count + " / 6";

        string error;
        bool valid = CardSystem.IsValidDeck(ChosenCards(), out error);
        startButton.interactable = valid;
        if (valid) SetMessage("Deck is ready. Good luck!", new Color(0.55f, 0.95f, 0.6f));
        else SetMessage(error, new Color(1f, 0.55f, 0.5f));
    }

    void SetMessage(string text, Color color)
    {
        message.text = text;
        message.color = color;
    }

    void OnStart()
    {
        var cards = ChosenCards();
        if (!CardSystem.Instance.SetDeck(cards)) return;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
        GameManager.Instance.StartMatch();
    }
}
