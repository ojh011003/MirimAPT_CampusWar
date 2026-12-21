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
    private float noticeUntil;
    private bool restarting;
    private ShiftEscort escort;
    public ResidentRoutine Grandmother => escort ? escort.Grandmother : null;
    public bool CanInspectKey => page==Page.Field && caseWalking && !continued && escort && escort.CanInspectKey;
    public void InspectKey() { if(CanInspectKey) escort.InspectKey(); }
    bool InCase => State.Stage==ShiftStage.FindCarKey;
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
    private string dailyLine;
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
        if (escort) escort.RevealRequested += BeginScare;
    }
    private void Start()
    {
        if(!TryGetComponent(out escort)) escort=gameObject.AddComponent<ShiftEscort>();
        escort.RevealRequested -= BeginScare;
        escort.RevealRequested += BeginScare;
        if (!bell)
        {
            foreach (var station in FindObjectsByType<MirimAPT.World.WorldInteraction>())
                if (station.gameObject.scene == gameObject.scene && station.action == ActionId.Intercom)
                {
                    SetOfficeBell(station.transform);
                    break;
                }
        }
        RegisterMissions();
        ui=new ShiftCanvas(transform,Select,Advance,OpenChoice);
        ui.ShowHud(!inOpening);
        RefreshHud();
    }
    private void OnDisable()
    {
        GameSignals.OnAction-=Handle;
        if (escort) escort.RevealRequested -= BeginScare;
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
        if (HandleKeyClue(action)) return;
        if(awaitingResident || action == ActionId.AcceptRequest) return;
        if (ActiveFlow.BeforeInput?.Invoke(action) == true) return;
        if(Time.frameCount==transitionFrame) return;
        if(action==ActionId.Intercom && (State.Stage==ShiftStage.AwaitIntercom || State.Stage==ShiftStage.AwaitResidentIntercom))
        { Show(Page.Intercom); return; }
        if (ActiveFlow.HandleInput?.Invoke(action) == true) return;
        Apply(action);
    }

    private void Apply(ActionId action)
    {
        var previous = ActiveFlow;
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
        previous.Accepted(action);
    }

    private void Notify(string ko,string en,bool highlight=false)
    {
        ui.Notice(ko,en,highlight);
        noticeUntil=Time.unscaledTime+2f;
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
                SelectRequest(index);
                break;
            case Page.Shop:
                if(index==0) Apply(ActionId.Shop);
                else if(index==1) Show(Page.Field);
                break;
            case Page.Choice:
                SelectDoor(index);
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
        ActiveFlow.BeforeDialogue?.Invoke();
        ui.Tick(Time.deltaTime);
        if(page==Page.Daily && !escort.Grandmother.Talking) Show(Page.Field);
        ActiveFlow.AfterDialogue?.Invoke();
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
}
