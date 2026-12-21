using UnityEngine;
using UnityEngine.InputSystem;

public sealed partial class NightShift
{
    private IHorrorEncounter scare;
    public bool InScare => scare != null;
    private void BeginScare(Transform actor, Transform mount, System.Func<Animator> reveal)
    {
        scare = new MachineRoomScare(State,ui,GetComponentInChildren<Camera>(),actor,mount,reveal,ShowCaption);
    }
    private void EndScare()
    {
        scare?.Dispose();
        scare=null;
    }
    private void LateUpdate()
    {
        if (!InScare || PauseMenu.IsPaused || !scare.Animate()) return;
        EndScare();
        GameSignals.Play(State.Alive ? Cue.Exorcised : Cue.Death, Mission.CarKey);
        if(State.Alive) StartCoroutine(EndWithCaptions(CaseLine.Survived));
        else Finish();
    }
}
