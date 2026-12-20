using UnityEngine;
using UnityEngine.InputSystem;

namespace Mirim.World
{
    public sealed partial class Patrol
    {
        [SerializeField] bool autoStartOpening;
        internal void RequestOpening() => autoStartOpening = true;

        bool started;
        OpeningScene opening;
        enum Beat { Visit, Pickup, Walk, Search, Repair, Check, ResetBreaker, Reveal, Stare, Rush, Blackout, Wake }
        Beat beat;
        float elapsed, gaze, work, lost;
        int waypoint;
        Vector3 aimPoint, launch;
        Quaternion turnFrom;
        bool savedLight;
        static readonly Vector3 Booth = new(-6.5f,.04f,-21.08f);
        static readonly Vector3[] PathToB1 = {
            new(-6.5f,0,-19.2f), new(-6.5f,0,-13.8f), new(11.96f,0,-13.8f),
            new(11.96f,0,-16.8f),new(11.96f,-1.9f,-21.1f),new(13.64f,-1.9f,-21.1f),
            new(13.64f,-3.8f,-16.6f),new(13.64f,-3.8f,-14.49f)
        };

        void Next(Beat next) { beat=next; elapsed=0; lost=0; }
        void BeginOpening()
        {
            if (opening!=null || !shift.CanOpen || gameObject.scene.name!="MirimV4") return;
            var cast=Resources.Load<OpeningCast>("OpeningCast");
            if (!cast || !cast.face || !cast.resident || !cast.body) { Debug.LogError("Missing OpeningCast"); return; }
            started=true;
            opening=new OpeningScene(cast,eye,flashlight);
            CreateGuide();
            savedLight=flashlight.enabled;
            flashlight.enabled=false;
            station=null; bin=null; seatPrompt=greeting=false;
            shift.SetOpening(true);
            Place(Booth,Quaternion.identity);
            waypoint=0; gaze=work=0;
            Next(Beat.Visit);
        }

        void EndOpening()
        {
            if(opening==null) return;
            ClearGuide();
            opening.Dispose();
            opening=null;
            if(shift) shift.SetOpening(false);
            if(flashlight) flashlight.enabled=savedLight;
        }

        bool CanTakeTorch()
        {
            Vector3 delta=opening.torch.position-eye.position;
            return delta.sqrMagnitude<2.1f*2.1f && Vector3.Angle(eye.forward,delta)<13 &&
                !Physics.Raycast(eye.position,delta.normalized,delta.magnitude-.1f,
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        }

        bool InSight(Vector3 point,float range,float angle)
        {
            var delta=point-eye.position;
            return delta.magnitude<range && Vector3.Angle(eye.forward,delta)<angle &&
                !Physics.Raycast(eye.position,delta.normalized,Mathf.Max(0,delta.magnitude-.28f),
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        }

        bool AtPanel()=>InSight(opening.panel.position,1.95f,23) && eye.position.z>opening.panel.position.z+.55f;

        bool OpeningInput(Keyboard keys)
        {
            if(opening==null && (autoStartOpening && !started || keys.digit1Key.wasPressedThisFrame || keys.numpad1Key.wasPressedThisFrame))
                BeginOpening();
            if(opening==null) return false;
            var o=opening;
            float dt=Time.deltaTime;
            elapsed+=dt;
            if(beat<Beat.Blackout)o.Adapt(eye.position.y);
            UpdateTrails();
            var p=transform.position;
            if(keys.backspaceKey.wasPressedThisFrame || p.y < -6.5f)
            {
                Place(Booth,Quaternion.identity);
                EndOpening();
                return true;
            }
            if(beat==Beat.Visit)
            {
                o.Visit(elapsed);
                if(elapsed<11) return true;
                Next(Beat.Pickup);
            }
            o.Depart(dt);
            if(beat==Beat.Pickup)
            {
                aimPoint=o.torch.position;
                if(keys.eKey.wasPressedThisFrame && CanTakeTorch())
                {
                    o.torch.gameObject.SetActive(false);
                    flashlight.enabled=true;aimPoint=PathToB1[0];Next(Beat.Walk);
                }
                return false;
            }
            if(beat>=Beat.Walk && beat<=Beat.Reveal)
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
                Place(Booth,Quaternion.Euler(0,180,0));
                pitch=22;eye.localRotation=Quaternion.Euler(pitch,0,0);
                o.book.SetActive(true); Next(Beat.Wake);
            }
            else if(beat==Beat.Wake && elapsed>10) EndOpening();
            return true;
        }

        GUIStyle subtitle;
        void JournalCaption(string text,string speaker=null,float y=.86f,float size=1)
        {
            if(Event.current.type!=EventType.Repaint)return;
            var saved=GUI.color;
            float s=Mathf.Clamp(Mathf.Min(Screen.width/1280f,Screen.height/720f),.74f,2.7f);
            subtitle??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,padding=new RectOffset(),wordWrap=true};
            subtitle.font=size>1 && journalFont ? journalFont : feeds ? feeds.LabelFont : null;
            subtitle.fontSize=Mathf.RoundToInt(21*s*size);
            float width=Mathf.Min(Screen.width*.92f,subtitle.CalcSize(new GUIContent(text)).x+40*s);
            float height=subtitle.CalcHeight(new GUIContent(text),width)+15*s;
            var box=new Rect((Screen.width-width)*.5f,Screen.height*y-height*.5f,width,height);
            if(size<=1)
            {
                GUI.color=new Color(.014f,.017f,.016f,.74f);
                GUI.DrawTexture(box,Texture2D.whiteTexture);
            }
            GUI.color=Color.white;
            void Write(Rect r,string line,Color tint)
            {
                subtitle.normal.textColor=Color.black;
                GUI.Label(new Rect(r.x+s,r.y+s,r.width,r.height),line,subtitle);
                subtitle.normal.textColor=tint;
                GUI.Label(r,line,subtitle);
            }
            Write(box,text,Paper);
            if(speaker!=null)
            {
                subtitle.fontSize=Mathf.RoundToInt(16*s);
                float half=subtitle.CalcSize(new GUIContent(speaker)).x*.5f;
                var tag=new Rect(Screen.width*.5f-110*s,box.y-32*s,220*s,29*s);
                Write(tag,speaker,Gold);
                foreach(int side in new[]{-1,1})
                    GuideBox(new Rect(tag.center.x+side*(half+24*s)-13*s,tag.center.y,26*s,s),new Color(.9f,.81f,.63f,.74f));
            }
            GUI.color=saved;
        }

