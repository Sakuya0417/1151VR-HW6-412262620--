using System.IO;
using UnityEngine;

/// <summary>
/// 開發小工具：遊戲執行中按 F9，把畫面存成 PNG 到專案根目錄的 Screenshots/ 資料夾。
/// 遊戲進行中存成 gameplay.png，遊戲結束後存成 gameover.png（用於作業繳交截圖）。
/// 不需要放進場景，載入場景後會自動建立。
/// </summary>
public class ScreenshotTool : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        var go = new GameObject("ScreenshotTool");
        DontDestroyOnLoad(go);
        go.AddComponent<ScreenshotTool>();
    }

    void Update()
    {
        if (!Pressed()) return;

        string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Screenshots"));
        Directory.CreateDirectory(dir);

        bool over = GameDirector.Instance != null && GameDirector.Instance.IsOver;
        string file = Path.Combine(dir, over ? "gameover.png" : "gameplay.png");
        ScreenCapture.CaptureScreenshot(file);
        Debug.Log("[HW6] Screenshot saved: " + file);
    }

    static bool Pressed()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = UnityEngine.InputSystem.Keyboard.current;
        return kb != null && kb.f9Key.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.F9);
#endif
    }
}
