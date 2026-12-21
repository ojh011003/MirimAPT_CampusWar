using System;
using UnityEditor;
using UnityEngine;

public static class ValidateNightShift
{
    [MenuItem("Tools/MirimAPT/Validate Night Shift")]
    public static void Run()
    {
        var shift = new NightShiftState();
        Require(shift.Apply(ActionId.KeySeen)==ShiftReply.OutOfOrder && !shift.HasSeenKey,"key outside car-key case");
        Require(shift.Apply(ActionId.Deliver) == ShiftReply.OutOfOrder, "delivery before pickup");
        Require(shift.Apply(ActionId.Shop) == ShiftReply.InsufficientCoins, "empty balance");
        Require(shift.Stage == ShiftStage.AwaitIntercom && shift.Coins == 0 && shift.Charms == 0, "rejection is atomic");
        ReachResident(shift);
        Require(shift.Apply(ActionId.CheckDoor) == ShiftReply.Accepted, "resident completion");
        Require(shift.Apply(ActionId.CheckDoor) == ShiftReply.OutOfOrder, "duplicate resident");
        Require(shift.Coins == 100 && shift.Completed == 2 && shift.CurrentMission == Mission.CarKey, "resident reward");
        Require(shift.Apply(ActionId.KeySeen)==ShiftReply.Accepted && shift.HasSeenKey,"key recorded");
        Require(shift.Apply(ActionId.KeySeen)==ShiftReply.OutOfOrder && shift.Stage==ShiftStage.FindCarKey && shift.Coins==100,"key is optional evidence, once");
        Require(shift.Apply(ActionId.UseCharm) == ShiftReply.Accepted && shift.Stage == ShiftStage.Result, "exorcism");
        Require(shift.Apply(ActionId.UseCharm) == ShiftReply.OutOfOrder && !shift.EndCarKey(false), "terminal state");
        Require(shift.Exorcisms == 1 && shift.Charms == 0 && shift.Alive && shift.Mistakes == 0, "result totals");

        foreach (bool survive in new[] { true, false })
        {
            var wrong = new NightShiftState();
            ReachResident(wrong);
            wrong.Apply(ActionId.UseCharm);
            Require(wrong.Mistakes == 1 && wrong.Completed == 1 && wrong.Coins == 0, "no reward for mistake");
            Require(wrong.Apply(ActionId.UseCharm) == ShiftReply.NoCharm && wrong.Exorcisms == 0, "no charm");
            Require(wrong.EndCarKey(survive) && wrong.Alive == survive && wrong.Stage == ShiftStage.Result, "stop or death");
        }
        ValidateVisitorCalls();
        var desk = new NightShiftState();
        Require(desk.Apply(ActionId.DeskPurchase) == ShiftReply.InsufficientCoins, "empty desk purchase");
        ReachShop(desk);
        Require(desk.Apply(ActionId.DeskPurchase) == ShiftReply.Accepted && desk.Stage == ShiftStage.CheckResidentDoor,
            "desk purchase dispatches resident without a second intercom call");
        Require(desk.Apply(ActionId.DeskPurchase) == ShiftReply.OutOfOrder && desk.Charms == 1, "single desk purchase");
        Require(desk.Apply(ActionId.CheckDoor) == ShiftReply.Accepted && desk.Apply(ActionId.UseCharm) == ShiftReply.Accepted,
            "desk route reaches exorcism");
        Debug.Log("Night shift PASS: order, insufficient balance, repeated delivery/purchase, rewards, results.");
    }

    private static void ValidateVisitorCalls()
    {
        var man = new NightShiftState();
        Require(!man.CallVisitor(Mission.CarKey) && man.CallVisitor(Mission.Resident), "call man first");
        Require(!man.CallVisitor(Mission.Parcel) && man.Apply(ActionId.CheckDoor) == ShiftReply.OutOfOrder,
            "wait for face-to-face acceptance");
        Require(man.Apply(ActionId.AcceptRequest) == ShiftReply.Accepted && man.Apply(ActionId.CheckDoor) == ShiftReply.Accepted,
            "man-first recycling case");
        Require(man.Apply(ActionId.UseCharm) == ShiftReply.NoCharm && man.EndCarKey(true), "man-first ending");

        var parcel = new NightShiftState();
        Require(parcel.CallVisitor(Mission.Parcel) && !parcel.CallVisitor(Mission.Resident), "call grandmother once");
        Require(parcel.Apply(ActionId.Intercom) == ShiftReply.OutOfOrder && parcel.Apply(ActionId.PickupParcel) == ShiftReply.OutOfOrder,
            "called grandmother must be greeted");
        Require(parcel.Apply(ActionId.AcceptRequest) == ShiftReply.Accepted && parcel.Apply(ActionId.AcceptRequest) == ShiftReply.OutOfOrder,
            "single face-to-face request");
        Require(parcel.Apply(ActionId.PickupParcel) == ShiftReply.Accepted && parcel.Apply(ActionId.Deliver) == ShiftReply.Accepted &&
            parcel.Apply(ActionId.Shop) == ShiftReply.Accepted, "called grandmother reward and purchase");
        Require(!parcel.CallVisitor(Mission.Parcel) && parcel.CallVisitor(Mission.Resident), "call man after purchase");
        Require(parcel.Apply(ActionId.AcceptRequest) == ShiftReply.Accepted && parcel.Apply(ActionId.CheckDoor) == ShiftReply.Accepted &&
            parcel.Apply(ActionId.UseCharm) == ShiftReply.Accepted && parcel.Exorcisms == 1, "called visitors finish shift");
    }

    private static void ReachShop(NightShiftState shift)
    {
        Require(shift.Apply(ActionId.Intercom) == ShiftReply.Accepted, "intercom");
        Require(shift.Apply(ActionId.Deliver) == ShiftReply.OutOfOrder, "pickup required");
        Require(shift.Apply(ActionId.PickupParcel) == ShiftReply.Accepted, "pickup");
        Require(shift.Apply(ActionId.Deliver) == ShiftReply.Accepted, "delivery");
        Require(shift.Apply(ActionId.Deliver) == ShiftReply.OutOfOrder, "duplicate delivery");
        Require(shift.Coins == 100 && shift.Completed == 1, "single parcel reward");
    }

    private static void ReachResident(NightShiftState shift)
    {
        ReachShop(shift);
        Require(shift.Apply(ActionId.Shop) == ShiftReply.Accepted, "purchase");
        Require(shift.Apply(ActionId.Shop) == ShiftReply.OutOfOrder, "duplicate purchase");
        Require(shift.Stage == ShiftStage.AwaitResidentIntercom && shift.CurrentMission == Mission.Resident &&
            shift.Coins == 0 && shift.Charms == 1, "purchase totals");
        Require(shift.Apply(ActionId.CheckDoor) == ShiftReply.OutOfOrder, "resident intercom required");
        Require(shift.Apply(ActionId.Intercom) == ShiftReply.Accepted && shift.Stage == ShiftStage.CheckResidentDoor, "resident intercom");
        Require(shift.Apply(ActionId.Intercom) == ShiftReply.OutOfOrder, "duplicate resident call");
    }

    private static void Require(bool passed, string check)
    {
        if (!passed) throw new InvalidOperationException("Night shift failed: " + check);
    }
}
