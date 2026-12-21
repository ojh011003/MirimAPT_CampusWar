using Mirim.World;
using UnityEditor;
using UnityEngine;

// Invoke with -batchmode -executeMethod ShiftPlaySmoke.Run, without -quit.
public static class ShiftPlaySmoke
{
    const string Key = "Mirim.ShiftPlaySmoke";
    static int phase, lastFrame;
    static bool initial, inputLocked;

    static void RecordLock(bool value) => inputLocked = value;

    public static void Run()
    {
        ShiftRegression.Run();
        SessionState.SetBool(Key, true);
        Attach();
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    static void Attach()
    {
        if (!Application.isBatchMode || !SessionState.GetBool(Key, false)) return;
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
    }

    static void Finish(int code)
    {
        EditorApplication.update -= Tick;
        GameSignals.OnInputLock -= RecordLock;
        GameSignals.OnCue -= RecordCue;
        SessionState.EraseBool(Key);
        EditorApplication.Exit(code);
    }

    static void Check(bool condition)
    {
        if (!condition) throw new System.Exception("Play smoke failed at phase " + phase);
    }

    // Exercise the live dispatch/UI layer without having to navigate the map.
    // Apply bypasses proximity gates, which require a separate walking test.
    static void Invoke(object target, string method, params object[] args)
    {
        var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        target.GetType().GetMethod(method, flags).Invoke(target, args);
    }

    static readonly System.Collections.Generic.List<(Cue, Mission)> cues = new();
    static void RecordCue(Cue cue, Mission mission) => cues.Add((cue, mission));

    static void Tick()
    {
        if (!EditorApplication.isPlaying || !Application.isPlaying ||
            Time.frameCount < 12 || lastFrame == Time.frameCount) return;
        lastFrame = Time.frameCount;
        try
        {
            var patrol = Object.FindAnyObjectByType<Patrol>();
            var shift = patrol.GetComponent<NightShift>();
            var door = patrol.Layout.deliveryDoor;
            switch (phase++)
            {
                case 0:
                    Check(patrol.Layout.Valid && shift.Grandmother && !PauseMenu.IsPaused);
                    var rain = patrol.GetComponentInChildren<PatrolAmbience>().transform.Find("Outdoor rain");
                    Check(rain && rain.GetComponent<AudioSource>() && rain.GetComponent<AudioLowPassFilter>());
                    GameSignals.OnInputLock += RecordLock;
                    GameSignals.Send(ActionId.Shop);
                    Check(inputLocked);
                    shift.Escape();
                    Check(!inputLocked && !PauseMenu.IsPaused);
                    break;
                case 1:
                    initial = door.IsOpen;
                    door.Toggle();
                    shift.Escape();
                    break;
                case 2:
                    Check(door.IsOpen != initial && PauseMenu.IsPaused && Time.timeScale == 0);
                    shift.Escape();
                    Check(PauseMenu.BlocksInput);
                    break;
                case 3:
                    Check(!PauseMenu.BlocksInput && Time.timeScale == 1);
                    door.Toggle();
                    break;
                case 4:
                    Check(door.IsOpen == initial);
                    Invoke(patrol, "BeginOpening");
                    Check(!shift.Grandmother.enabled && !patrol.GetComponent<ShiftEscort>().enabled);
                    break;
                case 5:
                    Invoke(patrol, "EndOpening");
                    Check(shift.CanOpen && shift.Grandmother.enabled && patrol.GetComponent<ShiftEscort>().enabled);
                    GameSignals.OnCue += RecordCue;
                    break;
                case 6:
                    Invoke(shift, "Apply", ActionId.Intercom);
                    Check(shift.State.Stage == ShiftStage.CollectParcel && cues.Contains((Cue.Spawn, Mission.Parcel)));
                    break;
                case 7:
                    Invoke(shift, "Apply", ActionId.PickupParcel);
                    Check(cues.Contains((Cue.Follow, Mission.Parcel)));
                    break;
                case 8:
                    Invoke(shift, "Apply", ActionId.Deliver);
                    Check(shift.State.Coins == 100 && inputLocked && cues.Contains((Cue.Dismiss, Mission.Parcel)));
                    break;
                case 9:
                    Invoke(shift, "Apply", ActionId.DeskPurchase);
                    Check(shift.State.Charms == 1 && !inputLocked && cues.Contains((Cue.Spawn, Mission.Resident)));
                    break;
                case 10:
                    Invoke(shift, "Apply", ActionId.CheckDoor);
                    Check(shift.State.Completed == 2 && cues.Contains((Cue.Spawn, Mission.CarKey)));
                    break;
                case 11:
                    Invoke(shift, "Apply", ActionId.UseCharm);
                    Check(shift.State.Exorcisms == 1 && cues.Contains((Cue.Exorcised, Mission.CarKey)));
                    break;
                case 12:
                    Check(shift.State.Stage == ShiftStage.Result);
                    Debug.Log("MIRIM PLAY SMOKE PASS");
                    Finish(0);
                    break;
            }
        }
        catch (System.Exception error)
        {
            Debug.LogException(error);
            Finish(1);
        }
    }
}
