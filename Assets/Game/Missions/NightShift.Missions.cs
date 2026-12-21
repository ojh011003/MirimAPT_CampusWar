using System;
using System.Collections.Generic;

public sealed partial class NightShift
{
    // Bind once per shift. Dispatch accepted actions to the mission that received
    // them, even if its rules have already advanced CurrentMission.
    sealed class MissionFlow
    {
        public Func<ActionId, bool> BeforeInput;
        public Func<ActionId, bool> HandleInput;
        public Action<ActionId> Accepted;
        public Action BeforeDialogue;
        public Action AfterDialogue;
    }

    Dictionary<Mission, MissionFlow> flows;
    MissionFlow ActiveFlow => flows[State.CurrentMission];

    void RegisterMissions()
    {
        flows = new Dictionary<Mission, MissionFlow>
        {
            [Mission.Parcel] = ParcelFlow(),
            [Mission.Resident] = ResidentFlow(),
            [Mission.CarKey] = CarKeyFlow()
        };
    }

    void SpawnVisitor()
    {
        awaitingResident = State.CurrentMission == Mission.Resident;
        GameSignals.Play(Cue.Spawn, State.CurrentMission);
    }
}
