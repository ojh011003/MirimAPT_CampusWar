using UnityEngine;
using UnityEngine.InputSystem;

namespace Mirim.World
{
    public sealed partial class Patrol
    {
        [SerializeField] bool autoStartOpening;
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
                var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=Mathf.RoundToInt(Mathf.Clamp(h*.03f,15,34)*size)};
                if(feeds && feeds.LabelFont) style.font=feeds.LabelFont;
                style.normal.textColor=new Color(.94f,.93f,.83f);
                Shade(y*h,h*.075f,.72f);
                GUI.Label(new Rect(0,y*h,w,h*.075f),line,style);
            }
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
            if(beat==Beat.Pickup)
            {
                if(CanTakeTorch()) { Caption("[E]   손전등 집기");return; }
                Caption("경비실 책상 위의 손전등을 챙기세요.",.88f,.86f);
            }
            else if(beat==Beat.Walk && (elapsed<6 || lost>12)) Caption("지하주차장으로 내려가기     ·     [F] 손전등",.88f,.86f);
            else if(beat==Beat.Reveal)
            {
                if(elapsed<2.2f)return;
                Caption("불이 들어왔다. 주민을 확인하자.",.88f,.86f);
            }
            else if(beat>=Beat.Search)
            {
                if(!flashlight.enabled) Caption("[F]   손전등 켜기");
                else if(beat==Beat.Search)
                {
                    if(elapsed<4) Caption("주민    저기요… 불이 나가서 출구를 못 찾겠어요.");
                    else Caption(transform.position.x>5.45f ? "기계실 쪽으로 이동하기" : "손전등으로 주민 확인하기",.88f,.86f);
                }
                else if(beat==Beat.Check)
                {
                    if(elapsed<1.4f)return;
                    Caption("뒤에서 소리가 났다. 주민을 확인하자.",.88f,.86f);
                }
                else if(work>0 || AtPanel())
                {
                    Caption(beat==Beat.Repair ? "[E]   길게 눌러 배전함 점검" : "[E]   길게 눌러 전원 복구");
                    GUI.color=new Color(0,0,0,.78f);
                    GUI.DrawTexture(new Rect(w*.38f,h*.91f,w*.24f,h*.005f),Texture2D.whiteTexture);
                    GUI.color=new Color(.87f,.78f,.52f);
                    GUI.DrawTexture(new Rect(w*.38f,h*.91f,w*.24f*work,h*.005f),Texture2D.whiteTexture);
                    GUI.color=old;
                    return;
                }
                else if(beat==Beat.ResetBreaker) Caption(elapsed<2 ? "주민    저 여기 있어요." : "배전함으로 돌아가 전원 복구하기");
                else Caption(elapsed<2.5f ? "주민    불 좀 켜 주세요. 여기서 기다릴게요." : "기계실 옆 배전함 찾기");
            }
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
            GUI.color=new Color(.86f,.91f,.72f,(lost>12?.88f:.55f)+.09f*Mathf.Sin(Time.time*3));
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
