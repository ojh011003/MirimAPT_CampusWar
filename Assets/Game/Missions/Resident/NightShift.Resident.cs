using UnityEngine;
using UnityEngine.InputSystem;

public sealed partial class NightShift
{
    private bool awaitingResident;
    bool CheckResidentArrival(ActionId action)
    {
        if(action==ActionId.CheckDoor && State.Stage==ShiftStage.CheckResidentDoor && !escort.ResidentNearby)
        {
            Notify("동행 주민이 도착하면 다시 확인하세요.","Wait for the resident, then check again.");
            return true;
        }
        return false;
    }

    void UpdateResident()
    {
        if(awaitingResident && page==Page.Field && escort.AtSecondResident)
        {
            awaitingResident=false;
            Show(Page.Resident);
        }
    }

    void DrawResident((string, string) next)
    {
        switch(page)
        {
            case Page.Resident:
                ui.Dialogue("아저씨 · 분리수거장","Man / Recycling",line==0?"문이요? 글쎄요, 어디였더라…":"아, 분리수거장 문이요. 닫혔는지 같이 봐 주세요.",
                    line==0?"The door? Well, let me think...":"Ah, the recycling door. Could you check whether it is shut?",next);
                break;
        }
    }

    MissionFlow ResidentFlow() => new()
    {
        HandleInput = CheckResidentArrival,
        AfterDialogue = UpdateResident,
        Accepted = ResidentAccepted
    };

    void ResidentAccepted(ActionId action)
    {
        if (action == ActionId.Intercom) SpawnVisitor();
        if (action == ActionId.UseCharm) GameSignals.Play(Cue.Wrong, Mission.Resident);
        if (InCase) GameSignals.Play(Cue.Spawn, Mission.CarKey);
        Show(Page.Field);
        if (InCase) ShowCaption(action == ActionId.UseCharm ? CaseLine.Mistake : CaseLine.Done);
    }
}
