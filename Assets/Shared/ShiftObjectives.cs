internal static class ShiftObjectives
{
    public static (string ko, string en) For(ShiftStage stage, string deliveryGoal,
        bool awaitingResident, bool caseWalking, bool continued, bool headingToDoor, bool parkingPrompt)
    {
        return stage switch
        {
            ShiftStage.AwaitIntercom => ("일지를 확인하세요","Answer the intercom or call [9] Grandmother / [0] Man."),
            ShiftStage.CollectParcel => ("할머니가 도착하면 경비실에서 택배를 수령하세요.","When Grandmother arrives, pick up her parcel at the guard office."),
            ShiftStage.DeliverParcel => (deliveryGoal,deliveryGoal.Contains("102")?"Follow Grandmother to Building 102, Unit 102 and deliver the parcel.":"Follow Grandmother and deliver the parcel."),
            ShiftStage.MeetGrandmother or ShiftStage.MeetResident => ("경비실 앞에서 주민과 대화하세요. [E]","Talk to the visitor outside the guard office. [E]"),
            ShiftStage.BuyCharm => ("경비실 책상에서 부적을 구매하세요.","Buy a charm at the guard desk."),
            ShiftStage.AwaitResidentIntercom => ("인터폰으로 아저씨의 전화를 받거나 [0]으로 호출하세요.","Answer the man's intercom call or press [0] to call him."),
            ShiftStage.CheckResidentDoor when awaitingResident => ("경비실 앞으로 오는 아저씨를 만나세요.","Meet the man outside the guard office."),
            ShiftStage.CheckResidentDoor => ("아저씨와 함께 분리수거장 문을 확인하세요.","Check the recycling door with the man."),
            ShiftStage.FindCarKey when !caseWalking => ("아저씨를 보고 [E] 차 키 민원 접수","Face the man and press [E] to hear his request."),
            ShiftStage.FindCarKey when continued => ("기계실 안에서 아저씨에게 말을 거세요. [E]","Talk to the man inside the machine room. [E]"),
            ShiftStage.FindCarKey when !headingToDoor && !parkingPrompt => ("아저씨를 따라 주차장으로 가세요.","Follow the man to his car."),
            ShiftStage.FindCarKey when parkingPrompt => ("차 주변을 살펴보고 아저씨에게 말을 거세요. [E]","Inspect the car, then speak to the man. [E]"),
            ShiftStage.FindCarKey => (continued?"기계실 안으로 들어가세요.":"주민을 따라 지하 기계실로 가세요.",continued?"Enter the machine room.":"Follow the resident to the basement machine room."),
            _ => ("근무 결과","Shift report")
        };
    }
}
