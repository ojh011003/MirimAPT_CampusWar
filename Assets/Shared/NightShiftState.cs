public enum ShiftStage
{
    AwaitIntercom, CollectParcel, DeliverParcel, BuyCharm, CheckResidentDoor, FindCarKey, Result, AwaitResidentIntercom
}

public enum ShiftReply { Accepted, OutOfOrder, InsufficientCoins, NoCharm }

public sealed class NightShiftState
{
    public const int Reward = 100;
    public const int CharmPrice = 100;
    public ShiftStage Stage { get; private set; } = ShiftStage.AwaitIntercom;
    public Mission CurrentMission { get; private set; } = Mission.Parcel;
    public int Coins { get; private set; }
    public int Charms { get; private set; }
    public int Completed { get; private set; }
    public int Mistakes { get; private set; }
    public int Exorcisms { get; private set; }
    public bool Alive { get; private set; } = true;
    public bool HasSeenKey { get; private set; }

    public ShiftReply Apply(ActionId action)
    {
        if (action == ActionId.Shop && CurrentMission == Mission.Parcel && Coins < CharmPrice)
            return ShiftReply.InsufficientCoins;
        switch (Stage, action)
        {
            case (ShiftStage.FindCarKey, ActionId.KeySeen) when !HasSeenKey:
                HasSeenKey = true;
                break;
            case (ShiftStage.AwaitIntercom, ActionId.Intercom):
                Stage = ShiftStage.CollectParcel;
                break;
            case (ShiftStage.CollectParcel, ActionId.PickupParcel):
                Stage = ShiftStage.DeliverParcel;
                break;
            case (ShiftStage.DeliverParcel, ActionId.Deliver):
                CompleteNormalMission();
                Stage = ShiftStage.BuyCharm;
                break;
            case (ShiftStage.BuyCharm, ActionId.Shop):
                Coins -= CharmPrice;
                Charms++;
                CurrentMission = Mission.Resident;
                Stage = ShiftStage.AwaitResidentIntercom;
                break;
            case (ShiftStage.AwaitResidentIntercom, ActionId.Intercom):
                Stage = ShiftStage.CheckResidentDoor;
                break;
            case (ShiftStage.CheckResidentDoor, ActionId.CheckDoor):
                CompleteNormalMission();
                BeginCarKey();
                break;
            case (ShiftStage.CheckResidentDoor, ActionId.UseCharm):
                if (Charms == 0) return ShiftReply.NoCharm;
                Charms--;
                Mistakes++;
                BeginCarKey();
                break;
            case (ShiftStage.FindCarKey, ActionId.UseCharm):
                if (Charms == 0) return ShiftReply.NoCharm;
                Charms--;
                Exorcisms++;
                Stage = ShiftStage.Result;
                break;
            default:
                return ShiftReply.OutOfOrder;
        }
        return ShiftReply.Accepted;
    }

    // Later choice and timeout handlers use this same terminal transition.
    public bool EndCarKey(bool survived)
    {
        if (Stage != ShiftStage.FindCarKey) return false;
        Alive = survived;
        Stage = ShiftStage.Result;
        return true;
    }

    private void CompleteNormalMission()
    {
        Completed++;
        Coins += Reward;
    }

    private void BeginCarKey()
    {
        CurrentMission = Mission.CarKey;
        Stage = ShiftStage.FindCarKey;
    }
}
