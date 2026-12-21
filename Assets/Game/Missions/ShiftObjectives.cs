internal readonly struct ShiftObjectives
{
    public readonly string DeliveryGoal;
    public readonly bool AwaitingResident, CaseWalking, Continued, HeadingToDoor, ParkingPrompt;

    public ShiftObjectives(string deliveryGoal, bool awaitingResident, bool caseWalking,
        bool continued, bool headingToDoor, bool parkingPrompt)
    {
        DeliveryGoal = deliveryGoal;
        AwaitingResident = awaitingResident;
        CaseWalking = caseWalking;
        Continued = continued;
        HeadingToDoor = headingToDoor;
        ParkingPrompt = parkingPrompt;
    }
}
