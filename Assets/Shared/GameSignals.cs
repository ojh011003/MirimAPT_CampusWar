using System;
using UnityEngine;

public enum Mission
{
    Parcel,
    Resident,
    CarKey
}

public enum ActionId
{
    Intercom,
    Deliver,
    Shop,
    CheckDoor,
    KeySeen,
    EnterMachineRoom,
    AtMachineDoor,
    Revealed,
    UseCharm,
    PickupParcel,
    AcceptRequest,
    DeskPurchase
}

public enum Cue
{
    Spawn,
    Follow,
    LeadToDoor,
    OpenDoor,
    Reveal,
    Dismiss,
    Wrong,
    Exorcised,
    Death,
    Stop
}

public static class GameSignals
{
    public static event Action<ActionId> OnAction;
    public static event Action<Cue, Mission> OnCue;
    public static event Action<bool> OnInputLock;
    public static event Action<bool, bool> OnZone;

    public static void Send(ActionId action) => OnAction?.Invoke(action);
    public static void Play(Cue cue, Mission mission) => OnCue?.Invoke(cue, mission);
    public static void LockInput(bool locked) => OnInputLock?.Invoke(locked);
    public static void SetZone(bool dim, bool mat) => OnZone?.Invoke(dim, mat);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSubscriptions()
    {
        OnAction = null;
        OnCue = null;
        OnInputLock = null;
        OnZone = null;
    }
}
