using UnityEngine;
using UnityEngine.SceneManagement;

public enum MatchState { Playing, Ended }

/// <summary>Стан матчу. У тижні 1: кінець гри при знищенні фортеці та Restart. Таймер додамо в тижні 3.</summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] Tower playerFortress;
    [SerializeField] Tower enemyFortress;

    public MatchState State { get; private set; } = MatchState.Playing;
    public string ResultText { get; private set; } = "";

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        playerFortress.Died += OnFortressDied;
        enemyFortress.Died += OnFortressDied;
    }

    void OnFortressDied(Damageable fortress)
    {
        if (State != MatchState.Playing) return;
        State = MatchState.Ended;
        ResultText = fortress.Team == Team.Enemy ? "Victory" : "Defeat";
        Time.timeScale = 0f; // заморожуємо бій
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Тимчасовий інтерфейс; у тижні 2 його замінить UIManager.
    void OnGUI()
    {
        if (State != MatchState.Ended) return;
        var rect = new Rect(Screen.width / 2f - 150f, Screen.height / 2f - 80f, 300f, 160f);
        GUI.Box(rect, "");
        var style = new GUIStyle(GUI.skin.label) { fontSize = 36, alignment = TextAnchor.MiddleCenter };
        GUI.Label(new Rect(rect.x, rect.y + 10f, rect.width, 60f), ResultText, style);
        if (GUI.Button(new Rect(rect.x + 75f, rect.y + 90f, 150f, 50f), "Restart")) Restart();
    }
}
