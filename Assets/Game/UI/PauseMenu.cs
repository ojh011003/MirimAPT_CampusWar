using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public sealed class PauseMenu : MonoBehaviour
{
    static PauseMenu active;
    Texture2D blurredFrame;
    bool paused;
    int changedFrame = -1;
    CursorLockMode previousLock;
    bool previousVisible;

    public static bool BlocksInput => active && (active.paused || active.changedFrame == Time.frameCount);
    Font koreanFont;
    GUIStyle lettering;
    Texture2D shade;
    float scale;
    float menuTop;

    public static bool IsPaused => active && active.paused;

    public static void Toggle()
    {
        if (!active) active = FindAnyObjectByType<PauseMenu>();
        if (active) active.SetPaused(!active.paused);
    }

    void SetPaused(bool value)
    {
        if (paused == value) return;
        changedFrame = Time.frameCount;
        if (value)
        {
            previousLock = Cursor.lockState;
            previousVisible = Cursor.visible;
        }
        paused = value;
        Time.timeScale = paused ? 0f : 1f;
        Cursor.lockState = paused ? CursorLockMode.None : previousLock;
        Cursor.visible = paused || previousVisible;
        if (paused) CaptureBlur();
        else if (blurredFrame) { Destroy(blurredFrame); blurredFrame = null; }
    }

    void CaptureBlur()
    {
        if (Application.isBatchMode) return; // No Game view render target.
        var shot = ScreenCapture.CaptureScreenshotAsTexture();
        if (!shot) return;
        int width = Mathf.Max(1, shot.width / 12), height = Mathf.Max(1, shot.height / 12);
        var rt = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.Default, RenderTextureReadWrite.Default);
        Graphics.Blit(shot, rt);
        var previous = RenderTexture.active;
        RenderTexture.active = rt;
        blurredFrame = new Texture2D(width, height, TextureFormat.RGB24, false);
        blurredFrame.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        blurredFrame.Apply();
        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(rt);
        Destroy(shot);
    }

    void OnGUI()
    {
        if (!paused) return;
        if (lettering == null) InitStyles();
        scale = Mathf.Min(Screen.width / 1672f, Screen.height / 941f);
        bool showEndShift = TryGetComponent<NightShift>(out var shift) && shift.CanEndFromPause;
        float menuHeight = showEndShift ? 304f : 236f;
        menuTop = (Screen.height - menuHeight * scale) * .5f;
        if (blurredFrame) GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), blurredFrame, ScaleMode.StretchToFill, false);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), shade);
        Text(Area(0, 346, 72), "일시정지", 34, Paper);
        if (MenuButton(100, "계속하기")) SetPaused(false);
        if (MenuButton(168, "메인 메뉴"))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }
        if (showEndShift && MenuButton(236, "업무 중단"))
        {
            SetPaused(false);
            shift.EndShift();
            return;
        }
    }

    static readonly Color Paper = new Color32(248, 241, 219, 255);
    static readonly Color Accent = new Color32(225, 164, 78, 255);

    void InitStyles()
    {
        koreanFont = Font.CreateDynamicFontFromOSFont(new[] { "Batang", "바탕", "Malgun Gothic" }, 48);
        lettering = new GUIStyle { font = koreanFont, alignment = TextAnchor.MiddleCenter };
        shade = new Texture2D(128, 72, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < shade.height; y++)
        for (int x = 0; x < shade.width; x++)
        {
            float u = x / 127f - .5f, v = y / 71f - .5f;
            float veil = .15f + .95f * (u * u + v * v) + .45f * Mathf.Exp(-14 * u * u - 24 * (v - .22f) * (v - .22f));
            shade.SetPixel(x, y, new Color(.005f, .025f, .028f, Mathf.Clamp01(veil)));
        }
        shade.Apply(false, true);
    }

    Rect Area(float y, float w, float h) =>
        new Rect((Screen.width - w * scale) * .5f, menuTop + y * scale, w * scale, h * scale);

    void Text(Rect rect, string text, float size, Color color)
    {
        if (Event.current.type != EventType.Repaint) return;
        lettering.fontSize = Mathf.RoundToInt(size * scale);
        var shadow = rect;
        shadow.y += Mathf.Max(1, 2 * scale);
        lettering.normal.textColor = new Color(0, 0, 0, .9f);
        lettering.Draw(shadow, text, false, false, false, false);
        lettering.normal.textColor = color;
        lettering.Draw(rect, text, false, false, false, false);
    }

    bool MenuButton(float y, string text)
    {
        Rect rect = Area(y, 346, 68);
        bool hover = rect.Contains(Event.current.mousePosition);
        bool down = hover && GUIUtility.hotControl != 0;
        DrawRect(rect, down ? new Color(.30f, .20f, .075f, .92f) : hover ?
            new Color(.22f, .15f, .065f, .86f) : new Color(.035f, .04f, .035f, .72f));
        DrawBorder(rect, hover ? Accent : new Color(.62f, .48f, .27f, .8f), Mathf.Max(1, 1.5f * scale));
        Text(rect, text, 28, hover ? Accent : Paper);
        return GUI.Button(rect, GUIContent.none, GUIStyle.none);
    }

    static void DrawRect(Rect rect, Color color)
    {
        Color old = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = old;
    }

    static void DrawBorder(Rect rect, Color color, float thickness)
    {
        DrawRect(new Rect(rect.x, rect.y, rect.width, thickness), color);
        DrawRect(new Rect(rect.x, rect.yMax - thickness, rect.width, thickness), color);
        DrawRect(new Rect(rect.x, rect.y, thickness, rect.height), color);
        DrawRect(new Rect(rect.xMax - thickness, rect.y, thickness, rect.height), color);
    }

    void OnDestroy()
    {
        if (active == this) active = null;
        Time.timeScale = 1f;
        if (blurredFrame) Destroy(blurredFrame);
        if (shade) Destroy(shade);
        if (koreanFont) Destroy(koreanFont);
    }
}
