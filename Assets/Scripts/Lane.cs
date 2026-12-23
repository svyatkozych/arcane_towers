using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Дорога. route — точки від вежі гравця до вежі ворога:
/// [0] вежа гравця, [1..n-2] проміжні точки, [n-1] вежа ворога.
/// Позиції запам'ятовуються на старті, бо башти й фортеці під час бою знищуються.
/// </summary>
public class Lane : MonoBehaviour
{
    [SerializeField] Transform[] route;
    [SerializeField] Transform playerSpawn;
    [SerializeField] Transform enemySpawn;
    [SerializeField] Transform playerFortressPoint;
    [SerializeField] Transform enemyFortressPoint;

    Vector2[] routePos;
    Vector3 playerSpawnPos;
    Vector3 enemySpawnPos;
    Vector2 playerFortressPos;
    Vector2 enemyFortressPos;

    void Awake()
    {
        routePos = new Vector2[route.Length];
        for (int i = 0; i < route.Length; i++) routePos[i] = route[i].position;

        playerSpawnPos = playerSpawn.position;
        enemySpawnPos = enemySpawn.position;
        playerFortressPos = playerFortressPoint.position;
        enemyFortressPos = enemyFortressPoint.position;
    }

    public Vector3 GetSpawnPoint(Team team) => team == Team.Player ? playerSpawnPos : enemySpawnPos;

    public Vector2[] GetPath(Team team)
    {
        var path = new List<Vector2>();
        if (team == Team.Player)
        {
            for (int i = 1; i < routePos.Length; i++) path.Add(routePos[i]);
            path.Add(enemyFortressPos);
        }
        else
        {
            for (int i = routePos.Length - 2; i >= 0; i--) path.Add(routePos[i]);
            path.Add(playerFortressPos);
        }
        return path.ToArray();
    }

    void OnDrawGizmos()
    {
        if (route == null) return;
        Gizmos.color = Color.cyan;
        for (int i = 0; i < route.Length - 1; i++)
            if (route[i] != null && route[i + 1] != null)
                Gizmos.DrawLine(route[i].position, route[i + 1].position);
    }
}
