public sealed partial class NightShiftState
{
    // Stateless rules. Each shift owns its own inventory and progress.
    sealed class ResidentMission : IShiftMission
    {
        public ShiftReply Apply(NightShiftState shift, ActionId action)
        {
            switch (shift.Stage, action)
            {
                case (ShiftStage.MeetResident, ActionId.AcceptRequest):
                case (ShiftStage.AwaitResidentIntercom, ActionId.Intercom):
                    shift.Stage = ShiftStage.CheckResidentDoor;
                    return ShiftReply.Accepted;
                case (ShiftStage.CheckResidentDoor, ActionId.CheckDoor):
                    shift.CompleteNormalMission();
                    shift.BeginCarKey();
                    return ShiftReply.Accepted;
                case (ShiftStage.CheckResidentDoor, ActionId.UseCharm):
                    if (shift.Charms == 0) return ShiftReply.NoCharm;
                    shift.Charms--;
                    shift.Mistakes++;
                    shift.BeginCarKey();
                    return ShiftReply.Accepted;
                default:
                    return ShiftReply.OutOfOrder;
            }
        }

        public (string ko, string en) Objective(ShiftStage stage, ShiftObjectives context) =>
            stage switch
            {
                ShiftStage.MeetResident => ("경비실 앞에서 주민과 대화하세요. [E]","Talk to the visitor outside the guard office. [E]"),
                ShiftStage.AwaitResidentIntercom => ("인터폰으로 아저씨의 전화를 받거나 [0]으로 호출하세요.","Answer the man's intercom call or press [0] to call him."),
                ShiftStage.CheckResidentDoor when context.AwaitingResident => ("경비실 앞으로 오는 아저씨를 만나세요.","Meet the man outside the guard office."),
                ShiftStage.CheckResidentDoor => ("아저씨와 함께 분리수거장 문을 확인하세요.","Check the recycling door with the man."),
                _ => ("근무 결과", "Shift report")
            };
    }
}
