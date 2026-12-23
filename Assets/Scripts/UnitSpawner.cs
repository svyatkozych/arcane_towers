using UnityEngine;

/// <summary>Єдине місце, де створюються юніти. Його викликають CardSystem і AIController.</summary>
public class UnitSpawner : MonoBehaviour
{
    public static UnitSpawner Instance { get; private set; }

    [SerializeField] Unit unitPrefab;

    void Awake() => Instance = this;

    public void Spawn(UnitData data, Team team, Lane lane)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayDeploy();

        Vector2[] path = lane.GetPath(team);
        Vector3 basePos = lane.GetSpawnPoint(team);

        for (int i = 0; i < data.spawnCount; i++)
        {
            Vector2 offset = data.spawnCount > 1 ? Random.insideUnitCircle * 0.6f : Vector2.zero;
            Unit u = Instantiate(unitPrefab, basePos + (Vector3)offset, Quaternion.identity);
            u.Init(data, team, path);
        }
    }
}