        void DrawOpening()
        {
            float w=Screen.width,h=Screen.height;
            Color old=GUI.color;
            void Shade(float y,float height,float opacity) {
                GUI.color=new Color(.01f,.013f,.016f,Mathf.Clamp01(opacity));
                GUI.DrawTexture(new Rect(0,y,w,height),Texture2D.whiteTexture);GUI.color=old;
            }
            void Caption(string line,float y=.83f,float size=1)
            {
                string speaker=null;
                int split=line.IndexOf("    ",System.StringComparison.Ordinal);
                if(split>=0){speaker=line.Substring(0,split);line=line.Substring(split+4);}
                JournalCaption(line,speaker,y,size);
            }
            DrawGuide();
            if(released) {Caption("클릭하여 계속");return;}
            if(beat==Beat.Visit)
            {
                if(elapsed>3 && elapsed<11)
                    Caption(elapsed<5 ? "주민    경비 아저씨, 잠시만요." : elapsed<8 ? "주민    지하주차장에 불이 하나도 안 들어와요." : "주민    기계실 옆 배전함 좀 봐 주세요.");
                return;
            }
            if(beat==Beat.Blackout) {Shade(0,h,1);return;}
            if(beat==Beat.Wake)
            {
                Shade(0,h,1-elapsed*.6f);
                if(elapsed>1.8f && elapsed<7.5f) Caption(elapsed<4.7f ? "전임 경비원의 일지    주민처럼 보인다고 모두 주민인 것은 아니다." : "사람에게 부적을 쓰면 그 대가를 치러야 한다.");
                if(elapsed>=7.5f) {Shade(0,h,.88f);Caption("미림아파트  야간일지",.46f,1.4f);}
                return;
            }
            if(beat>=Beat.Stare) return;
            GUI.DrawTexture(new Rect(w/2-1,h/2-1,3,3),Texture2D.whiteTexture);
            if(beat==Beat.Search && elapsed<4) Caption("주민    저기요… 불이 나가서 출구를 못 찾겠어요.");
            if(beat==Beat.Repair && elapsed<2.5f) Caption("주민    불 좀 켜 주세요. 여기서 기다릴게요.");
            if(beat==Beat.ResetBreaker && elapsed<2) Caption("주민    저 여기 있어요.");
            if(beat==Beat.Pickup && CanTakeTorch())return;
            if((beat==Beat.Repair || beat==Beat.ResetBreaker) && AtPanel())return;
            if(beat==Beat.Reveal && elapsed<2.2f || beat==Beat.Check && elapsed<1.4f)return;
            Vector3 local=transform.InverseTransformPoint(aimPoint);
            float angle=Mathf.Atan2(local.x,local.z)*Mathf.Rad2Deg;
            if(beat==Beat.Pickup && Mathf.Abs(angle)<65)
            {
                var toward=eye.InverseTransformPoint(aimPoint);
                angle=Mathf.Atan2(toward.x,toward.y)*Mathf.Rad2Deg;
            }
            else if(Mathf.Abs(angle)<13 && lost<12) return;
            Vector2 centre=new(w*.5f,h*.5f);
            var matrix=GUI.matrix;
            GUIUtility.RotateAroundPivot(angle,centre);
            GUI.color=new Color(1,.85f,.57f,(lost>12?.88f:.55f)+.09f*Mathf.Sin(Time.time*3));
            Vector2 tip=centre+Vector2.up*(-h*.31f);
            foreach(int sign in new[]{-1,1}) {
                GUIUtility.RotateAroundPivot(sign*42,tip);
                GUI.DrawTexture(new Rect(tip.x-1,tip.y,2,h*.018f),Texture2D.whiteTexture);
                GUIUtility.RotateAroundPivot(-sign*42,tip);
            }
            GUI.matrix=matrix;GUI.color=old;
        }
    }
}
