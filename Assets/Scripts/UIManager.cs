using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Керує інтерфейсом: будує Canvas, ігровий HUD (таймер, енергія, 4 карти, вибір цілі) і перемикає екрани
/// Menu / Playing / Ended. Меню та екран результату винесені в MenuScreen і ResultScreen.
/// Юніт: торкнись карти, потім лівої чи правої зони. Заклинання: торкнись карти, потім точки на арені.
/// </summary>
public class UIManager : MonoBehaviour
{
    [SerializeField] Lane leftLane;
    [SerializeField] Lane rightLane;

    [Header("Шрифти (необов'язково, інакше стандартний)")]
    [SerializeField] Font bodyFont;
    [SerializeField] Font titleFont;

    Camera cam;
    GameObject hudRoot;
    GameObject laneZones;
    GameObject spellZone;
    Text timerText, energyText, nextText, difficultyText, toastText;
    GameObject toastBg;
    RectTransform energyFill;
    Image energyFillImage;

    readonly CardView[] cards = new CardView[Deck.HandSize];
    MenuScreen menu;
    ResultScreen result;

    int selected = -1;
    float toastTimer;
    MatchState shownState = (MatchState)(-1);

    void Start()
    {
        UiKit.BodyFont = bodyFont;
        UiKit.TitleFont = titleFont;
        cam = Camera.main;

        var canvasGO = new GameObject("GameCanvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGO.AddComponent<GraphicRaycaster>();

        Transform root = canvasGO.transform;
        BuildHud(root);
        menu = new MenuScreen(root);
        result = new ResultScreen(root);
    }

    // ---------- побудова HUD ----------

    void BuildHud(Transform root)
    {
        var hud = UiKit.Rect("Hud", root, Vector2.zero, Vector2.one);
        hudRoot = hud.gameObject;

        // зони вибору дороги для юнітів
        var zones = UiKit.Rect("LaneZones", hud, Vector2.zero, Vector2.one);
        laneZones = zones.gameObject;
        MakeLaneZone(zones, "Zone_Left", new Vector2(0.02f, 0.26f), new Vector2(0.49f, 0.56f), "LEFT", leftLane);
        MakeLaneZone(zones, "Zone_Right", new Vector2(0.51f, 0.26f), new Vector2(0.98f, 0.56f), "RIGHT", rightLane);

        // зона вибору цілі для заклинань (вся арена)
        var sz = UiKit.Panel("SpellZone", hud, new Vector2(0.02f, 0.25f), new Vector2(0.98f, 0.95f),
            new Color(1f, 0.6f, 0.2f, 0.10f), 30);
        sz.gameObject.AddComponent<ClickCatcher>().Clicked = OnSpellZoneClicked;
        UiKit.Label("Label", sz.transform, new Vector2(0f, 0.9f), new Vector2(1f, 1f), "TAP A TARGET", 52,
            TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.8f), true);
        spellZone = sz.gameObject;

        // верхня панель: складність і таймер
        var diffBg = UiKit.Panel("DifficultyBg", hud, new Vector2(0.03f, 0.952f), new Vector2(0.36f, 0.996f),
            new Color(0.05f, 0.07f, 0.12f, 0.80f), 22, false);
        difficultyText = UiKit.Label("Difficulty", diffBg.transform, Vector2.zero, Vector2.one, "AI: Normal", 34,
            TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.9f));

        var timerBg = UiKit.Panel("TimerBg", hud, new Vector2(0.68f, 0.952f), new Vector2(0.97f, 0.996f),
            new Color(0.05f, 0.07f, 0.12f, 0.80f), 22, false);
        timerText = UiKit.Label("Timer", timerBg.transform, Vector2.zero, Vector2.one, "4:00", 54,
            TextAnchor.MiddleCenter, Color.white, true);

        // нижня панель
        UiKit.Panel("BottomPanel", hud, new Vector2(-0.02f, -0.06f), new Vector2(1.02f, 0.21f),
            new Color(0.05f, 0.07f, 0.13f, 0.97f), 30, false);

        // шкала енергії
        var barBg = UiKit.Panel("EnergyBar", hud, new Vector2(0.03f, 0.214f), new Vector2(0.97f, 0.248f),
            new Color(0.07f, 0.08f, 0.14f, 0.97f), 18, false);
        energyFillImage = UiKit.Panel("Fill", barBg.transform, Vector2.zero, Vector2.one,
            new Color(0.78f, 0.36f, 1f), 16, false);
        energyFill = energyFillImage.rectTransform;
        energyFill.offsetMin = new Vector2(4f, 4f);
        energyFill.offsetMax = new Vector2(-4f, -4f);

        for (int i = 1; i < 10; i++)
        {
            float x = i / 10f;
            var tick = UiKit.Rect("Tick" + i, barBg.transform, new Vector2(x - 0.0015f, 0.12f), new Vector2(x + 0.0015f, 0.88f));
            var tickImg = tick.gameObject.AddComponent<Image>();
            tickImg.color = new Color(0f, 0f, 0f, 0.45f);
            tickImg.raycastTarget = false;
        }
        energyText = UiKit.Label("EnergyText", barBg.transform, Vector2.zero, Vector2.one, "5 / 10", 34,
            TextAnchor.MiddleCenter, Color.white, true);

        // наступна карта
        nextText = UiKit.Label("Next", hud, new Vector2(0.04f, 0.252f), new Vector2(0.6f, 0.28f), "", 30,
            TextAnchor.MiddleLeft, new Color(1f, 1f, 1f, 0.9f));

