public sealed partial class NightShiftState
{
    // Stateless rules. Each shift owns its own inventory and progress.
    sealed class ParcelMission : IShiftMission
    {
        public ShiftReply Apply(NightShiftState shift, ActionId action)
        {
            if ((action == ActionId.Shop || action == ActionId.DeskPurchase) && shift.Coins < CharmPrice)
                return ShiftReply.InsufficientCoins;
            switch (shift.Stage, action)
            {
                case (ShiftStage.MeetGrandmother, ActionId.AcceptRequest):
                case (ShiftStage.AwaitIntercom, ActionId.Intercom):
                    shift.Stage = ShiftStage.CollectParcel;
                    return ShiftReply.Accepted;
                case (ShiftStage.CollectParcel, ActionId.PickupParcel):
                    shift.Stage = ShiftStage.DeliverParcel;
                    return ShiftReply.Accepted;
                case (ShiftStage.DeliverParcel, ActionId.Deliver):
                    shift.CompleteNormalMission();
                    shift.Stage = ShiftStage.BuyCharm;
                    return ShiftReply.Accepted;
                case (ShiftStage.BuyCharm, ActionId.Shop):
                case (ShiftStage.BuyCharm, ActionId.DeskPurchase):
                    shift.Coins -= CharmPrice;
                    shift.Charms++;
                    shift.CurrentMission = Mission.Resident;
                    shift.Stage = action == ActionId.DeskPurchase ? ShiftStage.CheckResidentDoor : ShiftStage.AwaitResidentIntercom;
                    return ShiftReply.Accepted;
                default:
                    return ShiftReply.OutOfOrder;
            }
        }

        public (string ko, string en) Objective(ShiftStage stage, ShiftObjectives context) =>
            stage switch
            {
                ShiftStage.MeetGrandmother => ("경비실 앞에서 주민과 대화하세요. [E]","Talk to the visitor outside the guard office. [E]"),
                ShiftStage.AwaitIntercom => ("일지를 확인하세요","Answer the intercom or call [9] Grandmother / [0] Man."),
                ShiftStage.CollectParcel => ("할머니가 도착하면 경비실에서 택배를 수령하세요.","When Grandmother arrives, pick up her parcel at the guard office."),
                ShiftStage.DeliverParcel => (context.DeliveryGoal,context.DeliveryGoal.Contains("102")?"Follow Grandmother to Building 102, Unit 102 and deliver the parcel.":"Follow Grandmother and deliver the parcel."),
                ShiftStage.BuyCharm => ("경비실 책상에서 부적을 구매하세요.","Buy a charm at the guard desk."),
                _ => ("근무 결과", "Shift report")
            };
    }
}
