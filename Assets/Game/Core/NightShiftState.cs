public enum ShiftStage
{
    AwaitIntercom, CollectParcel, DeliverParcel, BuyCharm, CheckResidentDoor, FindCarKey, Result, AwaitResidentIntercom,
    MeetGrandmother, MeetResident
}

public enum ShiftReply { Accepted, OutOfOrder, InsufficientCoins, NoCharm }

public sealed partial class NightShiftState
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

    public bool CallVisitor(Mission visitor)
    {
        if (visitor != Mission.Parcel && visitor != Mission.Resident) return false;
        if (Stage != ShiftStage.AwaitIntercom &&
            !(Stage == ShiftStage.AwaitResidentIntercom && visitor == Mission.Resident)) return false;
        CurrentMission = visitor;
        Stage = visitor == Mission.Parcel ? ShiftStage.MeetGrandmother : ShiftStage.MeetResident;
        return true;
    }

    static readonly System.Collections.Generic.Dictionary<Mission, IShiftMission> Modules = new()
    {
        [Mission.Parcel] = new ParcelMission(),
        [Mission.Resident] = new ResidentMission(),
        [Mission.CarKey] = new CarKeyMission()
    };

    internal IShiftMission ActiveModule => Modules[CurrentMission];

    public ShiftReply Apply(ActionId action) => ActiveModule.Apply(this, action);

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
