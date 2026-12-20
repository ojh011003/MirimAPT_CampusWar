using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public sealed class NightShift : MonoBehaviour
{
    enum Page { Field, Intercom, Shop, Resident, Ghost, Choice, Result }
    private static NightShift active;
    public NightShiftState State { get; } = new NightShiftState();
    public string DeliveryGoal { get; set; } = "택배를 전달 지점에 놓으세요.";
    private ShiftCanvas ui;
    private Page page;
    private int line;
    private int transitionFrame = -1;
    private double deadline = -1;
    private float noticeUntil;
    private bool restarting;
    private bool continued;

    private bool inOpening;
    public bool CanOpen => page == Page.Field && deadline < 0 && !restarting && transitionFrame != Time.frameCount;
    public void SetOpening(bool value)
    {
        inOpening = value;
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
        ui=new ShiftCanvas(transform,Select,Advance,OpenChoice);
        ui.ShowHud(!inOpening);
        RefreshHud();
    }
    private void OnDisable()
    {
        GameSignals.OnAction-=Handle;
        if (active!=this) return;
        if (page!=Page.Field) GameSignals.LockInput(false);
        if(ui!=null) ui.Close();
        page=Page.Field;
        active=null;
    }
    private void OnDestroy() => ui?.Destroy();

    private void Show(Page next)
    {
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
        if(inOpening || ui==null || page!=Page.Field) return;
        if(Expired()) return;
        if(action==ActionId.Revealed && State.Stage==ShiftStage.FindCarKey && deadline<0)
        {
            deadline=Time.unscaledTimeAsDouble+8;
            return;
        }
        if(Time.frameCount==transitionFrame) return;
        if(action==ActionId.Intercom && State.Stage==ShiftStage.AwaitIntercom) { Show(Page.Intercom); return; }
        if(action==ActionId.Shop && State.CurrentMission==Mission.Parcel) { Show(Page.Shop); return; }
        if(action==ActionId.AtMachineDoor) { if(!continued) OpenChoice(); return; }
        Apply(action);
    }

    private void Apply(ActionId action)
    {
        Mission previous=State.CurrentMission;
        ShiftReply reply=State.Apply(action);
        if(reply!=ShiftReply.Accepted)
        {
            if(reply==ShiftReply.InsufficientCoins) Notify("100코인이 필요합니다.","You need 100 coins.");
            else if(reply==ShiftReply.NoCharm) Notify("남은 부적이 없습니다.","No charm remaining.");
            else Notify("현재 목표를 먼저 진행하세요.","Complete the current objective first.");
            if(page==Page.Shop) DrawPage();
            return;
        }
        ui.Notice("","");
        if(action==ActionId.UseCharm)
            GameSignals.Play(previous==Mission.Resident?Cue.Wrong:Cue.Exorcised,previous);
        if(previous!=State.CurrentMission)
        {
            GameSignals.Play(Cue.Spawn,State.CurrentMission);
            Show(State.CurrentMission==Mission.Resident?Page.Resident:Page.Ghost);
        }
        else if(State.Stage==ShiftStage.Result) Finish();
        else Show(Page.Field);
    }

    private void Notify(string ko,string en)
    {
        ui.Notice(ko,en);
        noticeUntil=Time.unscaledTime+2f;
    }
    private void OpenChoice()
    {
        if(page==Page.Field && State.Stage==ShiftStage.FindCarKey && deadline<0)
            Show(Page.Choice);
    }
    private void Advance()
    {
        if(Time.frameCount==transitionFrame) return;
        if(page==Page.Intercom) { Apply(ActionId.Intercom); return; }
        if(page!=Page.Resident && page!=Page.Ghost) return;
        if(line==0) { line=1; transitionFrame=Time.frameCount; DrawPage(); }
        else Show(Page.Field);
    }
    private void Select(int index)
    {
        if(Time.frameCount==transitionFrame || restarting) return;
        if(page==Page.Intercom || page==Page.Resident || page==Page.Ghost)
        {
            if(index==0) Advance();
            return;
        }
        transitionFrame=Time.frameCount;
        switch(page)
        {
            case Page.Shop:
                if(index==0) Apply(ActionId.Shop);
                else if(index==1) Show(Page.Field);
                break;
            case Page.Choice:
                if(index==0)
                {
                    bool openDoor=!continued;
                    continued=true;
                    Show(Page.Field);
                    if(openDoor) GameSignals.Play(Cue.OpenDoor,Mission.CarKey);
                }
                else if(index==1 && State.EndCarKey(true))
                {
                    GameSignals.Play(Cue.Stop,Mission.CarKey);
                    Finish();
                }
                else if(index==2 && State.Charms>0) Apply(ActionId.UseCharm);
                break;
            case Page.Result:
                if(index==0) Restart();
                break;
        }
    }

    private void Finish()
    {
        deadline=-1;
        ui.Timer("");
        Show(Page.Result);
    }
    private bool Expired()
    {
        if(deadline<0 || Time.unscaledTimeAsDouble<deadline) return false;
        if(State.EndCarKey(false)) { GameSignals.Play(Cue.Death,Mission.CarKey); Finish(); }
        return true;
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

    private void Update()
    {
        if(inOpening || ui==null || Expired()) return;
        if(deadline>=0)
            ui.Timer(Mathf.Max(0,(float)(deadline-Time.unscaledTimeAsDouble)).ToString("0.0")+" s");
        if(noticeUntil>0 && Time.unscaledTime>=noticeUntil) { ui.Notice("",""); noticeUntil=0; }
        ui.FieldChoice(page==Page.Field && State.Stage==ShiftStage.FindCarKey && deadline<0 && Cursor.visible);
        if(page==Page.Field || Time.frameCount==transitionFrame) return;
        var keys=Keyboard.current;
        if(keys==null) return;
        if(page==Page.Intercom || page==Page.Resident || page==Page.Ghost)
        {
            if(keys.eKey.wasPressedThisFrame) Advance();
            return;
        }
        if(keys.digit1Key.wasPressedThisFrame || keys.numpad1Key.wasPressedThisFrame) Select(0);
        else if(keys.digit2Key.wasPressedThisFrame || keys.numpad2Key.wasPressedThisFrame) Select(1);
        else if(keys.digit3Key.wasPressedThisFrame || keys.numpad3Key.wasPressedThisFrame) Select(2);
        else if(page==Page.Shop && keys.escapeKey.wasPressedThisFrame) Show(Page.Field);
    }

    private (string,string) Stats() =>
        ($"코인 {State.Coins}    부적 {State.Charms}    완료 {State.Completed}    오판 {State.Mistakes}    퇴마 {State.Exorcisms}    {(State.Alive?"생존":"사망")}",
         $"Coins {State.Coins}   Charms {State.Charms}   Done {State.Completed}   Errors {State.Mistakes}   Banished {State.Exorcisms}   {(State.Alive?"Alive":"Dead")}");

    private void RefreshHud()
    {
        (string ko,string en) goal=State.Stage switch
        {
            ShiftStage.AwaitIntercom => ("경비실 인터폰에 응답하세요.","Answer the guard office intercom."),
            ShiftStage.CollectParcel => ("경비실에서 택배를 수령하세요.","Pick up the parcel at the guard office."),
            ShiftStage.DeliverParcel => (DeliveryGoal,DeliveryGoal.Contains("102")?"Deliver to Building 102, Unit 102.":"Take the parcel to the delivery point."),
            ShiftStage.BuyCharm => ("경비실 책상에서 부적을 구매하세요.","Buy a charm at the guard desk."),
            ShiftStage.CheckResidentDoor => ("분리수거장을 확인하세요.","Check the recycling area."),
            ShiftStage.FindCarKey => (continued?"기계실 안으로 들어가세요.":"차 키 민원 · R 부적 / Esc 민원 선택",continued?"Enter the machine room.":"Missing key: R for charm / Esc for options"),
            _ => ("근무 결과","Shift report")
        };
        var (stats,enStats)=Stats();
        ui.Hud(goal.ko,goal.en,stats,enStats);
    }

    private void DrawPage()
    {
        var next=("다음 · E","Next / E");
        switch(page)
        {
            case Page.Intercom:
                ui.Page("경비실 인터폰","Intercom","경비실이죠? 택배 하나 맡겼어요. 전달 부탁드릴게요.","Guard office? I left a parcel with you. Could you deliver it?",next);
                break;
            case Page.Shop:
                bool afford=State.Coins>=NightShiftState.CharmPrice;
                ui.Page("경비실 상점","Guard desk",$"부적 한 장 · 100코인\n잔액 {State.Coins}코인"+(afford?"":" · 잔액 부족"),
                    $"One charm: 100 coins\nBalance: {State.Coins}"+(afford?"":" (insufficient)"),("1   구매","1   Buy"),("2   닫기","2   Close"));
                break;
            case Page.Resident:
                ui.Page("주민 · 분리수거장","Resident / Recycling",line==0?"문이요? 글쎄요, 어디였더라…":"아, 분리수거장 문이요. 닫혔는지 같이 봐 주세요.",
                    line==0?"The door? Well, let me think...":"Ah, the recycling door. Could you check whether it is shut?",next);
                break;
            case Page.Ghost:
                ui.Page("주민 · 차 키","Resident / Car key",line==0?"지하 2층에 차를 댔는데 키가 없네요.":"아뇨, 지하 1층이요. 처음부터 1층이라고 했잖아요.",
                    line==0?"I parked on basement level two. My key is missing.":"No, basement level one. I said level one from the start.",next);
                break;
            case Page.Choice:
                ui.Page("차 키 민원","Missing car key","주민을 따라 기계실로 들어갈까요?","Follow the resident into the machine room?",
                    ("1   계속","1   Continue"),("2   업무 중단","2   End shift"),
                    State.Charms>0?("3   퇴마","3   Use charm"):("부적 없음","No charm"));
                ui.SetOptionAvailable(2,State.Charms>0);
                break;
            case Page.Result:
                var (ko,en)=Stats();
                ui.Page("야간 근무 결과","Night shift report",
                    (State.Exorcisms>0?"퇴마 성공":State.Alive?"업무 중단":"대응 시간 초과")+"\n"+ko,
                    (State.Exorcisms>0?"Ghost banished":State.Alive?"Shift ended":"Time expired")+"\n"+en,
                    ("다시 시작","Restart"));
                break;
        }
    }
}
