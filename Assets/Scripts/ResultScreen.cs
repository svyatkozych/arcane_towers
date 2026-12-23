using UnityEngine;
using UnityEngine.UI;

/// <summary>Екран результату матчу: Victory / Defeat / Draw, статистика, кнопки PLAY AGAIN і MENU.</summary>
public class ResultScreen
{
    readonly GameObject panel;
    readonly Text title;
    readonly Text stats;

    public ResultScreen(Transform root)
    {
        var dim = UiKit.Rect("ResultPanel", root, Vector2.zero, Vector2.one);
        panel = dim.gameObject;
        dim.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.72f); // блокує кліки по арені

        var box = UiKit.Panel("Box", dim, new Vector2(0.07f, 0.22f), new Vector2(0.93f, 0.80f), UiKit.DarkPanel, 30);

        title = UiKit.Label("Title", box.transform, new Vector2(0f, 0.74f), new Vector2(1f, 0.96f), "", 120,
            TextAnchor.MiddleCenter, Color.white, true);
        var line = UiKit.Rect("Divider", box.transform, new Vector2(0.15f, 0.735f), new Vector2(0.85f, 0.74f));
        line.gameObject.AddComponent<Image>().color = new Color(UiKit.Gold.r, UiKit.Gold.g, UiKit.Gold.b, 0.6f);

        stats = UiKit.Label("Stats", box.transform, new Vector2(0.06f, 0.36f), new Vector2(0.94f, 0.72f), "", 44,
            TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.92f));

        UiKit.MakeButton("PlayAgain", box.transform, new Vector2(0.08f, 0.185f), new Vector2(0.92f, 0.32f),
            "PLAY AGAIN", 56, UiKit.Green, () => GameManager.Instance.Restart());
        UiKit.MakeButton("Menu", box.transform, new Vector2(0.08f, 0.04f), new Vector2(0.92f, 0.17f),
            "MAIN MENU", 50, UiKit.Slate, () => GameManager.Instance.ToMenu());

        panel.SetActive(false);
    }

    public void Show(GameManager gm)
    {
        title.text = gm.ResultText.ToUpper();
        title.color = gm.ResultText == "Victory" ? UiKit.Gold
                    : gm.ResultText == "Defeat" ? new Color(1f, 0.42f, 0.42f)
                    : new Color(0.8f, 0.85f, 0.92f);

        int playerAlive = 0, enemyAlive = 0;
        foreach (var d in Damageable.All)
        {
            var tower = d as Tower;
            if (tower == null || !tower.IsAlive) continue;
            if (tower.Team == Team.Player) playerAlive++; else enemyAlive++;
        }

        int secs = Mathf.RoundToInt(gm.Elapsed);
        AIDifficulty diff = AIController.Selected ?? AIController.Current;
        stats.text =
            "Difficulty: " + diff + "\n" +
            "Match time: " + (secs / 60) + ":" + (secs % 60).ToString("00") + "\n" +
            "Enemy structures destroyed: " + (3 - enemyAlive) + " / 3\n" +
            "Your structures lost: " + (3 - playerAlive) + " / 3\n" +
            "Cards played: " + gm.CardsPlayed[(int)Team.Player];

        panel.SetActive(true);
    }

    public void Hide() => panel.SetActive(false);
}
