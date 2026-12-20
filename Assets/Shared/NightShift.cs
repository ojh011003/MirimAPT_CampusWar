using UnityEngine;

[DisallowMultipleComponent]
public sealed class NightShift : MonoBehaviour
{
    private static NightShift active;
    public NightShiftState State { get; } = new NightShiftState();
    public string DeliveryGoal { get; set; } = "택배를 전달 지점에 놓으세요.";
    private Font font;
    private GUIStyle label;
    private string notice;
    private float noticeUntil;

    private void OnEnable()
    {
        if (active && active != this) { enabled = false; return; }
        active = this;
        GameSignals.OnAction += Handle;
    }

    private void OnDisable()
    {
        GameSignals.OnAction -= Handle;
        if (active == this) active = null;
    }

    private void Start() => font = Font.CreateDynamicFontFromOSFont("Malgun Gothic", 17);
    private void OnDestroy() { if (font) Destroy(font); }

    private void Handle(ActionId action)
    {
        Mission previous = State.CurrentMission;
        ShiftReply reply = State.Apply(action);
        if (reply != ShiftReply.Accepted)
        {
            if (State.Stage == ShiftStage.Result) return;
            notice = reply == ShiftReply.NoCharm ? "남은 부적이 없습니다." :
                reply == ShiftReply.InsufficientCoins ?
                "구매하려면 100코인이 필요합니다." : "현재 목표를 먼저 진행하세요.";
            noticeUntil = Time.unscaledTime + 2;
            return;
        }
        notice = null;
        if (action == ActionId.UseCharm)
            GameSignals.Play(previous == Mission.Resident ? Cue.Wrong : Cue.Exorcised, previous);
        if (previous != State.CurrentMission) GameSignals.Play(Cue.Spawn, State.CurrentMission);
    }

    private string Goal()
    {
        switch (State.Stage)
        {
            case ShiftStage.AwaitIntercom: return "경비실 인터폰에 응답하세요.";
            case ShiftStage.CollectParcel: return "경비실에서 택배를 수령하세요.";
            case ShiftStage.DeliverParcel: return DeliveryGoal;
            case ShiftStage.BuyCharm: return "경비실 책상에서 부적을 구매하세요 (100코인).";
            case ShiftStage.CheckResidentDoor: return "정상 주민의 부탁 · 분리수거장을 확인하세요.";
            case ShiftStage.FindCarKey: return "차 키 민원 · R로 부적 사용" +
                (State.Charms == 0 ? " (부적 없음)" : "") + " · Esc 후 업무 중단 가능";
            default: return "근무 결과";
        }
    }

    private void OnGUI()
    {
        if (State.Stage == ShiftStage.FindCarKey && Cursor.visible &&
            GUI.Button(new Rect(12, 106, 150, 32), "End shift") && State.EndCarKey(true))
        {
            notice = null;
            GameSignals.Play(Cue.Stop, Mission.CarKey);
        }
        if (Event.current.type != EventType.Repaint) return;
        if (label == null) label = new GUIStyle(GUI.skin.label) { font = font, fontSize = 17 };
        bool showNotice = notice != null && Time.unscaledTime < noticeUntil;
        var area = new Rect(12, 12, Mathf.Min(540, Screen.width - 24), showNotice ? 88 : 62);
        GUI.Box(area, GUIContent.none);
        GUI.Label(new Rect(22, 16, area.width - 20, 26), Goal(), label);
        string stats = $"코인 {State.Coins}   부적 {State.Charms}   완료 {State.Completed}   오판 {State.Mistakes}   퇴마 {State.Exorcisms}   {(State.Alive ? "생존" : "사망")}";
        GUI.Label(new Rect(22, 42, area.width - 20, 26), stats, label);
        if (showNotice) GUI.Label(new Rect(22, 68, area.width - 20, 26), notice, label);
    }
}
