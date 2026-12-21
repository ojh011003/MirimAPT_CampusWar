internal interface IShiftMission
{
    ShiftReply Apply(NightShiftState shift, ActionId action);
    (string ko, string en) Objective(ShiftStage stage, ShiftObjectives context);
}
