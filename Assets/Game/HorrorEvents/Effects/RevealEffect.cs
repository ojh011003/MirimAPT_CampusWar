using UnityEngine;

namespace Mirim
{
    public partial class NightVFX
    {
        void TickReveal(float t)
        {
            if(Time.time>=nextTrail && t<3) { Trail(); nextTrail=Time.time+.28f; }
            if(Random.value<Time.deltaTime*30)
                Dot(chest.position+Random.insideUnitSphere*.45f,Vector3.up*.45f,.52f,1.3f,Smoke);
        }
    }
}
