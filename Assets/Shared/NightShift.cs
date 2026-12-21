using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public sealed partial class NightShift : MonoBehaviour
{
    enum Page { Field, Intercom, Shop, Daily, Resident, Script, RequestChoice, Choice, Result, WaitCall, ParcelRequest, ParcelThanks, GuideTalk }
    private static NightShift active;
    public NightShiftState State { get; } = new NightShiftState();
    public string DeliveryGoal { get; set; } = "할머니를 따라가세요. 택배를 전달 지점에 놓으세요.";
    private ShiftCanvas ui;
    private Page page;
    private int line;
    private int transitionFrame = -1;
    private MachineRoomScare scare;
    public bool InScare => scare != null;
    private float noticeUntil;
    private bool restarting;
    private bool continued;
    private ShiftEscort escort;
    public ResidentRoutine Grandmother => escort ? escort.Grandmother : null;
    public bool CanInspectKey => page==Page.Field && caseWalking && !continued && escort && escort.CanInspectKey;
    public void InspectKey() { if(CanInspectKey) escort.InspectKey(); }
    bool InCase => State.Stage==ShiftStage.FindCarKey;
    private bool requestedParcel;
    private AudioSource bell;
    private bool ExpectingVisitor => State.Stage == ShiftStage.MeetGrandmother || State.Stage == ShiftStage.MeetResident;

    public void SetOfficeBell(Transform intercom)
    {
        if (bell) return;
        bell = intercom.gameObject.AddComponent<AudioSource>();
        bell.playOnAwake = false;
        bell.clip = Resources.Load<AudioClip>("OfficeCallBell");
        bell.loop = true;
        bell.spatialBlend = 1f;
        bell.dopplerLevel = 0f;
        bell.minDistance = 1f;
        bell.maxDistance = 10f;
        bell.rolloffMode = AudioRolloffMode.Linear;
    }

    public void ReadVisitorKeys(Keyboard keys)
    {
        if (inOpening || page != Page.Field || ui == null || transitionFrame == Time.frameCount) return;
        Mission visitor;
        if (keys.digit9Key.wasPressedThisFrame || keys.numpad9Key.wasPressedThisFrame) visitor = Mission.Parcel;
        else if (keys.digit0Key.wasPressedThisFrame || keys.numpad0Key.wasPressedThisFrame) visitor = Mission.Resident;
        else return;
        if (!State.CallVisitor(visitor)) return;
        GameSignals.Play(Cue.Spawn, visitor);
        RefreshHud();
    }

    bool CanCallMan(Transform eye) =>
        (State.Stage==ShiftStage.AwaitIntercom || State.Stage==ShiftStage.AwaitResidentIntercom) && escort.AimingAtMan(eye);
    private bool heardWaiting;
    private bool awaitingResident;
    private string dailyLine;
    private bool parkingPrompt;
    readonly (string ko,string en)[] grandmotherRemarks =
    {
        ("이러다가 날 새겠어.", "At this rate it'll be morning."),
        ("응? 자네는 시간이 많은감?", "Hm? Have you got time to spare?"),
        ("빨리빨리좀 가지.", "Let's hurry up.")
    };
    readonly (string ko,string en)[] manRemarks =
    {
        ("아 좀 갑시다.", "Come on, let's go."),
        ("왜요?", "Yes?"),
        ("뭐요?", "What?")
    };
    private bool IsDialogue => page==Page.Intercom || page==Page.Daily || page==Page.Resident || page==Page.Script || page==Page.WaitCall || page==Page.ParcelRequest || page==Page.ParcelThanks || page==Page.GuideTalk;

    public bool CanGreet(Transform eye) => page==Page.Field && !inOpening && !InScare && State.Stage!=ShiftStage.Result && escort &&
        (InCase ? escort.AimingAtMan(eye) : (CanCallMan(eye) || (ExpectingVisitor && escort.AimingAtReception(eye)) || escort.AimingAtGuide(eye) || escort.AimingAtGrandmother(eye)));

    public void Greet(Transform eye)
    {
        if (!CanGreet(eye) || transitionFrame==Time.frameCount) return;
        if(CanCallMan(eye) && State.CallVisitor(Mission.Resident))
        {
            GameSignals.Play(Cue.Spawn,Mission.Resident);
            RefreshHud();
            return;
        }
        if (ExpectingVisitor && escort.AimingAtReception(eye))
        {
            if (State.Apply(ActionId.AcceptRequest) != ShiftReply.Accepted) return;
            if (bell) bell.Stop();
            if (State.CurrentMission == Mission.Parcel) ShowParcelRequest();
            else Show(Page.Resident);
            return;
        }
        if(InCase)
        {
            if(!caseWalking) BeginRequest();
            else TalkOnRoute();
            return;
        }
        if(escort.AimingAtGuide(eye)) { Show(Page.GuideTalk); return; }
        dailyLine=escort.Grandmother.Talk();
        if (dailyLine!=null) Show(Page.Daily);
    }

    private bool inOpening, resumeEscort, resumeRoutine;
    public bool CanOpen => page == Page.Field && !InScare && !restarting && transitionFrame != Time.frameCount;
    public void SetOpening(bool value)
    {
        if (value == inOpening) return;
        inOpening = value;
        if (value)
        {
            resumeEscort = escort && escort.enabled;
            resumeRoutine = Grandmother && Grandmother.enabled;
        }
        if (value && bell) bell.Stop();
        if (resumeEscort && escort) escort.enabled = !value;
        if (resumeRoutine && Grandmother) Grandmother.enabled = !value;
        ui?.ShowHud(!value);
    }

    private void OnEnable()
    {
        if (active && active != this) { enabled=false; return; }
        active=this;
        GameSignals.OnAction+=Handle;
    }
    private void Start()
    {
        if(!TryGetComponent(out escort)) escort=gameObject.AddComponent<ShiftEscort>();
        if (!bell)
        {
            foreach (var station in FindObjectsByType<MirimAPT.World.WorldInteraction>())
                if (station.gameObject.scene == gameObject.scene && station.action == ActionId.Intercom)
                {
                    SetOfficeBell(station.transform);
                    break;
                }
        }
        ui=new ShiftCanvas(transform,Select,Advance,OpenChoice);
        ui.ShowHud(!inOpening);
        RefreshHud();
    }
    private void OnDisable()
    {
        GameSignals.OnAction-=Handle;
        if (active!=this) return;
        EndScare();
        if (bell) bell.Stop();
        if (page!=Page.Field) GameSignals.LockInput(false);
        if(ui!=null) ui.Close();
        page=Page.Field;
        active=null;
    }
    private void OnDestroy() => ui?.Destroy();

    private void Show(Page next)
    {
        if(page==Page.Daily && next!=Page.Daily) escort.Grandmother.EndTalk();
        bool locked=page!=Page.Field;
        page=next;
        transitionFrame=Time.frameCount;
        line=0;
        if(locked!=(page!=Page.Field)) GameSignals.LockInput(!locked);
        if(page==Page.Field) ui.Close();
        else DrawPage();
        RefreshHud();
    }

    private void Handle(ActionId action)
    {
        if(action==ActionId.AtMachineDoor) return;
        if(inOpening || ui==null || page!=Page.Field || State.Stage==ShiftStage.Result) return;
        if(InScare)
        {
            if(action==ActionId.Revealed) ShowCaption(CaseLine.Reveal);
            if(action==ActionId.UseCharm && !PauseMenu.IsPaused) scare.React();
            return;
        }
        if(action==ActionId.KeySeen)
        {
            if(State.Apply(action)==ShiftReply.Accepted) ShowCaption(CaseLine.Key);
            return;
        }
        if(awaitingResident || action == ActionId.AcceptRequest) return;
        if(action==ActionId.Deliver && State.Stage==ShiftStage.DeliverParcel && !escort.AtDelivery)
        {
            Notify("할머니와 함께 전달 지점에 도착하세요.","Follow Grandmother to the delivery point.");
            return;
        }
        if(action==ActionId.PickupParcel && State.Stage==ShiftStage.CollectParcel && !escort.Grandmother.AtReception)
        {
            Notify("할머니가 경비실 입구로 오고 있습니다.","Grandmother is on her way to the guard office.");
            return;
        }
        if(action==ActionId.PickupParcel && State.Stage==ShiftStage.CollectParcel && !requestedParcel)
        {
            ShowParcelRequest();
            return;
        }
        if(action==ActionId.EnterMachineRoom && continued && escort.PlayerInside && State.Stage==ShiftStage.FindCarKey)
        {
            RefreshHud();
            return;
        }
        if(Time.frameCount==transitionFrame) return;
        if(action==ActionId.Intercom && (State.Stage==ShiftStage.AwaitIntercom || State.Stage==ShiftStage.AwaitResidentIntercom))
        { Show(Page.Intercom); return; }
        if(action==ActionId.Shop && State.CurrentMission==Mission.Parcel) { Show(Page.Shop); return; }
        if(action==ActionId.CheckDoor && State.Stage==ShiftStage.CheckResidentDoor && !escort.ResidentNearby)
        {
            Notify("동행 주민이 도착하면 다시 확인하세요.","Wait for the resident, then check again.");
            return;
        }
        Apply(action);
    }

    private void Apply(ActionId action)
    {
        Mission previous=State.CurrentMission;
        ShiftReply reply=State.Apply(action);
        if(reply!=ShiftReply.Accepted)
        {
            if(reply==ShiftReply.InsufficientCoins) Notify("100코인이 필요합니다.","You need 100 coins.");
            else if(reply==ShiftReply.NoCharm) ShowCaption(CaseLine.Empty);
            else Notify("현재 목표를 먼저 진행하세요.","Complete the current objective first.");
            if(page==Page.Shop) DrawPage();
            return;
        }
        ui.Notice("","");
        if(action==ActionId.Intercom || action==ActionId.DeskPurchase)
        {
            awaitingResident=State.CurrentMission==Mission.Resident;
            GameSignals.Play(Cue.Spawn,State.CurrentMission);
        }
        if(action==ActionId.PickupParcel) GameSignals.Play(Cue.Follow,Mission.Parcel);
        if(action==ActionId.Deliver) GameSignals.Play(Cue.Dismiss,Mission.Parcel);
        if(action==ActionId.UseCharm)
            GameSignals.Play(previous==Mission.Resident?Cue.Wrong:Cue.Exorcised,previous);
        if(previous!=State.CurrentMission)
        {
            if(State.CurrentMission==Mission.CarKey) GameSignals.Play(Cue.Spawn,Mission.CarKey);
            Show(Page.Field);
            if(InCase) ShowCaption(action==ActionId.UseCharm ? CaseLine.Mistake : CaseLine.Done);
        }
        else if(action==ActionId.Deliver)
        {
            Show(Page.ParcelThanks);
            ui.ShowCoinReward(NightShiftState.Reward);
        }
        else if(State.Stage==ShiftStage.Result)
        {
            StartCoroutine(EndWithCaptions(CaseLine.Early));
        }
        else Show(Page.Field);
    }

    private void ShowParcelRequest()
    {
        requestedParcel=true;
        Show(Page.ParcelRequest);
    }

    private void Notify(string ko,string en,bool highlight=false)
    {
        ui.Notice(ko,en,highlight);
        noticeUntil=Time.unscaledTime+2f;
    }
    private void OpenChoice()
    {
        if (PauseMenu.BlocksInput) return;
        if(page==Page.Field && !continued && escort.PlayerAtDoor && State.Stage==ShiftStage.FindCarKey && !InScare)
            Speak(OpenDoorChoice,CaseLine.Door);
    }
    private void Advance()
    {
        if (PauseMenu.BlocksInput) return;
        if(Time.frameCount==transitionFrame) return;
        if(IsDialogue && ui.Skip()) { transitionFrame=Time.frameCount; return; }
        if(page==Page.Script) { AdvanceScript(); return; }
        if(page==Page.Choice && doorPrompt<2)
        {
            var text=CaseSpeech.Get(doorPrompt++==0 ? CaseLine.Doubt : CaseLine.Hurry);
            choiceKo=text.Korean;
            choiceEn=text.English;
            transitionFrame=Time.frameCount;
            DrawPage();
            return;
        }
        if(page==Page.GuideTalk)
        {
            Show(Page.Field);
            ui.ShowApology();
            return;
        }
        if(page==Page.WaitCall)
        {
            Show(Page.Field);
            ui.ShowEscortReply();
            return;
        }
        if(page==Page.ParcelThanks) { ReturnToField(); ShowCaption(CaseLine.Done); return; }
        if(page==Page.Daily || page==Page.ParcelRequest) { Show(Page.Field); return; }
        if(page==Page.Intercom) { Apply(ActionId.Intercom); return; }
        if(page!=Page.Resident) return;
        if(line==0) { line=1; transitionFrame=Time.frameCount; DrawPage(); }
        else
        {
            Show(Page.Field);
            GameSignals.Play(Cue.Follow,State.CurrentMission);
        }
    }
    private void Select(int index)
    {
        if (PauseMenu.BlocksInput) return;
        if(Time.frameCount==transitionFrame || restarting) return;
        if(IsDialogue)
        {
            if(index==0) Advance();
            return;
        }
        transitionFrame=Time.frameCount;
        switch(page)
        {
            case Page.RequestChoice:
                if(index==0) Speak(StartCaseWalk,CaseLine.Yes,CaseLine.StartWalk);
                else if(index==1) { Speak(ReturnToField,CaseLine.No); }
                break;
            case Page.Shop:
                if(index==0) Apply(ActionId.Shop);
                else if(index==1) Show(Page.Field);
                break;
            case Page.Choice:
                if(index==0)
                {
                    if(!escort.PlayerAtDoor) { Show(Page.Field); return; }
                    bool openDoor=!continued;
                    continued=true;
                    Show(Page.Field);
                    if(openDoor) GameSignals.Play(Cue.OpenDoor,Mission.CarKey);
                }
                else if(index==1) EndShift();
                else if(index==2) { if(State.Charms>0) Apply(ActionId.UseCharm); else ShowCaption(CaseLine.Empty); }
                break;
            case Page.Result:
                if(index==0) Restart();
                break;
        }
    }

    public bool CanEndFromPause => page == Page.Field && !inOpening && !InScare && State.Stage == ShiftStage.FindCarKey;
    public void EndShift()
    {
        if (inOpening || InScare || !State.EndCarKey(true)) return;
        GameSignals.Play(Cue.Stop, Mission.CarKey);
        StartCoroutine(EndWithCaptions(CaseLine.Stop));
    }

    private void Finish()
    {
        EndScare();
        Show(Page.Result);
    }

    internal void BeginScare(Transform actor, Transform mount, System.Func<Animator> reveal)
    {
        scare = new MachineRoomScare(State,ui,GetComponentInChildren<Camera>(),actor,mount,reveal,ShowCaption);
    }
    private void EndScare()
    {
        scare?.Dispose();
        scare=null;
    }
    private void LateUpdate()
    {
        if (!InScare || PauseMenu.IsPaused || !scare.Animate()) return;
        EndScare();
        GameSignals.Play(State.Alive ? Cue.Exorcised : Cue.Death, Mission.CarKey);
        if(State.Alive) StartCoroutine(EndWithCaptions(CaseLine.Survived));
        else Finish();
    }
    private void Restart()
    {
        restarting=true;
        string path=gameObject.scene.path;
#if UNITY_EDITOR
        if (!Application.CanStreamedLevelBeLoaded(path))
        {
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(path,
                new LoadSceneParameters(LoadSceneMode.Single));
            return;
        }
#endif
        SceneManager.LoadScene(path);
    }

    // Both controllers route Escape here. A modal shop owns it before the pause menu.
    public void Escape()
    {
        if (!PauseMenu.IsPaused && page == Page.Shop) Show(Page.Field);
        else PauseMenu.Toggle();
    }

    private void Update()
    {
        if(inOpening || ui==null) return;
        if (!InScare && PauseMenu.BlocksInput) return;
        ui.UpdateTimedFeedback();
        if(InScare)
        {
            scare.ReadInput(Keyboard.current);
            return;
        }
        if (ExpectingVisitor && escort.AtReception && bell && !bell.isPlaying) bell.Play();
        UpdateCase();
        if(page==Page.Field && State.Stage==ShiftStage.CollectParcel && !requestedParcel && escort.Grandmother.AtReception)
            ShowParcelRequest();
        ui.Tick(Time.deltaTime);
        if(page==Page.Daily && !escort.Grandmother.Talking) Show(Page.Field);
        if(parkingPrompt!=escort.InParking) { parkingPrompt=escort.InParking; RefreshHud(); }
        if(awaitingResident && page==Page.Field && escort.AtSecondResident)
        {
            awaitingResident=false;
            Show(Page.Resident);
        }
        if(!escort.WaitingForPlayer) heardWaiting=false;
        else if(!heardWaiting && page==Page.Field && !InCase && State.Stage!=ShiftStage.Result)
        {
            heardWaiting=true;
            Show(Page.WaitCall);
        }
        if(noticeUntil>0 && Time.unscaledTime>=noticeUntil) { ui.Notice("",""); noticeUntil=0; }
        ui.FieldChoice(page==Page.Field && !continued && escort.PlayerAtDoor && Cursor.visible);
        if(page==Page.Field || Time.frameCount==transitionFrame) return;
        var keys=Keyboard.current;
        if(keys==null) return;
        if(page==Page.Choice && keys.eKey.wasPressedThisFrame) { Advance(); return; }
        if(IsDialogue)
        {
            if(keys.eKey.wasPressedThisFrame) Advance();
            return;
        }
        if(keys.digit1Key.wasPressedThisFrame || keys.numpad1Key.wasPressedThisFrame) Select(0);
        else if(keys.digit2Key.wasPressedThisFrame || keys.numpad2Key.wasPressedThisFrame) Select(1);
        else if(keys.digit3Key.wasPressedThisFrame || keys.numpad3Key.wasPressedThisFrame) Select(2);
    }

    private (string,string) Stats() =>
        ($"코인 {State.Coins}    부적 {State.Charms}    완료 {State.Completed}    오판 {State.Mistakes}    퇴마 {State.Exorcisms}    {(State.Alive?"생존":"사망")}",
         $"Coins {State.Coins}   Charms {State.Charms}   Done {State.Completed}   Errors {State.Mistakes}   Banished {State.Exorcisms}   {(State.Alive?"Alive":"Dead")}");

    private void RefreshHud()
    {
        (string ko,string en) goal=State.Stage switch
        {
            ShiftStage.AwaitIntercom => ("일지를 확인하세요","Answer the intercom or call [9] Grandmother / [0] Man."),
            ShiftStage.CollectParcel => ("할머니가 도착하면 경비실에서 택배를 수령하세요.","When Grandmother arrives, pick up her parcel at the guard office."),
            ShiftStage.DeliverParcel => (DeliveryGoal,DeliveryGoal.Contains("102")?"Follow Grandmother to Building 102, Unit 102 and deliver the parcel.":"Follow Grandmother and deliver the parcel."),
            ShiftStage.MeetGrandmother or ShiftStage.MeetResident => ("경비실 앞에서 주민과 대화하세요. [E]","Talk to the visitor outside the guard office. [E]"),
            ShiftStage.BuyCharm => ("경비실 책상에서 부적을 구매하세요.","Buy a charm at the guard desk."),
            ShiftStage.AwaitResidentIntercom => ("인터폰으로 아저씨의 전화를 받거나 [0]으로 호출하세요.","Answer the man's intercom call or press [0] to call him."),
            ShiftStage.CheckResidentDoor when awaitingResident => ("경비실 앞으로 오는 아저씨를 만나세요.","Meet the man outside the guard office."),
            ShiftStage.CheckResidentDoor => ("아저씨와 함께 분리수거장 문을 확인하세요.","Check the recycling door with the man."),
            ShiftStage.FindCarKey when !caseWalking => ("아저씨를 보고 [E] 차 키 민원 접수","Face the man and press [E] to hear his request."),
            ShiftStage.FindCarKey when continued => ("기계실 안에서 아저씨에게 말을 거세요. [E]","Talk to the man inside the machine room. [E]"),
            ShiftStage.FindCarKey when !headingToDoor && !parkingPrompt => ("아저씨를 따라 주차장으로 가세요.","Follow the man to his car."),
            ShiftStage.FindCarKey when parkingPrompt => ("차 주변을 살펴보고 아저씨에게 말을 거세요. [E]","Inspect the car, then speak to the man. [E]"),
            ShiftStage.FindCarKey => (continued?"기계실 안으로 들어가세요.":"주민을 따라 지하 기계실로 가세요.",continued?"Enter the machine room.":"Follow the resident to the basement machine room."),
            _ => ("근무 결과","Shift report")
        };
        var (stats,enStats)=Stats();
        ui.Hud(goal.ko,goal.en,stats,enStats);
    }

    private void DrawPage()
    {
        ui.PositionPage(IsDialogue);
        var next=("다음 · E","Next / E");
        switch(page)
        {
            case Page.ParcelRequest:
                ui.Page("할머니","Grandmother","거기. 그 택배좀 내 집까지 들고 와 줘.","You there. Bring that parcel to my place, would you?",next);
                break;
            case Page.ParcelThanks:
                ui.Page("할머니","Grandmother","고마워, 경비 양반.","Thank you, officer.",next);
                break;
            case Page.GuideTalk:
                var remarks=escort.GuideIsGrandmother ? grandmotherRemarks : manRemarks;
                var remark=remarks[Random.Range(0,remarks.Length)];
                ui.Page(escort.GuideIsGrandmother?"할머니":"아저씨",escort.GuideIsGrandmother?"Grandmother":"Man",
                    remark.ko,remark.en,("닫기 · E","Close / E"));
                break;
            case Page.WaitCall:
                bool grandmother=State.CurrentMission==Mission.Parcel;
                ui.Dialogue(grandmother?"할머니":"아저씨",grandmother?"Grandmother":"Man",
                    grandmother?"경비 양반, 왜 안 와?":"안 오세요?",
                    grandmother?"Officer, why aren't you coming?":"Are you coming?",("닫기 · E","Close / E"));
                break;
            case Page.Daily:
                string translation=dailyLine switch
                {
                    "경비 양반, 오늘도 고생이 많네." => "Working hard again tonight, officer?",
                    "밤에는 바람이 좀 차네." => "The wind gets chilly at night.",
                    "나이 먹으니까 잠도 잘 안 와." => "Sleep doesn't come easily at my age.",
                    "따뜻하게 입고 다녀." => "Make sure you dress warmly.",
                    "나는 조금 걷다가 들어가려고." => "I'll walk a little before heading in.",
                    _ => dailyLine
                };
                ui.Dialogue("할머니","Grandmother",dailyLine,translation,("닫기 · E","Close / E"));
                break;
            case Page.Intercom:
                if(State.Stage==ShiftStage.AwaitResidentIntercom)
                {
                    ui.Dialogue("아저씨 · 인터폰","Man / Intercom","경비실이죠? 지금 경비실 앞으로 갈게요. 같이 좀 가 주세요.",
                        "Guard office? I'll meet you out front. Could you come with me?",next);
                    break;
                }
                ui.Dialogue("할머니 · 택배 민원","Grandmother / Parcel","경비 양반, 나야. 전달을 부탁할 택배가 하나 있어. 지금 경비실로 갈게.","Officer, it's me. I have a parcel for you to deliver. I'll meet you at the guard office.",next);
                break;
            case Page.Shop:
                bool afford=State.Coins>=NightShiftState.CharmPrice;
                ui.Page("경비실 상점","Guard desk",$"부적 한 장 · 100코인\n잔액 {State.Coins}코인"+(afford?"":" · 잔액 부족"),
                    $"One charm: 100 coins\nBalance: {State.Coins}"+(afford?"":" (insufficient)"),("1   구매","1   Buy"),("2   닫기","2   Close"));
                break;
            case Page.Resident:
                ui.Dialogue("아저씨 · 분리수거장","Man / Recycling",line==0?"문이요? 글쎄요, 어디였더라…":"아, 분리수거장 문이요. 닫혔는지 같이 봐 주세요.",
                    line==0?"The door? Well, let me think...":"Ah, the recycling door. Could you check whether it is shut?",next);
                break;
            case Page.Script:
                DrawScriptLine();
                break;
            case Page.RequestChoice:
                ui.Page("차 키 분실 민원","Lost car key","차 키를 함께 찾아볼까요?","Help him find the key?",("1   수락","1   Accept"),("2   거절","2   Decline"));
                break;
            case Page.Choice:
                ui.Page("기계실 앞","Machine room",choiceKo+(doorPrompt<2?"  [E] 더 묻기":""),choiceEn+(doorPrompt<2?"  [E] Ask more":""),
                    ("1   계속","1   Continue"),("2   업무 중단","2   End shift"),
                    State.Charms>0?("3   퇴마","3   Use charm"):("부적 없음","No charm"));
                break;
            case Page.Result:
                var (ko,en)=Stats();
                ui.Page("야간 근무 결과","Night shift report",
                    (State.Exorcisms>0?"퇴마 성공":State.Alive?"업무 중단":"퇴마 실패")+"\n"+ko,
                    (State.Exorcisms>0?"Ghost banished":State.Alive?"Shift ended":"Exorcism failed")+"\n"+en,
                    ("다시 시작","Restart"));
                break;
        }
    }
}
