using UnityEngine;

namespace Mirim.World
{
    public sealed partial class Patrol
    {
        bool TickOpeningScare(OpeningScene o)
        {
            if(beat==Beat.Stare)
            {
                const float turnDuration=.23f, eyeContact=.06f;
                o.face.rotation=Quaternion.Slerp(turnFrom,Quaternion.LookRotation(eye.position-o.FacePoint),Mathf.SmoothStep(0,1,elapsed/turnDuration));
                if(elapsed>=turnDuration+eyeContact)
                {
                    launch=o.figure.position;
                    o.effects.Rush();
                    Next(Beat.Rush);
                }
                return false;
            }
            if(beat==Beat.Rush)
            {
                const float rushDuration=.74f;
                float t=Mathf.Clamp01(elapsed/rushDuration);
                var dir=Vector3.ProjectOnPlane(eye.position-launch,Vector3.up);
                if(dir.sqrMagnitude>.001f)o.figure.rotation=Quaternion.Slerp(Quaternion.Euler(0,76,0),Quaternion.LookRotation(dir),Mathf.Clamp01(t*4));
                o.Run(t);
                o.face.rotation=Quaternion.Slerp(Quaternion.LookRotation(eye.position-o.FacePoint),Quaternion.LookRotation(-eye.forward,eye.up),t);
                var end=eye.position+eye.forward*.265f-eye.up*.076f;
                o.figure.position=Vector3.Lerp(launch,end-(o.face.position-o.figure.position),t*(.55f+.45f*t))
                    +Vector3.up*(.045f*Mathf.Abs(Mathf.Sin(t*4*Mathf.PI)));
                o.fill.transform.position=eye.position;
                o.fill.intensity=t*t*.21f;
                if(elapsed>rushDuration+.07f) {o.Impact();Next(Beat.Blackout);}
                return true;
            }
            if(beat==Beat.Blackout && elapsed>2.3f)
            {
                o.Restore();
                Place(Booth,Quaternion.Euler(0,210,0));
                movement.SetPitch(28);
                Next(Beat.Wake);
            }
            else if(beat==Beat.Wake && elapsed>2.8f) EndOpening();
            return true;
        }
    }
}
