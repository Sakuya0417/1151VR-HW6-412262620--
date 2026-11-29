using UnityEngine;

/// <summary>
/// 統一處理滑鼠 / 觸控輸入，同時相容舊版 Input Manager 與新版 Input System。
/// </summary>
public static class PointerInput
{
    /// <summary>取得目前指標（滑鼠游標或第一指觸控）的螢幕座標。</summary>
    public static bool TryGetPosition(out Vector2 pos)
    {
#if ENABLE_INPUT_SYSTEM
        var ts = UnityEngine.InputSystem.Touchscreen.current;
        if (ts != null && ts.primaryTouch.press.isPressed)
        {
            pos = ts.primaryTouch.position.ReadValue();
            return true;
        }
        var m = UnityEngine.InputSystem.Mouse.current;
        if (m != null)
        {
            pos = m.position.ReadValue();
            return true;
        }
        pos = default;
        return false;
#else
        if (Input.touchCount > 0)
        {
            pos = Input.GetTouch(0).position;
            return true;
        }
        pos = Input.mousePosition;
        return true;
#endif
    }

    /// <summary>遊戲結束後，按 R / 點擊 / 觸控 即視為要重新開始。</summary>
    public static bool RestartPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = UnityEngine.InputSystem.Keyboard.current;
        var m = UnityEngine.InputSystem.Mouse.current;
        var ts = UnityEngine.InputSystem.Touchscreen.current;
        return (kb != null && kb.rKey.wasPressedThisFrame)
            || (m != null && m.leftButton.wasPressedThisFrame)
            || (ts != null && ts.primaryTouch.press.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.R) || Input.GetMouseButtonDown(0)
            || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began);
#endif
    }
}
