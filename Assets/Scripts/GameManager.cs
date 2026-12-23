using UnityEngine;
using UnityEngine.SceneManagement;

public enum MatchState { Menu, Playing, Ended }

/// <summary>
/// Стан матчу: меню -> матч -> результат. Таймер 4:00, кінець гри при знищенні фортеці,
/// підсумок за часом: кількість башт -> сумарне HP -> нічия. Екрани малює UIManager.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // PLAY AGAIN починає матч одразу, без повернення в меню (static переживає перезавантаження сцени)
    static bool skipMenuOnce;

    [SerializeField] Tower playerFortress;
    [SerializeField] Tower enemyFortress;
    [SerializeField] float matchDuration = 240f;
    [SerializeField] float doubleEnergyTime = 60f; // за стільки секунд до кінця енергія росте вдвічі швидше

    public MatchState State { get; private set; }
    public string ResultText { get; private set; } = "";
    public float TimeLeft { get; private set; }
    public float Elapsed { get; private set; }
    public bool IsDoubleEnergy => State == MatchState.Playing && TimeLeft <= doubleEnergyTime;

    /// <summary>Скільки карт зіграла кожна сторона (індекс = (int)Team). Для статистики.</summary>
    public int[] CardsPlayed = new int[2];

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        TimeLeft = matchDuration;
        State = skipMenuOnce ? MatchState.Playing : MatchState.Menu;
        skipMenuOnce = false;
    }

    void Start()
    {
        playerFortress.Died += OnFortressDied;
        enemyFortress.Died += OnFortressDied;
    }

    void Update()
    {
        if (State != MatchState.Playing) return;

        Elapsed += Time.deltaTime;
        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0f)
        {
            TimeLeft = 0f;
            ResolveByTime();
        }
    }

    /// <summary>Викликається з меню після вибору складності й колоди.</summary>
    public void StartMatch()
    {
        if (State == MatchState.Menu) State = MatchState.Playing;
    }

    void OnFortressDied(Damageable fortress)
    {
        EndMatch(fortress.Team == Team.Enemy ? "Victory" : "Defeat");
    }

    void ResolveByTime()
    {
        int playerTowers = 0, enemyTowers = 0;
        float playerHp = 0f, enemyHp = 0f;

        foreach (var d in Damageable.All)
        {
            var tower = d as Tower;
            if (tower == null || !tower.IsAlive) continue;

            if (tower.Team == Team.Player)
            {
                playerHp += tower.CurrentHP;
                if (!tower.IsMainFortress) playerTowers++;
            }
            else
            {
                enemyHp += tower.CurrentHP;
                if (!tower.IsMainFortress) enemyTowers++;
            }
        }

        string result;
        if (playerTowers != enemyTowers)
            result = playerTowers > enemyTowers ? "Victory" : "Defeat";
        else if (Mathf.Approximately(playerHp, enemyHp))
            result = "Draw";
        else
            result = playerHp > enemyHp ? "Victory" : "Defeat";

        EndMatch(result);
    }

    void EndMatch(string text)
    {
        if (State != MatchState.Playing) return;
        State = MatchState.Ended;
        ResultText = text;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayResult(text);
        Time.timeScale = 0f; // заморожуємо бій
    }

    /// <summary>Новий матч одразу, зі збереженою складністю й колодою.</summary>
    public void Restart()
    {
        skipMenuOnce = true;
        Reload();
    }

    /// <summary>Повернення в головне меню.</summary>
    public void ToMenu()
    {
        skipMenuOnce = false;
        Reload();
    }

    void Reload()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
