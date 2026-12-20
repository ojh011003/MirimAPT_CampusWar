using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public sealed class PauseMenu : MonoBehaviour
{
    static PauseMenu active;
    Texture2D blurredFrame;
    bool paused;
    Font koreanFont;
    GUIStyle lettering;
    Texture2D shade, titleArt;
    float scale;

    public static bool IsPaused => active && active.paused;

    public static void Toggle()
    {
        if (!active) active = FindAnyObjectByType<PauseMenu>();
        if (active) active.SetPaused(!active.paused);
    }

    void SetPaused(bool value)
    {
        if (paused == value) return;
        paused = value;
        Time.timeScale = paused ? 0f : 1f;
        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = paused;
        if (paused) CaptureBlur();
        else if (blurredFrame) { Destroy(blurredFrame); blurredFrame = null; }
    }

    void CaptureBlur()
    {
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
        scale = Mathf.Min(Screen.height / 900f, Screen.width / 820f);
        if (blurredFrame) GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), blurredFrame, ScaleMode.StretchToFill, false);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), shade);
        if (titleArt)
        {
            var logo = Area(-343, 75, 686, 232);
            GUI.color = new Color(0, 0, 0, .85f);
            GUI.DrawTexture(logo, titleArt, ScaleMode.ScaleToFit);
            GUI.color = Color.white;
            logo.y -= 4 * scale;
            GUI.DrawTexture(logo, titleArt, ScaleMode.ScaleToFit);
        }
        else Text(Area(-400, 155, 800, 100), "미림아파트 야간일지", 66, Paper);
        Text(Area(-300, 300, 600, 58), "일시정지", 30, Paper);
        if (MenuButton(390, "계속하기")) SetPaused(false);
        if (TryGetComponent<NightShift>(out var shift) && shift.CanEndFromPause && MenuButton(568, "업무 중단"))
        {
            SetPaused(false);
            shift.EndShift();
            return;
        }
        if (MenuButton(479, "메인 메뉴"))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }
    }

    static readonly Color Paper = new Color32(244, 243, 226, 255);
    static readonly Color Accent = new Color32(255, 161, 129, 255);

    void InitStyles()
    {
        titleArt = Resources.Load<Texture2D>("MirimNightTitle");
        koreanFont = Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic", "Apple SD Gothic Neo", "Noto Sans CJK KR" }, 64);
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

    Rect Area(float x, float y, float w, float h) =>
        new Rect(Screen.width * .5f + x * scale, Screen.height * .48f + (y - 432) * scale, w * scale, h * scale);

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
        Rect rect = Area(-200, y, 400, 68);
        bool hover = rect.Contains(Event.current.mousePosition);
        bool down = hover && GUIUtility.hotControl != 0;
        DrawRect(rect, down ? new Color(.25f, .28f, .21f, .85f) : hover ?
            new Color(.25f, .065f, .05f, .78f) : new Color(.018f, .052f, .05f, .62f));
        DrawBorder(rect, hover ? Accent : new Color(.67f, .78f, .69f, .75f), Mathf.Max(1, 1.5f * scale));
        if (hover)
        {
            DrawRect(Area(-200, y, 5, 68), Accent);
            DrawRect(Area(195, y, 5, 68), Accent);
        }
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
