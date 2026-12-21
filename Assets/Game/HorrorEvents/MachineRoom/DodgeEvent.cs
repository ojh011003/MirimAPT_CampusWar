using UnityEngine;
using static ExorcismChallenge;

internal sealed partial class MachineRoomScare
{
    bool TickDodge(float t)
    {
        dodge.Pose(t);
        if(t>=GuardDodge.Contact) Impact();
        if(t>=1.72f)
        {
            Burn();
            ink.SetFloat("_Progress",Mathf.InverseLerp(1.72f,2.46f,t));
        }
        return t>=2.65f;
    }
}
