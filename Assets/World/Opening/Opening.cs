using UnityEngine;
using UnityEngine.InputSystem;

namespace Mirim.World
{
    public sealed partial class Patrol
    {
        [SerializeField] bool autoStartOpening;
        bool started;
        OpeningScene opening;
        enum Beat { Visit, Pickup, Walk, Search, Stare, Rush, Blackout, Wake }
        Beat beat;
        float elapsed, gaze, knock, lost;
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
            if (!cast || !cast.face || !cast.resident) { Debug.LogError("Missing OpeningCast"); return; }
            started=true;
            opening=new OpeningScene(cast,eye);
            savedLight=flashlight.enabled;
            flashlight.enabled=false;
            station=null; bin=null; seatPrompt=false;
            shift.SetOpening(true);
            Place(Booth,Quaternion.identity);
            waypoint=0; gaze=knock=0;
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

        bool OpeningInput(Keyboard keys)
        {
            if(opening==null && (autoStartOpening && !started || keys.digit1Key.wasPressedThisFrame || keys.numpad1Key.wasPressedThisFrame))
                BeginOpening();
            if(opening==null) return false;
            var o=opening;
            float dt=Time.deltaTime;
            elapsed+=dt;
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
                if(elapsed>=13)
                {
                    o.visitor.SetActive(false);
                    Place(Booth,Quaternion.Euler(0,180,0));
                    pitch=29;eye.localRotation=Quaternion.Euler(pitch,0,0);
                    Next(Beat.Pickup);
                }
                return true;
            }
            if(beat==Beat.Pickup)
            {
                aimPoint=o.torch.position;
                if(Vector3.Distance(p,aimPoint)<2.3f && keys.eKey.wasPressedThisFrame)
                {
                    o.torch.gameObject.SetActive(false);
                    flashlight.enabled=true;Next(Beat.Walk);
                }
                return false;
            }
            if(beat==Beat.Walk || beat==Beat.Search)
            {
                if(keys.fKey.wasPressedThisFrame) flashlight.enabled=!flashlight.enabled;
                bool underground=p.y < -3.25f && (p.z > -16 || p.x < 10.9f || p.x>14.7f);
                if(underground && beat==Beat.Walk && (p.z> -14.7f || p.x<10.9f || p.x>14.7f)) { Next(Beat.Search);knock=4; }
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
                Vector3 toFace=o.FacePoint-eye.position;
                bool visible=toFace.magnitude<4.6f && Vector3.Angle(eye.forward,toFace)<11 &&
                    !Physics.Linecast(eye.position,o.FacePoint,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
                gaze=visible && flashlight.enabled ? gaze+dt : Mathf.Max(0,gaze-2*dt);
                float distance=Vector3.Distance(eye.position,o.panel.position);
                if(distance<2.1f && keys.eKey.wasPressedThisFrame) {o.OpenBox(); knock=0;}
                knock-=dt;
                if(knock<=0 && gaze<.1f) {o.Sound(0,o.FacePoint); knock=8;}
                aimPoint=distance<2.6f || elapsed>38 ? o.FacePoint:o.panel.position;
                if(gaze>=3)
                {
                    turnFrom=o.face.rotation;
                    Next(Beat.Stare);
                }
                return false;
            }
            if(beat==Beat.Stare)
            {
                o.face.rotation=Quaternion.Slerp(turnFrom,Quaternion.LookRotation(eye.position-o.FacePoint),Mathf.SmoothStep(0,1,elapsed/.9f));
                if(elapsed>1 && Vector3.Angle(eye.forward,o.FacePoint-eye.position)>75 && !o.running)
                {
                    o.running=true;o.Sound(1,o.FacePoint);
                }
                if(elapsed>=3)
                {
                    flashlight.enabled=false;
                    launch=o.face.position;Next(Beat.Rush);
                }
                return false;
            }
            if(beat==Beat.Rush)
            {
                float t=Mathf.Clamp01((elapsed-.13f)/.32f);
                o.face.rotation=Quaternion.LookRotation(-eye.forward,eye.up);
                var end=eye.position+eye.forward*.265f-eye.up*.076f;
                o.face.position=Vector3.Lerp(launch,end,t*t);
                o.fill.transform.position=eye.position;
                o.fill.intensity=t*1.45f;
                if(elapsed>.51f) {o.Sound(2,eye.position);Next(Beat.Blackout);}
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
                    Caption(elapsed<5 ? "주민    경비 아저씨, 잠시만요." : elapsed<8 ? "주민    지하주차장에 불이 하나도 안 들어와요." : "주민    계단 내려가서 왼쪽에 있는 배선함 좀 봐 주세요.");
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
            if(beat>=Beat.Stare) {if(beat==Beat.Rush && elapsed<.13f) Shade(0,h,1);return;}
            GUI.DrawTexture(new Rect(w/2-1,h/2-1,3,3),Texture2D.whiteTexture);
            bool near=Vector3.Distance(eye.position,opening.panel.position)<2.1f;
            if(beat==Beat.Pickup) Caption(Vector3.Distance(transform.position,aimPoint)<2.3f ? "[E]   책상 위 손전등 집기" : "경비실 책상으로 돌아가기");
            else if(beat==Beat.Walk && (elapsed<6 || lost>12)) Caption("지하주차장으로 내려가기     ·     [F] 손전등",.88f,.86f);
            else if(beat==Beat.Search && gaze<.1f)
            {
                if(!flashlight.enabled) Caption("[F]   손전등 켜기");
                else if(near) Caption(opening.opened ? "차 안에서 소리가 난다." : "[E]   배선함 확인");
                else if(elapsed<5) Caption("배선함 찾기    ·    기계실 옆",.88f,.86f);
            }
            if(beat==Beat.Search && (gaze>0 || elapsed<18 && !near)) return;
            Vector3 local=transform.InverseTransformPoint(aimPoint);
            float angle=Mathf.Atan2(local.x,local.z)*Mathf.Rad2Deg;
            if(Mathf.Abs(angle)<13 && lost<12) return;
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
