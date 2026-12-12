using UnityEngine;

/// <summary>Тимчасові кнопки для тесту бою. У тижні 2 замінимо їх картами й енергією.</summary>
public class DebugSpawner : MonoBehaviour
{
    [SerializeField] UnitData[] units;
    [SerializeField] Lane leftLane;
    [SerializeField] Lane rightLane;

    int selected;
    string[] names;

    void Start()
    {
        names = new string[units.Length];
        for (int i = 0; i < units.Length; i++) names[i] = units[i].displayName;
    }

    void OnGUI()
    {
        if (units == null || units.Length == 0) return;

        GUILayout.BeginArea(new Rect(10, 10, Screen.width - 20, 170), GUI.skin.box);
        GUILayout.Label("DEBUG: виклик юнітів");
        selected = GUILayout.Toolbar(selected, names);

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Я: ліва")) UnitSpawner.Instance.Spawn(units[selected], Team.Player, leftLane);
        if (GUILayout.Button("Я: права")) UnitSpawner.Instance.Spawn(units[selected], Team.Player, rightLane);
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Ворог: ліва")) UnitSpawner.Instance.Spawn(units[selected], Team.Enemy, leftLane);
        if (GUILayout.Button("Ворог: права")) UnitSpawner.Instance.Spawn(units[selected], Team.Enemy, rightLane);
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }
}
