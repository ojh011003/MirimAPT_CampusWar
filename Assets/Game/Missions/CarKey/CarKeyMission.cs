public sealed partial class NightShiftState
{
    // Stateless rules. Each shift owns its own inventory and progress.
    sealed class CarKeyMission : IShiftMission
    {
        public ShiftReply Apply(NightShiftState shift, ActionId action)
        {
            switch (shift.Stage, action)
            {
                case (ShiftStage.FindCarKey, ActionId.KeySeen) when !shift.HasSeenKey:
                    shift.HasSeenKey = true;
                    return ShiftReply.Accepted;
                case (ShiftStage.FindCarKey, ActionId.UseCharm):
                    if (shift.Charms == 0) return ShiftReply.NoCharm;
                    shift.Charms--;
                    shift.Exorcisms++;
                    shift.Stage = ShiftStage.Result;
                    return ShiftReply.Accepted;
                default:
                    return ShiftReply.OutOfOrder;
            }
        }

        public (string ko, string en) Objective(ShiftStage stage, ShiftObjectives context) =>
            stage switch
            {
                ShiftStage.FindCarKey when !context.CaseWalking => ("아저씨를 보고 [E] 차 키 민원 접수","Face the man and press [E] to hear his request."),
                ShiftStage.FindCarKey when context.Continued => ("기계실 안에서 아저씨에게 말을 거세요. [E]","Talk to the man inside the machine room. [E]"),
                ShiftStage.FindCarKey when !context.HeadingToDoor && !context.ParkingPrompt => ("아저씨를 따라 주차장으로 가세요.","Follow the man to his car."),
                ShiftStage.FindCarKey when context.ParkingPrompt => ("차 주변을 살펴보고 아저씨에게 말을 거세요. [E]","Inspect the car, then speak to the man. [E]"),
                ShiftStage.FindCarKey => (context.Continued?"기계실 안으로 들어가세요.":"주민을 따라 지하 기계실로 가세요.",context.Continued?"Enter the machine room.":"Follow the resident to the basement machine room."),
                _ => ("근무 결과", "Shift report")
            };
    }
}
