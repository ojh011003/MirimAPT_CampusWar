using UnityEngine;
using static ExorcismChallenge;

internal sealed partial class MachineRoomScare
{
    bool TickChange(float t)
    {
        mount.position=actor.position+stageOffset*Mathf.SmoothStep(0,1,t/.32f);
        var look=actor.position+stageOffset+Vector3.up*1.69f-eye.position;
        fill.transform.position=mount.position+Vector3.up*1.65f+actor.forward*.85f;
        eye.rotation=Quaternion.Slerp(originalRotation,Quaternion.LookRotation(look),
            Mathf.SmoothStep(0,1,t/.27f));
        fill.intensity=1+4*Mathf.Sin(Mathf.PI*Mathf.Clamp01(t/.72f));
        if(t<.27f) return false;
        Burn();
        ink.SetFloat("_Progress",Mathf.Lerp(.06f,.86f,(t-.27f)/.45f));
        if(t<.72f) return false;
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
        return false;
    }
}
