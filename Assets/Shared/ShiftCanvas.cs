using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Runtime uGUI built from the bundled font, plain Images and Text.
public sealed class ShiftCanvas
{
    readonly Transform root;
    readonly Font bundled;
    Font korean;
    readonly Text objective, totals, feedback, clock, title, speech;
    readonly GameObject overlay;
    readonly Button[] options = new Button[3];
    readonly Text[] captions = new Text[3];
    readonly Button background;
    readonly Button fieldChoice;
    readonly DialoguePlayback playback;
    readonly Color paper = new Color(.91f,.94f,.87f);
    readonly Color accent = new Color(.76f,.86f,.57f);
    readonly Color ink = new Color(.07f,.11f,.10f,.97f);
    public void ShowHud(bool visible) { if(root) root.gameObject.SetActive(visible); }
    public bool Modal => overlay.activeSelf;

    public ShiftCanvas(Transform parent, Action<int> select, Action next, Action openChoice)
    {
        playback = new DialoguePlayback(parent.gameObject);
        bundled = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (!bundled.HasCharacter('림'))
            korean = Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic", "Apple SD Gothic Neo", "Noto Sans CJK KR" }, 24);
        else korean = bundled;

        var canvas = new GameObject("Night Shift UI", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.transform.SetParent(parent, false);
        root = canvas.transform;
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.GetComponent<Canvas>().sortingOrder = 80;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = .5f;

        if (!UnityEngine.Object.FindFirstObjectByType<EventSystem>())
        {
            var events = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            events.transform.SetParent(parent, false);
        }

        var hud = Panel(root,"HUD",ink);
        Place(hud,0,1,16,-16,490,108,0,1);
        objective = Label(hud,"Objective",21,paper,14,-9,462,35);
        totals = Label(hud,"Totals",16,accent,14,-46,462,26);
        feedback = Label(hud,"Notice",15,paper,14,-73,462,28);
        clock = Label(root,"Response time",30,accent,0,0,170,50);
        Place(clock.rectTransform,1,1,-20,-18,170,50,1,1);
        clock.alignment = TextAnchor.MiddleRight;
        fieldChoice = MakeButton(hud,"Field choice",out var fieldText);
        Place((RectTransform)fieldChoice.transform,1,0,-8,6,140,32,1,0);
        Write(fieldText,"민원 선택","Case options");
        fieldChoice.onClick.AddListener(()=>openChoice());
        fieldChoice.gameObject.SetActive(false);

        var shade = Panel(root,"Modal",new Color(.015f,.027f,.026f,.73f));
        Stretch(shade);
        overlay = shade.gameObject;
        background = overlay.AddComponent<Button>();
        background.transition = Selectable.Transition.None;
        background.navigation = new Navigation { mode = Navigation.Mode.None };
        background.onClick.AddListener(()=>next());
        var card = Panel(shade,"Panel",ink);
        Place(card,.5f,.5f,0,-20,640,252,.5f,.5f);
        card.GetComponent<Image>().raycastTarget = false;
        title = Label(card,"Title",21,accent,28,-18,584,34);
        speech = Label(card,"Body",22,paper,28,-63,584,105);
        for (int i=0;i<options.Length;i++)
        {
            int index=i;
            options[i]=MakeButton(card,"Option "+(i+1),out captions[i]);
            Place((RectTransform)options[i].transform,0,0,28+i*197,20,188,42,0,0);
            options[i].onClick.AddListener(()=>select(index));
        }
        overlay.SetActive(false);
    }

    static RectTransform Rect(Transform parent,string name)
    {
        var go = new GameObject(name,typeof(RectTransform));
        go.transform.SetParent(parent,false);
        return (RectTransform)go.transform;
    }
    static void Place(RectTransform t,float ax,float ay,float x,float y,float w,float h,float px,float py)
    {
        t.anchorMin=t.anchorMax=new Vector2(ax,ay);
        t.pivot=new Vector2(px,py);
        t.sizeDelta=new Vector2(w,h);
        t.anchoredPosition=new Vector2(x,y);
    }
    static void Stretch(RectTransform t)
    {
        t.anchorMin=Vector2.zero; t.anchorMax=Vector2.one;
        t.offsetMin=t.offsetMax=Vector2.zero;
    }
    static RectTransform Panel(Transform parent,string name,Color color)
    {
        var rt=Rect(parent,name);
        rt.gameObject.AddComponent<Image>().color=color;
        return rt;
    }
    Text Label(Transform parent,string name,int size,Color color,float x,float y,float w,float h)
    {
        var rt=Rect(parent,name);
        Place(rt,0,1,x,y,w,h,0,1);
        var label=rt.gameObject.AddComponent<Text>();
        label.font=bundled; label.fontSize=size; label.color=color;
        label.alignment=TextAnchor.MiddleLeft; label.raycastTarget=false;
        label.supportRichText=false;
        return label;
    }
    Button MakeButton(Transform parent,string name,out Text caption)
    {
        var rt=Panel(parent,name,new Color(.20f,.29f,.25f));
        var b=rt.gameObject.AddComponent<Button>();
        b.targetGraphic=rt.GetComponent<Image>();
        b.navigation=new Navigation { mode=Navigation.Mode.None };
        caption=Label(rt,"Label",17,paper,0,0,1,1);
        Stretch(caption.rectTransform);
        caption.alignment=TextAnchor.MiddleCenter;
        return b;
    }

    void Write(Text text,string ko,string en)
    {
        bool supported=korean;
        if (supported)
        {
            foreach (char c in ko)
                if (!char.IsWhiteSpace(c) && !korean.HasCharacter(c)) { supported=false; break; }
        }
        text.font=supported?korean:bundled;
        text.text=supported?ko:en;
    }

    public void Hud(string goal,string english,string stats,string englishStats)
    {
        Write(objective,goal,english); Write(totals,stats,englishStats);
    }
    public void Notice(string ko,string en) => Write(feedback,ko,en);
    public void Timer(string value) => clock.text=value;
    public void FieldChoice(bool visible) => fieldChoice.gameObject.SetActive(visible);
    public void SetOptionAvailable(int index, bool available) => options[index].interactable=available;
    public void Close()
    {
        playback.Stop();
        overlay.SetActive(false);
    }
    public void Tick(float delta)
    {
        if (!playback.Typing) return;
        playback.Tick(delta);
        speech.text = playback.Visible;
    }
    public bool Skip()
    {
        if (!playback.Skip()) return false;
        speech.text = playback.Visible;
        return true;
    }
    public void Dialogue(string koTitle,string enTitle,string koBody,string enBody,
        (string ko,string en) next)
    {
        Page(koTitle,enTitle,koBody,enBody,next);
        playback.Begin(koTitle, speech.text, koBody);
        speech.text = "";
    }
    public void Page(string koTitle,string enTitle,string koBody,string enBody,
        params (string ko,string en)[] buttons)
    {
        playback.Stop();
        overlay.SetActive(true);
        Write(title,koTitle,enTitle); Write(speech,koBody,enBody);
        for(int i=0;i<options.Length;i++)
        {
            options[i].gameObject.SetActive(i<buttons.Length);
            options[i].interactable=true;
            if(i<buttons.Length) Write(captions[i],buttons[i].ko,buttons[i].en);
        }
        if(EventSystem.current) EventSystem.current.SetSelectedGameObject(null);
    }
    public void Destroy()
    {
        playback.Dispose();
        if(root) UnityEngine.Object.Destroy(root.gameObject);
        if(korean && korean!=bundled) UnityEngine.Object.Destroy(korean);
    }
}
