using UnityEngine;

/// <summary>
/// Енергія обох сторін. Максимум 10, старт 5.
/// +1 за 2 секунди, в останню хвилину +1 за секунду.
/// </summary>
public class EnergySystem : MonoBehaviour
{
    public static EnergySystem Instance { get; private set; }

    public const float Max = 10f;

    [SerializeField] float startEnergy = 5f;
    [SerializeField] float secondsPerEnergy = 2f;
    [SerializeField] float fastSecondsPerEnergy = 1f;

    readonly float[] energy = new float[2];

    void Awake()
    {
        Instance = this;
        energy[0] = startEnergy;
        energy[1] = startEnergy;
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm != null && gm.State != MatchState.Playing) return;

        float interval = (gm != null && gm.IsDoubleEnergy) ? fastSecondsPerEnergy : secondsPerEnergy;
        float gain = Time.deltaTime / interval;
        for (int i = 0; i < energy.Length; i++)
            energy[i] = Mathf.Min(Max, energy[i] + gain);
    }

    public float Get(Team team) => energy[(int)team];

    public bool CanAfford(Team team, int cost) => energy[(int)team] >= cost;

    public bool TrySpend(Team team, int cost)
    {
        if (!CanAfford(team, cost)) return false;
        energy[(int)team] -= cost;
        return true;
    }
}
