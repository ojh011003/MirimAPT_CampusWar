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
    Font korean, serif;
    readonly Texture2D wash, seal;
    readonly RectTransform ledger;
    readonly RawImage backdrop;

    public static Font JournalFont(Font fallback)
    {
        var f=Font.CreateDynamicFontFromOSFont(new[]{"Batang","바탕","AppleMyungjo","Noto Serif CJK KR"},32);
        if(f && f.HasCharacter('림') && f.HasCharacter('챙'))return f;
        if(f)UnityEngine.Object.Destroy(f);
        return fallback;
    }

    // A feathered charcoal edge and a hand-cut 야간 seal. No external image or font files.
    public static Texture2D Print(bool stamp)
    {
        int w=stamp?156:480,h=stamp?84:148;
        var tex=new Texture2D(w,h,TextureFormat.RGBA32,false){name=stamp?"Night Seal":"Charcoal",wrapMode=TextureWrapMode.Clamp};
        var pixels=new Color32[w*h];
        var rng=new System.Random(810);
        for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            float u=(float)x/w,v=(float)y/h;
            float grain=(float)rng.NextDouble();
            if(stamp){
                float edge=Mathf.Min(Mathf.Min(x,w-1-x),Mathf.Min(y,h-1-y));
                float radius=Mathf.Sqrt((x-37)*(x-37)+(y-41)*(y-41));
                bool mark=edge>=3&&edge<=7 || radius>15&&radius<22 ||
                    (x>=64&&x<=69&&y>=14&&y<=68) || (x>=69&&x<=80&&(y>=50&&y<=55||y>=28&&y<=33)) ||
                    (x>=90&&x<=112&&y>=58&&y<=63) || (x>=107&&x<=112&&y>=38&&y<=63) ||
                    (x>=124&&x<=129&&y>=30&&y<=68) || (x>=129&&x<=141&&y>=47&&y<=52) ||
                    (x>=93&&x<=98&&y>=15&&y<=33) || (x>=93&&x<=131&&y>=15&&y<=20);
                pixels[y*w+x]=new Color32(243,123,95,(byte)(mark && grain>.055f ? 178+grain*77:0));
            }else{
                float grit=(Mathf.PerlinNoise(x*.043f,y*.15f)-.5f)*.12f+(grain-.5f)*.06f;
                float edge=Mathf.SmoothStep(0,1,Mathf.Min(v,1-v)*7+grit);
                float alpha=edge*Mathf.SmoothStep(0,1,(1-u+grit)*2.7f)*(.84f+grit);
                byte tone=(byte)(16+grain*9);
                pixels[y*w+x]=new Color32(tone,tone,(byte)(tone-2),(byte)(alpha*255));
            }
        }
        tex.SetPixels32(pixels);tex.Apply(false,true);
        return tex;
    }

    static void PrintAt(RectTransform parent,Texture image,float x,float y,float w,float h,float angle=0)
    {
        var t=Rect(parent,image.name);
        Place(t,0,1,x,y,w,h,0,1);
        var raw=t.gameObject.AddComponent<RawImage>();
        raw.texture=image;raw.raycastTarget=false;
        t.localEulerAngles=new Vector3(0,0,angle);
    }
    readonly Text objective, totals, feedback, clock, title, speech;
    readonly Text coinReward;
    readonly Text escortReply;
    readonly Text ghostCaption;
    readonly System.Collections.Generic.List<(string ko,string en,float until)> ghostLines = new();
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
    readonly Color paper = new Color(.98f,.95f,.88f);
    readonly Color accent = new Color(.86f,.79f,.65f);
    readonly Color ink = new Color(.069f,.066f,.06f,.94f);
    readonly DialoguePlayback playback;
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

        wash=Print(false);seal=Print(true);serif=JournalFont(korean);
        var hud=ledger=Rect(root,"Night log");
        Place(hud,0,1,0,-10,480,148,0,1);
        PrintAt(hud,wash,0,0,480,148);
        PrintAt(hud,seal,28,-28,41,22,4);
        backdrop=ledger.GetComponentInChildren<RawImage>();
        var heading=Label(hud,"Heading",15,accent,79,-24,310,25);
        Write(heading,"미림아파트 경비일지","MIRIM   NIGHT LOG");
        var rule=Panel(hud,"Rule",new Color(.87f,.82f,.72f,.36f));
        Place(rule,0,1,30,-55,314,1,0,1);
        rule.GetComponent<Image>().raycastTarget=false;
        objective=Label(hud,"Objective",21,paper,29,-58,384,35);
        totals=Label(hud,"Totals",15,paper,30,-93,390,24);
        feedback=Label(hud,"Notice",15,accent,30,-117,410,22);
        clock = Label(root,"Response time",30,accent,0,0,170,50);
        Place(clock.rectTransform,1,1,-20,-18,170,50,1,1);
        clock.alignment = TextAnchor.MiddleRight;
        fieldChoice = MakeButton(hud,"Field choice",out var fieldText);
        Place((RectTransform)fieldChoice.transform,0,0,30,-32,140,32,0,0);
        Write(fieldText,"민원 선택","Case options");
        fieldChoice.onClick.AddListener(()=>openChoice());
        fieldChoice.gameObject.SetActive(false);

        escortReply = Label(root,"Escort reply",24,Color.white,0,0,620,48);
        Place(escortReply.rectTransform,.5f,0,0,84,620,48,.5f,0);
        escortReply.alignment = TextAnchor.MiddleCenter;
        escortReply.gameObject.AddComponent<Outline>().effectColor = new Color(0,0,0,.85f);
        escortReply.gameObject.SetActive(false);

        ghostCaption=Label(root,"Ghost caption",24,new Color(1f,.2f,.2f),0,0,800,108);
        Place(ghostCaption.rectTransform,.5f,1,0,-118,800,108,.5f,1);
        ghostCaption.alignment=TextAnchor.UpperCenter;
        ghostCaption.gameObject.AddComponent<Outline>().effectColor=new Color(0,0,0,.9f);
        ghostCaption.gameObject.SetActive(false);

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
        PrintAt(card,seal,28,-28,44,24,4);
        title = Label(card,"Title",21,accent,84,-18,528,34);
        var divider=Panel(card,"Divider",new Color(.86f,.79f,.65f,.42f));
        Place(divider,0,1,28,-60,584,1,0,1);
        divider.GetComponent<Image>().raycastTarget=false;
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
        var rt=Panel(parent,name,new Color(.23f,.215f,.19f));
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
        if(objective.font==korean && serif)objective.font=serif;
        objective.fontSize=21;
        bool multiline=objective.preferredWidth>380;
        objective.fontSize=multiline?18:21;
        Place(objective.rectTransform,0,1,29,-58,384,multiline?54:35,0,1);
        Place(totals.rectTransform,0,1,30,multiline?-112:-93,390,24,0,1);
        Place(feedback.rectTransform,0,1,30,multiline?-136:-117,410,22,0,1);
        ledger.sizeDelta=new Vector2(480,multiline?172:148);
        backdrop.rectTransform.sizeDelta=ledger.sizeDelta;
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
        GuardCaption(reply.ko,reply.en);
    }

    public void GuardCaption(string ko,string en)
    {
        escortReply.transform.SetAsLastSibling();
        Write(escortReply,ko,en);
        replyUntil=Time.unscaledTime+3f;
        escortReply.gameObject.SetActive(true);
    }

    public void AddGhostCaption(string ko,string en)
    {
        ghostLines.Add((ko,en,Time.unscaledTime+2.5f));
        DrawGhostCaptions();
    }

    void DrawGhostCaptions()
    {
        ghostCaption.gameObject.SetActive(ghostLines.Count>0);
        Write(ghostCaption,string.Join("\n",ghostLines.ConvertAll(l=>l.ko)),
            string.Join("\n",ghostLines.ConvertAll(l=>l.en)));
    }

    public void UpdateTimedFeedback()
    {
        if(ghostLines.Count>0 && ghostLines.RemoveAll(l=>l.until<=Time.unscaledTime)>0) DrawGhostCaptions();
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
        if(title.font==korean && serif)title.font=serif;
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
        if(wash) UnityEngine.Object.Destroy(wash);
        if(seal) UnityEngine.Object.Destroy(seal);
        if(serif && serif!=korean) UnityEngine.Object.Destroy(serif);
        if(korean && korean!=bundled) UnityEngine.Object.Destroy(korean);
    }
}
