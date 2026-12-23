using UnityEngine;

/// <summary>
/// У збірці підганяє вікно під формат 9:16 і висоту монітора, щоб арена й інтерфейс не обрізалися.
/// У редакторі нічого не робить.
/// </summary>
public static class ScreenSetup
{
#if !UNITY_EDITOR
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Apply()
    {
        int maxHeight = Mathf.RoundToInt(Display.main.systemHeight * 0.88f);
        int h = Mathf.Min(1280, maxHeight);
        h -= h % 2;
        int w = h * 9 / 16;
        w -= w % 2;
        Screen.SetResolution(w, h, FullScreenMode.Windowed);
    }
#endif
}
