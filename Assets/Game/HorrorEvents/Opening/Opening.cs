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
        Vector3 Booth => layout.booth;
        Vector3[] PathToB1 => layout.openingRoute;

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
            if(opening==null && (autoStartOpening && !started || PreviewShortcuts.StartOpening(keys)))
                BeginOpening();
            if(opening==null) return false;
            var o=opening;
            float dt=Time.deltaTime;
            elapsed+=dt;
            if(beat<Beat.Blackout)o.Adapt(eye.position.y);
            UpdateTrails();
            var p=transform.position;
            if(PreviewShortcuts.StopOpening(keys) || p.y < -6.5f)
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
            if (beat >= Beat.Walk && beat <= Beat.Reveal) return TickBreaker(o, keys, p, dt);
            return TickOpeningScare(o);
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
                if(elapsed>1.1f) Caption("책상 위에 누군가의 일지가 펼쳐져 있다.");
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
