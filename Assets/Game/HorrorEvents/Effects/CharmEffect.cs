using UnityEngine;

namespace Mirim
{
    public partial class NightVFX
    {
        void TickCharm(float t)
        {
            bool success=state==Cue.Exorcised;
            if(t<.65f)
            {
                paper.SetFloat("_Progress",Mathf.Clamp01(t/.60f));
                var p=charm.position;
                Dot(p,Vector3.zero,.24f,.07f,new Color(1,.12f,.01f,.38f));
                Dot(p+Random.insideUnitSphere*.06f,Random.onUnitSphere*.4f+Vector3.up,.038f,.6f,Ember);
            }
            else charm.gameObject.SetActive(false);
            if(success)
            {
                ink.SetFloat("_Progress",Mathf.SmoothStep(0,1,(t-.55f)/1.5f));
                if(t>.28f && t<.62f) Ring(chest.position,Vector3.forward,(t-.28f)*2.5f,Ember);
                if(t>.55f && t<2.1f)
                    for(int i=0;i<3;i++)
                        Dot(chest.position+Vector3.Scale(Random.insideUnitSphere,new Vector3(.4f,1,.35f)),
                            Random.insideUnitSphere*.6f+Vector3.up*.55f,.044f,1.6f,i==0?Ember:Smoke);
            }
        }
    }
}
