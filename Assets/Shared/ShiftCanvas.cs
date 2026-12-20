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
    readonly Text coinReward;
    readonly Text escortReply;
    float replyUntil;
    static readonly (string ko,string en)[] escortReplies =
    {
        ("네, 네. 갑니다...", "Yes, yes. I'm coming..."),
        ("아 네, 갑니다.", "Oh, yes. I'm coming."),
        ("예에... 갑니다...", "Yeees... I'm coming..."),
        ("갑니다, 가요...", "Coming, coming...")
    };
    readonly (string ko,string en)[] apologies =
    {
        ("죄, 죄송합니다...", "S-sorry..."),
        ("아, 아닙니다...", "Oh, never mind..."),
        ("...아무것도 아닙니다.", "...It's nothing.")
    };
    float rewardStarted;
    readonly GameObject overlay;
    readonly RectTransform card;
    readonly Button[] options = new Button[3];
    readonly Text[] captions = new Text[3];
    readonly Button background;
    readonly Button fieldChoice;
    readonly DialoguePlayback playback;
    readonly Color paper = new Color(.91f,.94f,.87f);
    readonly Color accent = new Color(.76f,.86f,.57f);
    readonly Color ink = new Color(.07f,.11f,.10f,.97f);
    public bool Modal => overlay.activeSelf;

    public void ShowHud(bool visible) { if(root) root.gameObject.SetActive(visible); }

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
        var rows = hud.gameObject.AddComponent<VerticalLayoutGroup>();
        rows.padding = new RectOffset(14,14,9,9);
        rows.spacing = 4;
        rows.childControlWidth = rows.childControlHeight = true;
        rows.childForceExpandWidth = true;
        rows.childForceExpandHeight = false;
        hud.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        objective = Label(hud,"Objective",21,paper,14,-9,462,35);
        totals = Label(hud,"Totals",16,accent,14,-46,462,26);
        feedback = Label(hud,"Notice",15,paper,14,-73,462,28);
        clock = Label(root,"Response time",30,accent,0,0,170,50);
        Place(clock.rectTransform,1,1,-20,-18,170,50,1,1);
        clock.alignment = TextAnchor.MiddleRight;
        fieldChoice = MakeButton(hud,"Field choice",out var fieldText);
        fieldChoice.gameObject.AddComponent<LayoutElement>().preferredHeight = 32;
        Write(fieldText,"민원 선택","Case options");
        fieldChoice.onClick.AddListener(()=>openChoice());
        fieldChoice.gameObject.SetActive(false);

        escortReply = Label(root,"Escort reply",24,Color.white,0,0,620,48);
        Place(escortReply.rectTransform,.5f,0,0,84,620,48,.5f,0);
        escortReply.alignment = TextAnchor.MiddleCenter;
        escortReply.gameObject.AddComponent<Outline>().effectColor = new Color(0,0,0,.85f);
        escortReply.gameObject.SetActive(false);

        var shade = Panel(root,"Modal",new Color(.015f,.027f,.026f,.73f));
        Stretch(shade);
        overlay = shade.gameObject;
        background = overlay.AddComponent<Button>();
        background.transition = Selectable.Transition.None;
        background.navigation = new Navigation { mode = Navigation.Mode.None };
        background.onClick.AddListener(()=>next());
        card = Panel(shade,"Panel",ink);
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
        coinReward = Label(hud,"Coin reward",19,new Color(1f,.85f,.24f),0,0,100,28);
        coinReward.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
        Place(coinReward.rectTransform,0,0,14,-4,100,28,0,1);
        coinReward.gameObject.SetActive(false);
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
    public void Notice(string ko,string en,bool highlight=false)
    {
        feedback.fontSize=highlight?18:15;
        feedback.color=highlight?new Color(1f,1f,.94f):paper;
        Write(feedback,ko,en);
    }

    public void ShowCoinReward(int amount)
    {
        coinReward.text="+"+amount;
        rewardStarted=Time.unscaledTime;
        coinReward.gameObject.SetActive(true);
        UpdateCoinReward();
    }

    public void ShowEscortReply() => ShowReply(escortReplies);
    public void ShowApology() => ShowReply(apologies);

    void ShowReply((string ko,string en)[] replies)
    {
        var reply=replies[UnityEngine.Random.Range(0,replies.Length)];
        Write(escortReply,reply.ko,reply.en);
        replyUntil=Time.unscaledTime+3f;
        escortReply.gameObject.SetActive(true);
    }

    public void UpdateTimedFeedback()
    {
        if(escortReply.gameObject.activeSelf && Time.unscaledTime>=replyUntil)
            escortReply.gameObject.SetActive(false);
        UpdateCoinReward();
    }

    void UpdateCoinReward()
    {
        if(!coinReward.gameObject.activeSelf) return;
        float age=Time.unscaledTime-rewardStarted;
        var color=coinReward.color;
        color.a=1f-Mathf.InverseLerp(.4f,1.8f,age);
        coinReward.color=color;
        if(age>=1.8f) coinReward.gameObject.SetActive(false);
    }
    public void Timer(string value) => clock.text=value;
    public void FieldChoice(bool visible) => fieldChoice.gameObject.SetActive(visible);
    public void SetOptionAvailable(int index, bool available) => options[index].interactable=available;
    public void PositionPage(bool dialogue)
    {
        if(dialogue) Place(card,.5f,0,0,38,640,252,.5f,0);
        else Place(card,.5f,.5f,0,-20,640,252,.5f,.5f);
    }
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
