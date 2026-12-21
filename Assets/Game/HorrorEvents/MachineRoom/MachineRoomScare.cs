using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using static UnityEngine.Object;

// One encounter owns the camera and the two independent input windows.
internal sealed class MachineRoomScare : IDisposable
{
    enum Phase { Change, React, Sequence, Attack, Dodge }
    const float ReactionTime=1f, SequenceTime=2f;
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
    readonly int[] directions=new int[8];
    readonly Queue<int> presses=new();
    readonly InputAction arrows=new("Exorcism",InputActionType.PassThrough);
    Phase phase;
    double started;
    bool fleeSpoken;
    readonly Action<CaseLine> caption;
    float Age => (float)(Time.timeAsDouble-started);
    int matched;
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
        presses.Enqueue(key switch { Key.UpArrow=>0, Key.RightArrow=>1, Key.DownArrow=>2, _=>3 });
    }

    public void React()
    {
        if(phase!=Phase.React || Age>=ReactionTime) return;
        if(state.Charms==0) { caption(CaseLine.Empty); return; }
        approach=.27f*Mathf.Clamp01(Age/ReactionTime);
        for(int i=0;i<directions.Length;i++) directions[i]=UnityEngine.Random.Range(0,4);
        phase=Phase.Sequence;
        started=Time.timeAsDouble;
        arrows.Enable();
        ui.ShowSequence(directions);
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
            if(Age>=ReactionTime) Resolve(false);
            else if(keys!=null && keys.rKey.wasPressedThisFrame) React();
        }
        else if(phase==Phase.Sequence)
        {
            if(Age>=SequenceTime) { Resolve(false); return; }
            while(presses.Count>0)
            {
                if(presses.Dequeue()!=directions[matched]) { Resolve(false); return; }
                if(++matched==directions.Length) { Resolve(true); return; }
            }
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
                mount.position=actor.position+stageOffset*Mathf.SmoothStep(0,1,t/.32f);
                var look=actor.position+stageOffset+Vector3.up*1.69f-eye.position;
                fill.transform.position=mount.position+Vector3.up*1.65f+actor.forward*.85f;
                eye.rotation=Quaternion.Slerp(originalRotation,Quaternion.LookRotation(look),
                    Mathf.SmoothStep(0,1,t/.27f));
                fill.intensity=1+4*Mathf.Sin(Mathf.PI*Mathf.Clamp01(t/.72f));
                if(t<.27f) break;
                Burn();
                ink.SetFloat("_Progress",Mathf.Lerp(.06f,.86f,(t-.27f)/.45f));
                if(t<.72f) break;
                monster=reveal();
                if(monster)
                    foreach(var bone in monster.GetComponentsInChildren<Transform>())
                        if(bone.name=="Jaw") jaw=bone;
                burning=false;
                fill.color=new Color(.66f,.81f,1);
                fill.intensity=4;
                sound.PlayOneShot(impact,.42f);
                phase=Phase.React;
                started=Time.timeAsDouble;
                ui.ChallengeTime(ReactionTime,ReactionTime,0);
                GameSignals.Send(ActionId.Revealed);
                break;
            case Phase.React:
            case Phase.Sequence:
                float limit=phase==Phase.React ? ReactionTime : SequenceTime;
                ui.ChallengeTime(limit-t,limit,matched);
                float advance=phase==Phase.React ? .27f*Mathf.Clamp01(t/ReactionTime) : Mathf.Lerp(approach,.6f,t/limit);
                mount.position=actor.position+stageOffset+actor.forward*advance;
                fill.transform.position=mount.position+Vector3.up*1.75f+actor.forward*1.24f;
                fill.intensity=1.4f+2.6f*Mathf.Exp(-8*t);
                break;
            case Phase.Attack:
                float rush=Mathf.Clamp01(t/.415f);
                Vector3 mouth=jaw ? jaw.position : mount.position+Vector3.up*1.8f;
                var destination=eye.position+eye.forward*.48f+Vector3.up*.12f-(mouth-mount.position);
                mount.position=Vector3.Lerp(launch,destination,rush*rush);
                fill.transform.position=eye.position+eye.right*.14f+eye.up*.13f;
                fill.intensity=.12f+1.3f*(1-rush);
                if(rush>=1)
                {
                    Impact();
                    eye.rotation=Quaternion.LookRotation(-actor.forward)*Quaternion.Euler(
                        2*Mathf.Sin(t*101),1.2f*Mathf.Sin(t*84),-4);
                }
                if(t>=.69f) ui.Blackout();
                return t>=2.5f;
            case Phase.Dodge:
                dodge.Pose(t);
                if(t>=GuardDodge.Contact) Impact();
                if(t>=1.72f)
                {
                    Burn();
                    ink.SetFloat("_Progress",Mathf.InverseLerp(1.72f,2.46f,t));
                }
                return t>=2.65f;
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
