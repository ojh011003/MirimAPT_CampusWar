using Mirim.World;
using UnityEditor;
using UnityEngine;

// Invoke with -batchmode -executeMethod ShiftPlaySmoke.Run, without -quit.
public static class ShiftPlaySmoke
{
    const string Key = "Mirim.ShiftPlaySmoke";
    static int phase, lastFrame;
    static bool initial;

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
        SessionState.EraseBool(Key);
        EditorApplication.Exit(code);
    }

    static void Check(bool condition)
    {
        if (!condition) throw new System.Exception("Play smoke failed at phase " + phase);
    }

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
                    initial = door.IsOpen;
                    door.Toggle();
                    shift.Escape();
                    break;
                case 1:
                    Check(door.IsOpen != initial && PauseMenu.IsPaused && Time.timeScale == 0);
                    shift.Escape();
                    Check(PauseMenu.BlocksInput);
                    break;
                case 2:
                    Check(!PauseMenu.BlocksInput && Time.timeScale == 1);
                    door.Toggle();
                    break;
                case 3:
                    Check(door.IsOpen == initial);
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
