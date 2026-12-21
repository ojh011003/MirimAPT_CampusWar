using UnityEngine;
using UnityEngine.InputSystem;

public sealed partial class NightShift
{
    private bool requestedParcel;
    private void ShowParcelRequest()
    {
        requestedParcel=true;
        Show(Page.ParcelRequest);
    }

    bool HandleParcelArrival(ActionId action)
    {
        if(action==ActionId.Deliver && State.Stage==ShiftStage.DeliverParcel && !escort.AtDelivery)
        {
            Notify("할머니와 함께 전달 지점에 도착하세요.","Follow Grandmother to the delivery point.");
            return true;
        }
        if(action==ActionId.PickupParcel && State.Stage==ShiftStage.CollectParcel && !escort.Grandmother.AtReception)
        {
            Notify("할머니가 경비실 입구로 오고 있습니다.","Grandmother is on her way to the guard office.");
            return true;
        }
        if(action==ActionId.PickupParcel && State.Stage==ShiftStage.CollectParcel && !requestedParcel)
        {
            ShowParcelRequest();
            return true;
        }
        return false;
    }

    void UpdateParcel()
    {
        if(page==Page.Field && State.Stage==ShiftStage.CollectParcel && !requestedParcel && escort.Grandmother.AtReception)
            ShowParcelRequest();
    }

    void DrawParcel((string, string) next)
    {
        switch(page)
        {
            case Page.ParcelRequest:
                ui.Page("할머니","Grandmother","거기. 그 택배좀 내 집까지 들고 와 줘.","You there. Bring that parcel to my place, would you?",next);
                break;
            case Page.ParcelThanks:
                ui.Page("할머니","Grandmother","고마워, 경비 양반.","Thank you, officer.",next);
                break;
        }
    }

    void DrawShop((string, string) next)
    {
        switch(page)
        {
            case Page.Shop:
                bool afford=State.Coins>=NightShiftState.CharmPrice;
                ui.Page("경비실 상점","Guard desk",$"부적 한 장 · 100코인\n잔액 {State.Coins}코인"+(afford?"":" · 잔액 부족"),
                    $"One charm: 100 coins\nBalance: {State.Coins}"+(afford?"":" (insufficient)"),("1   구매","1   Buy"),("2   닫기","2   Close"));
                break;
        }
    }

    MissionFlow ParcelFlow() => new()
    {
        BeforeInput = HandleParcelArrival,
        HandleInput = OpenShop,
        BeforeDialogue = UpdateParcel,
        Accepted = ParcelAccepted
    };

    bool OpenShop(ActionId action)
    {
        if (action != ActionId.Shop) return false;
        Show(Page.Shop);
        return true;
    }

    void ParcelAccepted(ActionId action)
    {
        if (action is ActionId.Intercom or ActionId.DeskPurchase) SpawnVisitor();
        if (action == ActionId.PickupParcel) GameSignals.Play(Cue.Follow, Mission.Parcel);
        if (action == ActionId.Deliver)
        {
            GameSignals.Play(Cue.Dismiss, Mission.Parcel);
            Show(Page.ParcelThanks);
            ui.ShowCoinReward(NightShiftState.Reward);
            return;
        }
        Show(Page.Field);
    }
}
