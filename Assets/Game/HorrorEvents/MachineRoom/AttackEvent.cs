using UnityEngine;
using static ExorcismChallenge;

internal sealed partial class MachineRoomScare
{
    bool TickAttack(float t)
    {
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
    }
}
