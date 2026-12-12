using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Дорога. route — точки від вежі гравця до вежі ворога:
/// [0] вежа гравця, [1..n-2] проміжні точки, [n-1] вежа ворога.
/// </summary>
public class Lane : MonoBehaviour
{
    [SerializeField] Transform[] route;
    [SerializeField] Transform playerSpawn;
    [SerializeField] Transform enemySpawn;
    [SerializeField] Transform playerFortressPoint;
    [SerializeField] Transform enemyFortressPoint;

    public Vector3 GetSpawnPoint(Team team) => (team == Team.Player ? playerSpawn : enemySpawn).position;

    public Vector2[] GetPath(Team team)
    {
        var path = new List<Vector2>();
        if (team == Team.Player)
        {
            for (int i = 1; i < route.Length; i++) path.Add(route[i].position);
            path.Add(enemyFortressPoint.position);
        }
        else
        {
            for (int i = route.Length - 2; i >= 0; i--) path.Add(route[i].position);
            path.Add(playerFortressPoint.position);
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
