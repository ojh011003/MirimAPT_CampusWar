using UnityEngine;

namespace Mirim
{
    public partial class NightVFX
    {
        void EnvironmentFX()
        {
            var beam = flashlight.transform;
            if(flashlight.isActiveAndEnabled && flashlight.intensity>0)
            {
                var delta = key.position-beam.position;
                float angle = Vector3.Angle(beam.forward,delta);
                if(delta.magnitude<flashlight.range && angle<flashlight.spotAngle*.45f &&
                    (!Physics.Raycast(beam.position,delta,out var hit,delta.magnitude) || hit.transform.IsChildOf(key)))
                    Dot(key.position-delta.normalized*.035f,Vector3.zero,
                        .045f+.065f*Mathf.Pow(Mathf.Abs(Mathf.Sin(Time.time*2)),12),.07f,new Color(1,.94f,.7f));
                if(Random.value<Time.deltaTime*38)
                {
                    float z=Random.Range(.5f,4f);
                    Vector2 d=Random.insideUnitCircle*z*Mathf.Tan(flashlight.spotAngle*Mathf.Deg2Rad*.45f);
                    Dot(beam.TransformPoint(d.x,d.y,z),Vector3.up*.032f,.014f,2,new Color(1,1,.9f,.45f));
                }
            }
            if(Random.value<Time.deltaTime*5)
                Dot(fog.position+new Vector3(Random.Range(-2f,2f),0,Random.Range(-1f,1f)),
                    Vector3.right*.16f,1.65f,4,new Color(.58f,.68f,.68f,.045f));
            if(Time.time>=nextDrop)
            {
                nextDrop=Time.time+1.5f;
                impact=leak.position+Vector3.down*2.95f;
                if(Physics.Raycast(leak.position,Vector3.down,out var ground,4)) impact=ground.point+Vector3.up*.01f;
                float duration=Vector3.Distance(leak.position,impact)/4;
                Dot(leak.position,Vector3.down*4,.04f,duration,Color.white);
                ripple=Time.time+duration;
            }
            if(ripple>0 && Time.time>=ripple && Time.time-ripple<.32f)
                Ring(impact,Vector3.up,(Time.time-ripple)*.5f,new Color(.6f,.8f,1,.35f));
            float phase=Time.time%7;
            tube.intensity=normal*((phase<.055f || phase>.17f && phase<.24f)?.16f:1);
        }
    }
}
