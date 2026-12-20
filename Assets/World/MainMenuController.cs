using UnityEngine;
using UnityEngine.SceneManagement;
using Mirim.World;

namespace MirimAPT.World
{
    public sealed class MainMenuController : MonoBehaviour
    {
        const string PlayScene = "MirimV4";
        bool settings;
        float sensitivity;
        float volume;
        bool starting;
        Material[] materials = System.Array.Empty<Material>();
        Font koreanFont;
        Camera droneCamera;


        void Awake()
        {
            sensitivity = PlayerPrefs.GetFloat("MouseSensitivity", .12f);
            volume = PlayerPrefs.GetFloat("MasterVolume", 1f);
            AudioListener.volume = volume;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.sceneLoaded += PrepareBackground;
            SceneManager.LoadSceneAsync(PlayScene, LoadSceneMode.Additive);
        }

        // sceneLoaded runs after Patrol.Awake adds NightShift, before Start creates the HUD.
        void PrepareBackground(Scene scene, LoadSceneMode mode)
        {
            if (mode != LoadSceneMode.Additive || scene.name != PlayScene) return;
            SceneManager.sceneLoaded -= PrepareBackground;
            SceneManager.SetActiveScene(scene);
            foreach (var root in scene.GetRootGameObjects())
            {
                var patrol = root.GetComponentInChildren<Patrol>();
                if (!patrol) continue;
                patrol.enabled = false;
                if (patrol.TryGetComponent<NightShift>(out var shift)) shift.enabled = false;
                droneCamera = patrol.GetComponentInChildren<Camera>();
                droneCamera.fieldOfView = 56;
                break;
            }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            BuildRoadsideApartment();
            if (starting) SceneManager.LoadSceneAsync(PlayScene);
        }

