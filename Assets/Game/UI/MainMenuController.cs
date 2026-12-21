using UnityEngine;
using UnityEngine.SceneManagement;

namespace MirimAPT.World
{
    public sealed class MainMenuController : MonoBehaviour
    {
        const string PlayScene = "MirimV4";
        const float Width = 1672, Height = 941;
        static readonly Color Paper = new Color32(248, 241, 219, 255);
        static readonly Color Accent = new Color32(225, 164, 78, 255);
        bool settings, starting;
        float sensitivity, volume, scale;
        Vector2 origin;
        Font koreanFont;
        GUIStyle lettering;
        Material window;
        Transform backdrop;
        Camera fixedCamera;

        void Awake()
        {
            sensitivity = PlayerPrefs.GetFloat("MouseSensitivity", .12f);
            volume = PlayerPrefs.GetFloat("MasterVolume", 1f);
            AudioListener.volume = volume;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            fixedCamera = gameObject.AddComponent<Camera>();
            fixedCamera.orthographic = true;
            fixedCamera.orthographicSize = .5f;
            fixedCamera.clearFlags = CameraClearFlags.SolidColor;
            fixedCamera.backgroundColor = Color.black;
            gameObject.AddComponent<AudioListener>();
            Mirim.World.NightPatrolMusic.Play();
            window = new Material(Resources.Load<Shader>("MenuWindowRain"));
            window.mainTexture = Resources.Load<Texture2D>("MenuWindow");
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(quad.GetComponent<Collider>());
            quad.name = "Guard office window";
            quad.GetComponent<MeshRenderer>().sharedMaterial = window;
            backdrop = quad.transform;
            backdrop.SetParent(transform, false);
            backdrop.localPosition = Vector3.forward;
            koreanFont = Font.CreateDynamicFontFromOSFont(new[] { "Batang", "바탕", "Malgun Gothic" }, 48);
            lettering = new GUIStyle { font = koreanFont };
            Update();
        }

        static void StartOpeningOnLoad(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != PlayScene) return;
            SceneManager.sceneLoaded -= StartOpeningOnLoad;
            var patrol = FindAnyObjectByType<Mirim.World.Patrol>();
            if (patrol && patrol.gameObject.scene == scene) patrol.RequestOpening();
        }

        void OnDestroy()
        {
            if (window) Destroy(window);
            if (koreanFont) Destroy(koreanFont);
        }

        // Keep reference coordinates shared by the camera plane and IMGUI hit targets.
        void Update()
        {
            scale = Mathf.Min(Screen.width / Width, Screen.height / Height);
            origin = new Vector2((Screen.width - Width * scale) / 2, (Screen.height - Height * scale) / 2);
            backdrop.localScale = new Vector3(Width, Height, 1) * (scale / Screen.height);
            int selected = settings || starting ? -1 : 0;
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (selected == 0 && mouse != null)
            {
                Vector2 point = mouse.position.ReadValue();
                point.y = Screen.height - point.y;
                for (int row = 0; row < 3; row++)
                    if (ButtonRect(row).Contains(point)) selected = row;
            }
            window.SetFloat("_Selected", selected);
        }

        Rect Area(float x, float y, float w, float h) =>
            new Rect(origin.x + (x + 267) * scale, origin.y + y * scale, w * scale, h * scale);

        Rect ButtonRect(int row) => Area(-174,485 + row*68,346,68);

        void Text(Rect rect, string text, float size, Color color, TextAnchor align = TextAnchor.MiddleCenter)
        {
            if (Event.current.type != EventType.Repaint) return;
            lettering.fontSize = Mathf.RoundToInt(size * scale);
            lettering.alignment = align;
            var shadow = rect;
            shadow.y += Mathf.Max(1, 2 * scale);
            lettering.normal.textColor = new Color(0, 0, 0, .9f);
            lettering.Draw(shadow, text, false, false, false, false);
            lettering.normal.textColor = color;
            lettering.Draw(rect, text, false, false, false, false);
        }

        float Slider(float y, string caption, float current, float min, float max, string display)
        {
            var row = Area(-180, y, 360, 36);
            Text(row, caption, 24, Paper, TextAnchor.MiddleLeft);
            Text(row, display, 23, Accent, TextAnchor.MiddleRight);
            var track = Area(-180, y+39, 360, 32);
            int id = GUIUtility.GetControlID(FocusType.Passive, track);
            var input = Event.current;
            float next = current;
            if (input.type == EventType.MouseDown && input.button == 0 && track.Contains(input.mousePosition))
                GUIUtility.hotControl = id;
            if (GUIUtility.hotControl == id && (input.type == EventType.MouseDown ||
                input.type == EventType.MouseDrag || input.type == EventType.MouseUp))
            {
                next = Mathf.Lerp(min, max, (input.mousePosition.x - track.x) / track.width);
                if (input.type == EventType.MouseUp) GUIUtility.hotControl = 0;
                input.Use();
            }
            float fill = 360 * Mathf.InverseLerp(min, max, next);
            DrawRect(Area(-180,y+53,360,4), new Color(.65f,.75f,.7f,.46f));
            DrawRect(Area(-180,y+53,fill,4), Accent);
            DrawRect(Area(fill-185,y+43,10,24), track.Contains(Event.current.mousePosition) ? Color.white : Paper);
            return next;
        }

        void OnGUI()
        {
            if (starting)
            {
                Text(Area(-180,529,360,68), "순찰 준비 중…", 31, Paper);
                return;
            }
            if (settings)
            {
                float s = Slider(488, "마우스 감도", sensitivity, .03f, .4f, sensitivity.ToString("0.00"));
                float v = Slider(581, "전체 음량", volume, 0, 1, Mathf.RoundToInt(volume*100) + "%");
                if (s != sensitivity || v != volume)
                {
                    PlayerPrefs.SetFloat("MouseSensitivity", sensitivity = s);
                    PlayerPrefs.SetFloat("MasterVolume", volume = v);
                    AudioListener.volume = v;
                }
                Rect back = Area(-180,668,360,60);
                Text(back, "뒤로", 30, back.Contains(Event.current.mousePosition) ? Accent : Paper);
                if (GUI.Button(back, GUIContent.none, GUIStyle.none))
                {
                    PlayerPrefs.Save();
                    settings = false;
                }
                return;
            }
            if (GUI.Button(ButtonRect(0), GUIContent.none, GUIStyle.none))
            {
                starting = true;
                SceneManager.sceneLoaded += StartOpeningOnLoad;
                SceneManager.LoadSceneAsync(PlayScene);
            }
            if (GUI.Button(ButtonRect(1), GUIContent.none, GUIStyle.none)) settings = true;
            if (GUI.Button(ButtonRect(2), GUIContent.none, GUIStyle.none))
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
        }

        static void DrawRect(Rect rect, Color color)
        {
            Color old=GUI.color; GUI.color=color; GUI.DrawTexture(rect,Texture2D.whiteTexture); GUI.color=old;
        }
    }
}
