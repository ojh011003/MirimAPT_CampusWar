using UnityEngine;
using UnityEngine.InputSystem;

namespace Mirim.World
{
    public sealed partial class Patrol
    {
        bool TickBreaker(OpeningScene o, Keyboard keys, Vector3 p, float dt)
        {
            if(keys.fKey.wasPressedThisFrame) flashlight.enabled=!flashlight.enabled;
            bool underground=p.y < -3.25f && (p.z> -14.7f || p.x<10.9f || p.x>14.7f);
            if(underground && beat==Beat.Walk) { Next(Beat.Search); }
            if(beat==Beat.Search && p.y> -2.7f) { waypoint=0;Next(Beat.Walk); }
            if(beat==Beat.Walk)
            {
                if(p.y>-.25f && p.z> -14.12f)
                    waypoint=p.x<11.68f ? 2 : 3;
                if(p.y>-.25f && p.x< -5 && p.z< -14.12f) waypoint=p.z< -19.8f ? 0:1;
                if(p.x>13 && p.z> -16.4f && p.y< -3.2f) waypoint=7;
                if(p.x>11 && p.x<14.6f && p.z< -16.3f)
                    waypoint=p.x<12.8f ? (p.z< -20.63f ? 5:4) : (p.z> -17 ? 7:6);
                if(waypoint<7 && Vector3.Distance(p,PathToB1[waypoint])<.31f) { waypoint++;lost=0; }
                aimPoint=PathToB1[waypoint]; lost+=dt;
                return false;
            }
            if(!o.powered)o.FocusPanel(AtPanel());
            if(beat==Beat.Search && p.x>5.45f && p.z< -10)
            {
                // Follow the aisle around the parked cars before pointing into the bay.
                aimPoint=p.x>10.7f ? new Vector3(10.4f,-3.8f,-14.49f)
                    : new Vector3(4.1f,-3.8f,-15.75f);
                return false;
            }
            if(beat==Beat.Search || beat==Beat.Check || beat==Beat.Reveal)
            {
                bool lit=beat==Beat.Reveal;
                aimPoint=lit?o.FacePoint:o.WitnessPoint;
                bool seen=(lit || flashlight.enabled) && InSight(aimPoint,lit?12:7,lit?28:19);
                gaze=seen ? gaze+dt:0;
                if(gaze>=(lit?.06f:.4f))
                {
                    gaze=0;
                    if(lit)
                    {
                        turnFrom=o.face.rotation;
                        Next(Beat.Stare);
                    }
                    else
                    {
                        Next(beat==Beat.Search?Beat.Repair:Beat.ResetBreaker);
                        aimPoint=o.panel.position;
                    }
                }
                return false;
            }

            bool final=beat==Beat.ResetBreaker;
            aimPoint=o.panel.position;
            bool held=AtPanel() && flashlight.enabled && keys.eKey.isPressed;
            o.effects.Work(work,final,held);
            work=held?Mathf.Min(1,work+dt/(final?1.65f:2)):Mathf.Max(0,work-dt);
            o.Repair(work,final);
            if(work>=1)
            {
                o.effects.Finish(final);
                work=0;
                if(final)
                {
                    o.PowerOn();
                    flashlight.enabled=false;
                    aimPoint=o.FacePoint;
                    Next(Beat.Reveal);
                }
                else
                {
                    aimPoint=o.WitnessPoint;
                    o.effects.Call();
                    Next(Beat.Check);
                }
            }
            return false;
        }
    }
}
