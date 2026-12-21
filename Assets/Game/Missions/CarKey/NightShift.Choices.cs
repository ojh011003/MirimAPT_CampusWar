using UnityEngine;
using UnityEngine.InputSystem;

public sealed partial class NightShift
{
    private bool continued;
    private bool parkingPrompt;
    bool HandleKeyClue(ActionId action)
    {
        if(action==ActionId.KeySeen)
        {
            if(State.Apply(action)==ShiftReply.Accepted) ShowCaption(CaseLine.Key);
            return true;
        }
        return false;
    }

    bool HandleRoomEntry(ActionId action)
    {
        if(action==ActionId.EnterMachineRoom && continued && escort.PlayerInside && State.Stage==ShiftStage.FindCarKey)
        {
            RefreshHud();
            return true;
        }
        return false;
    }

    void UpdateParking()
    {
        if(parkingPrompt!=escort.InParking) { parkingPrompt=escort.InParking; RefreshHud(); }
    }

    void DrawCarKey((string, string) next)
    {
        switch(page)
        {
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
        }
    }

    private void OpenChoice()
    {
        if (PauseMenu.BlocksInput) return;
        if(page==Page.Field && !continued && escort.PlayerAtDoor && State.Stage==ShiftStage.FindCarKey && !InScare)
            Speak(OpenDoorChoice,CaseLine.Door);
    }
    void SelectDoor(int index)
    {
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
    }

    void SelectRequest(int index)
    {
        if(index==0) Speak(StartCaseWalk,CaseLine.Yes,CaseLine.StartWalk);
        else if(index==1) { Speak(ReturnToField,CaseLine.No); }
    }

    MissionFlow CarKeyFlow() => new()
    {
        BeforeInput = HandleRoomEntry,
        BeforeDialogue = UpdateCase,
        AfterDialogue = UpdateParking,
        Accepted = CarKeyAccepted
    };

    void CarKeyAccepted(ActionId action)
    {
        if (action == ActionId.UseCharm) GameSignals.Play(Cue.Exorcised, Mission.CarKey);
        if (State.Stage == ShiftStage.Result) StartCoroutine(EndWithCaptions(CaseLine.Early));
        else Show(Page.Field);
    }
}