        void BuildRoadsideApartment()
        {
            var concrete = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(.30f,.32f,.31f) };
            var trim = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(.20f,.22f,.22f) };
            var glass = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(.13f,.21f,.23f),
                enableInstancing = true };
            materials = new[] { concrete, trim, glass };
            glass.EnableKeyword("_EMISSION");
            glass.SetColor("_EmissionColor", new Color(.18f,.22f,.20f));
            var building = new GameObject("Roadside Apartment Backdrop").transform;
            building.position = new Vector3(0, 0, -39);
            Block(building, "Apartment mass", new Vector3(0,9.5f,0), new Vector3(25,19,9), concrete);
            Block(building, "Roof parapet", new Vector3(0,19.2f,0), new Vector3(25.6f,.5f,9.6f), trim);
            for (int floor=0; floor<6; floor++)
            {
                float y=1.8f+floor*2.85f;
                Block(building, "Floor band", new Vector3(0,y-.95f,-4.56f), new Vector3(25.2f,.12f,.16f), trim);
                for (int bay=0; bay<8; bay++)
                {
                    float x=-10.5f+bay*3f;
                    Block(building, "Window", new Vector3(x,y,-4.58f), new Vector3(1.25f,1.35f,.08f), glass);
                    Block(building, "Window", new Vector3(x,y,4.58f), new Vector3(1.25f,1.35f,.08f), glass);
                }
                for (int bay=0; bay<3; bay++)
                {
                    float z=-2.7f+bay*2.7f;
                    Block(building, "Window", new Vector3(-12.58f,y,z), new Vector3(.08f,1.35f,1.25f), glass);
                    Block(building, "Window", new Vector3(12.58f,y,z), new Vector3(.08f,1.35f,1.25f), glass);
                }
            }
        }

        static void Block(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            var block=GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name=name;
            block.transform.SetParent(parent,false);
            block.transform.localPosition=position;
            block.transform.localScale=scale;
            block.GetComponent<Renderer>().sharedMaterial=material;
            Destroy(block.GetComponent<Collider>());
        }

        void LateUpdate()
        {
            if (!droneCamera) return;
            float angle = (Time.unscaledTime * 2.4f + 155f) * Mathf.Deg2Rad;
            var target = new Vector3(2, 4.4f, -2);
            var offset = new Vector3(Mathf.Sin(angle) * 12, 5.2f + .4f * Mathf.Sin(angle), Mathf.Cos(angle) * 12);
            droneCamera.transform.SetPositionAndRotation(target + offset, Quaternion.LookRotation(-offset));
        }

        static readonly Color Paper = new Color32(244, 243, 226, 255);
        static readonly Color Accent = new Color32(255, 161, 129, 255);
        GUIStyle lettering;
        Texture2D shade, titleArt;
        float scale;

        void OnDestroy()
        {
            SceneManager.sceneLoaded -= PrepareBackground;
            if (shade) Destroy(shade);
            if (koreanFont) Destroy(koreanFont);
            foreach (var material in materials) Destroy(material);
        }

        void InitStyles()
        {
            titleArt = Resources.Load<Texture2D>("MirimNightTitle");
            koreanFont = Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic", "Apple SD Gothic Neo", "Noto Sans CJK KR" }, 64);
            lettering = new GUIStyle { font = koreanFont, alignment = TextAnchor.MiddleCenter };
            // Soft vignette behind the title, with the lower courtyard left visible.
            shade = new Texture2D(128, 72, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < shade.height; y++)
            for (int x = 0; x < shade.width; x++)
            {
                float u = x / 127f - .5f, v = y / 71f - .5f;
                float veil = .15f + .95f * (u*u + v*v) + .45f * Mathf.Exp(-14*u*u - 24*(v-.22f)*(v-.22f));
                shade.SetPixel(x, y, new Color(.005f, .025f, .028f, Mathf.Clamp01(veil)));
            }
            shade.Apply(false, true);
        }

        Rect Area(float x, float y, float w, float h) =>
            new Rect(Screen.width * .5f + x * scale, Screen.height * .48f + (y - 432) * scale, w * scale, h * scale);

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

        bool MenuButton(float y, string text)
        {
            Rect r = Area(-200, y, 400, 68);
            bool hover = r.Contains(Event.current.mousePosition);
            bool down = hover && GUIUtility.hotControl != 0;
            DrawRect(r, down ? new Color(.25f,.28f,.21f,.85f) : hover ?
                new Color(.25f,.065f,.05f,.78f) : new Color(.018f,.052f,.05f,.62f));
            DrawBorder(r, hover ? Accent : new Color(.67f,.78f,.69f,.75f), Mathf.Max(1, 1.5f * scale));
            if (hover)
            {
                DrawRect(Area(-200,y,5,68), Accent);
                DrawRect(Area(195,y,5,68), Accent);
            }
            Text(r, text, 28, hover ? Accent : Paper);
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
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
            if (lettering == null) InitStyles();
            scale = Mathf.Min(Screen.height / 900f, Screen.width / 820f);
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height), shade);
            if (titleArt)
            {
                var logo = Area(-343, 75, 686, 232);
                GUI.color = new Color(0,0,0,.85f);
                GUI.DrawTexture(logo, titleArt, ScaleMode.ScaleToFit);
                GUI.color = Color.white;
                logo.y -= 4 * scale;
                GUI.DrawTexture(logo, titleArt, ScaleMode.ScaleToFit);
            }
            else Text(Area(-400,155,800,100), "미림아파트 야간일지", 66, Paper);
            if (starting)
            {
                Text(Area(-200,390,400,60), "순찰 준비 중…", 28, Paper);
                return;
            }
            if (settings)
            {
                var panel = Area(-214,333,428,212);
                DrawRect(panel, new Color(.012f,.04f,.04f,.83f));
                DrawBorder(panel, new Color(.67f,.78f,.69f,.7f), Mathf.Max(1, scale));
                float s = Slider(356, "마우스 감도", sensitivity, .03f, .4f, sensitivity.ToString("0.00"));
                float v = Slider(449, "전체 음량", volume, 0, 1, Mathf.RoundToInt(volume*100) + "%");
                if (s != sensitivity || v != volume)
                {
                    PlayerPrefs.SetFloat("MouseSensitivity", sensitivity = s);
                    PlayerPrefs.SetFloat("MasterVolume", volume = v);
                    AudioListener.volume = v;
                }
                if (MenuButton(565, "뒤로"))
                {
                    PlayerPrefs.Save();
                    settings = false;
                }
                return;
            }
            if (MenuButton(340, "게임 시작"))
            {
                starting = true;
                if (droneCamera) SceneManager.LoadSceneAsync(PlayScene);
            }
            if (MenuButton(429, "설정")) settings = true;
            if (MenuButton(518, "게임 종료"))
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

        static void DrawBorder(Rect rect, Color color, float thickness)
        {
            DrawRect(new Rect(rect.x,rect.y,rect.width,thickness),color);
            DrawRect(new Rect(rect.x,rect.yMax-thickness,rect.width,thickness),color);
            DrawRect(new Rect(rect.x,rect.y,thickness,rect.height),color);
            DrawRect(new Rect(rect.xMax-thickness,rect.y,thickness,rect.height),color);
        }
    }
}
