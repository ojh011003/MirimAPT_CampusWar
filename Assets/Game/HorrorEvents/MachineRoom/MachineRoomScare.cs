using System;
using static ExorcismChallenge;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using static UnityEngine.Object;

// One encounter owns the camera and the two independent input windows.
internal sealed partial class MachineRoomScare : IHorrorEncounter
{
    enum Phase { Change, React, Sequence, Attack, Dodge }
    readonly NightShiftState state;
    readonly ShiftCanvas ui;
    readonly Func<Animator> reveal;
    readonly Transform actor, mount, eye;
    readonly Vector3 stageOffset;
    readonly Vector3 originalEye;
    readonly Quaternion originalRotation;
    readonly Material ink;
    readonly Light fill;
    readonly AudioSource sound;
    readonly AudioClip impact, charge;
    readonly ExorcismChallenge challenge = new();
    readonly InputAction arrows=new("Exorcism",InputActionType.PassThrough);
    Phase phase;
    double started;
    bool fleeSpoken;
    readonly Action<CaseLine> caption;
    float Age => (float)(Time.timeAsDouble-started);
    float approach;
    bool paused, burning, hit;
    Animator monster;
    Transform jaw;
    Vector3 launch;
    GuardDodge dodge;

    public MachineRoomScare(NightShiftState state,ShiftCanvas ui,Camera camera,Transform actor,
        Transform mount,Func<Animator> reveal,Action<CaseLine> caption)
    {
        this.caption=caption;
        this.state=state;
        this.ui=ui;
        this.actor=actor;
        this.mount=mount;
        this.reveal=reveal;
        eye=camera.transform;
        originalEye=eye.position;
        originalRotation=eye.rotation;
        // The player can overtake the resident and stand directly on the reveal marker.
        float distance=Vector3.Dot(originalEye-actor.position,actor.forward);
        stageOffset=-actor.forward*Mathf.Max(0,2.18f-distance);
        ink=new Material(Resources.Load<Material>("RoomInk"));
        fill=new GameObject("Machine room flash").AddComponent<Light>();
        fill.type=LightType.Point;
        fill.range=4;
        fill.color=new Color(1,.22f,.09f);
        fill.transform.position=actor.position+Vector3.up*1.65f+actor.forward*.85f;
        sound=fill.gameObject.AddComponent<AudioSource>();
        sound.playOnAwake=false;
        impact=Mirim.World.OpeningScene.SynthesizeImpact();
        charge=Resources.Load<AudioClip>("OpeningAudio/Charge");
        sound.PlayOneShot(Resources.Load<AudioClip>("OpeningAudio/Presence"),.65f);
        // PassThrough preserves press order even when multiple events arrive in one frame.
        foreach(var key in new[]{"upArrow","rightArrow","downArrow","leftArrow"})
            arrows.AddBinding("<Keyboard>/"+key);
        arrows.performed+=OnArrow;
        ui.BeginChallenge(state.Charms>0);
        started=Time.timeAsDouble;
    }

    void OnArrow(InputAction.CallbackContext context)
    {
        if(PauseMenu.IsPaused || !context.ReadValueAsButton()) return;
        var key=((KeyControl)context.control).keyCode;
        challenge.Enqueue(key switch { Key.UpArrow=>0, Key.RightArrow=>1, Key.DownArrow=>2, _=>3 });
    }

    public void React()
    {
        if(phase!=Phase.React || !CanReact(Age)) return;
        if(state.Charms==0) { caption(CaseLine.Empty); return; }
        approach=.27f*Mathf.Clamp01(Age/ReactionTime);
        for(int i=0;i<challenge.Directions.Length;i++) challenge.Directions[i]=UnityEngine.Random.Range(0,4);
        phase=Phase.Sequence;
        started=Time.timeAsDouble;
        arrows.Enable();
        ui.ShowSequence(challenge.Directions);
        ui.ChallengeTime(SequenceTime,SequenceTime,0);
    }

    public void ReadInput(Keyboard keys)
    {
        if(paused!=PauseMenu.IsPaused)
        {
            paused=PauseMenu.IsPaused;
            if(paused) sound.Pause(); else sound.UnPause();
        }
        if(paused) return;
        if(phase==Phase.React || phase==Phase.Sequence)
        {
            // The encounter holds the camera facing the ghost: backing away is a retreat attempt.
            if(!fleeSpoken && keys!=null && keys.sKey.isPressed)
            {
                fleeSpoken=true;
                caption(CaseLine.Flee);
            }
        }
        if(phase==Phase.React)
        {
            if(!CanReact(Age)) Resolve(false);
            else if(keys!=null && keys.rKey.wasPressedThisFrame) React();
        }
        else if(phase==Phase.Sequence)
        {
            var outcome = challenge.Evaluate(Age);
            if (outcome != Outcome.Pending) Resolve(outcome == Outcome.Success);
        }
    }

    void Resolve(bool success)
    {
        arrows.Disable();
        ui.HideChallenge();
        started=Time.timeAsDouble;
        launch=mount.position;
        sound.Stop();
        sound.PlayOneShot(charge,.83f);
        if(monster) monster.Play("Lunge",0,0);
        if(success && state.Apply(ActionId.UseCharm)==ShiftReply.Accepted)
        {
            caption(CaseLine.Banished);
            phase=Phase.Dodge;
            dodge=new GuardDodge(eye,actor,mount,fill);
        }
        else
        {
            state.EndCarKey(false);
            caption(CaseLine.Dead);
            phase=Phase.Attack;
        }
    }

    void Burn()
    {
        if(burning) return;
        burning=true;
        foreach(var r in mount.GetComponentsInChildren<Renderer>())
            r.sharedMaterials=Array.ConvertAll(r.sharedMaterials,_=>ink);
        ink.SetFloat("_Warp",.047f);
    }

    // Called after animation sampling so the final approach tracks the actual moving jaw.
    public bool Animate()
    {
        float t=Age;
        switch(phase)
        {
            case Phase.Change:
                return TickChange(t);
            case Phase.React:
            case Phase.Sequence:
                float limit=phase==Phase.React ? ReactionTime : SequenceTime;
                ui.ChallengeTime(limit-t,limit,challenge.Matched);
                float advance=phase==Phase.React ? .27f*Mathf.Clamp01(t/ReactionTime) : Mathf.Lerp(approach,.6f,t/limit);
                mount.position=actor.position+stageOffset+actor.forward*advance;
                fill.transform.position=mount.position+Vector3.up*1.75f+actor.forward*1.24f;
                fill.intensity=1.4f+2.6f*Mathf.Exp(-8*t);
                break;
            case Phase.Attack:
                return TickAttack(t);
            case Phase.Dodge:
                return TickDodge(t);
        }
        return false;
    }

    void Impact()
    {
        if(hit) return;
        hit=true;
        sound.PlayOneShot(impact,.72f);
    }

    public void Dispose()
    {
        arrows.Dispose();
        dodge?.Dispose();
        if(eye) eye.SetPositionAndRotation(originalEye,originalRotation);
        if(mount) mount.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
        if(fill) Destroy(fill.gameObject);
        Destroy(ink);
        Destroy(impact);
        ui.EndChallenge();
    }
}