        // 4 карти
        for (int i = 0; i < Deck.HandSize; i++)
        {
            int index = i;
            float minX = 0.025f + i * 0.2375f;
            cards[i] = UiKit.MakeCard("Card" + i, hud, new Vector2(minX, 0.015f), new Vector2(minX + 0.22f, 0.20f),
                () => OnCardClicked(index));
        }

        // підказки
        var toast = UiKit.Panel("ToastBg", hud, new Vector2(0.15f, 0.585f), new Vector2(0.85f, 0.64f),
            new Color(0.05f, 0.07f, 0.12f, 0.9f), 22, false);
        toastBg = toast.gameObject;
        toastText = UiKit.Label("Toast", toast.transform, Vector2.zero, Vector2.one, "", 38,
            TextAnchor.MiddleCenter, Color.white);
        toastBg.SetActive(false);

        laneZones.SetActive(false);
        spellZone.SetActive(false);
    }

    void MakeLaneZone(Transform parent, string name, Vector2 aMin, Vector2 aMax, string label, Lane lane)
    {
        var img = UiKit.Panel(name, parent, aMin, aMax, new Color(1f, 1f, 1f, 0.14f), 30);
        var btn = img.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None;
        btn.onClick.AddListener(() => OnLaneZoneClicked(lane));
        UiKit.Label("Label", img.transform, Vector2.zero, Vector2.one, label, 56, TextAnchor.MiddleCenter,
            new Color(1f, 1f, 1f, 0.65f), true);
    }

    // ---------- взаємодія ----------

    void Toast(string text)
    {
        toastText.text = text;
        toastBg.SetActive(true);
        toastTimer = 1.4f;
    }

    void OnCardClicked(int index)
    {
        var gm = GameManager.Instance;
        var deck = CardSystem.Instance.PlayerDeck;
        if (gm == null || gm.State != MatchState.Playing || deck == null) return;

        if (selected == index) { Deselect(); return; }

        CardData card = deck.Hand[index];
        if (!EnergySystem.Instance.CanAfford(Team.Player, card.cost))
        {
            Toast("Not enough energy");
            if (AudioManager.Instance != null) AudioManager.Instance.PlayNoEnergy();
            return;
        }
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();

        selected = index;
        bool isSpell = card is SpellData;
        laneZones.SetActive(!isSpell);
        spellZone.SetActive(isSpell);
    }

    void OnLaneZoneClicked(Lane lane)
    {
        if (selected < 0) return;
        CardSystem.LastError = null;
        if (!CardSystem.Instance.TryPlay(selected, lane, Vector2.zero)) Toast(FailureText("Cannot play this card now"));
        Deselect();
    }

    void OnSpellZoneClicked(Vector2 screenPos)
    {
        if (selected < 0 || cam == null) return;
        Vector3 w = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
        CardSystem.LastError = null;
        if (!CardSystem.Instance.TryPlay(selected, null, new Vector2(w.x, w.y))) Toast(FailureText("Cannot cast the spell now"));
        Deselect();
    }

    static string FailureText(string fallback)
    {
        string e = CardSystem.LastError;
        if (string.IsNullOrEmpty(e)) return fallback;
        return "Error: " + (e.Length > 70 ? e.Substring(0, 70) : e);
    }

    void Deselect()
    {
        selected = -1;
        if (laneZones != null) laneZones.SetActive(false);
        if (spellZone != null) spellZone.SetActive(false);
    }

    // ---------- оновлення ----------

    void SwitchScreen(GameManager gm)
    {
        shownState = gm.State;
        Deselect();

        hudRoot.SetActive(shownState != MatchState.Menu);
        if (shownState == MatchState.Menu) menu.Show(); else menu.Hide();
        if (shownState == MatchState.Ended) result.Show(gm); else result.Hide();

        AIDifficulty diff = AIController.Selected ?? AIController.Current;
        difficultyText.text = "AI: " + diff;
    }

    void Update()
    {
        var gm = GameManager.Instance;
        var energy = EnergySystem.Instance;
        if (gm == null || energy == null || CardSystem.Instance == null || menu == null) return;

        if (gm.State != shownState) SwitchScreen(gm);
        if (gm.State == MatchState.Menu) return;

        var deck = CardSystem.Instance.PlayerDeck;
        if (deck == null) return;

        // таймер
        int t = Mathf.CeilToInt(gm.TimeLeft);
        timerText.text = (t / 60) + ":" + (t % 60).ToString("00");
        timerText.color = gm.IsDoubleEnergy ? new Color(1f, 0.6f, 0.2f) : Color.white;

        // енергія
        float e = energy.Get(Team.Player);
        float pct = Mathf.Clamp01(e / EnergySystem.Max);
        energyFill.anchorMax = new Vector2(pct, 1f);
        energyFillImage.enabled = pct > 0.03f;
        energyText.text = Mathf.FloorToInt(e) + " / 10" + (gm.IsDoubleEnergy ? "    x2" : "");

        // підказка
        if (toastTimer > 0f)
        {
            toastTimer -= Time.unscaledDeltaTime;
            if (toastTimer <= 0f) toastBg.SetActive(false);
        }

        if (gm.State != MatchState.Playing && selected >= 0) Deselect();

        // карти в руці
        for (int i = 0; i < Deck.HandSize; i++)
        {
            CardData card = deck.Hand[i];
            bool affordable = energy.CanAfford(Team.Player, card.cost);
            cards[i].Show(card, affordable, i == selected);
        }
        nextText.text = "Next: " + deck.Next.displayName;
    }
}
