using UnityEngine;
using UnityEngine.InputSystem;

public sealed partial class NightShift
{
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
    private (string,string) Stats() =>
        ($"코인 {State.Coins}    부적 {State.Charms}    완료 {State.Completed}    오판 {State.Mistakes}    퇴마 {State.Exorcisms}    {(State.Alive?"생존":"사망")}",
         $"Coins {State.Coins}   Charms {State.Charms}   Done {State.Completed}   Errors {State.Mistakes}   Banished {State.Exorcisms}   {(State.Alive?"Alive":"Dead")}");

    private void RefreshHud()
    {
        var context = new ShiftObjectives(DeliveryGoal, awaitingResident,
            caseWalking, continued, headingToDoor, parkingPrompt);
        var goal = State.ActiveModule.Objective(State.Stage, context);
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
            case Page.ParcelThanks:
                DrawParcel(next);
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
                DrawShop(next);
                break;
            case Page.Resident:
                DrawResident(next);
                break;
            case Page.Script:
            case Page.RequestChoice:
            case Page.Choice:
                DrawCarKey(next);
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
