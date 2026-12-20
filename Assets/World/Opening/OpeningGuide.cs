using UnityEngine;
using UnityEngine.Rendering;

namespace Mirim.World
{
    public sealed partial class Patrol
    {
        LineRenderer courtTrail, garageTrail;
        Material trailInk;
        Camera guideCamera;
        Texture2D pointer, journalInk, nightSeal;
        Font journalFont;
        GUIStyle guideType;
        static readonly Color Gold=new(1,.84f,.51f,1);
        static readonly Color Paper=new(.99f,.99f,.96f,1);

        LineRenderer Trail(string name,params Vector3[] points)
        {
            var line=new GameObject(name).AddComponent<LineRenderer>();
            line.transform.SetParent(opening.panel.parent,false);
            line.transform.rotation=Quaternion.Euler(90,0,0);
            line.useWorldSpace=true;
            line.alignment=LineAlignment.TransformZ;
            line.sharedMaterial=trailInk;
            line.shadowCastingMode=ShadowCastingMode.Off;
            line.receiveShadows=false;
            line.textureMode=LineTextureMode.Tile;
            line.widthMultiplier=.48f;
            line.positionCount=points.Length;
            line.SetPositions(points);
            line.enabled=false;
            return line;
        }

        void CreateGuide()
        {
            guideCamera=eye.GetComponent<Camera>();
            trailInk=new Material(Resources.Load<Shader>("PatrolTrail"));
            courtTrail=Trail("S1 approach",new(-6.5f,.063f,-20.7f),new(-6.5f,.063f,-14.25f),
                new(-6.36f,.063f,-13.94f),new(-6.05f,.063f,-13.8f),new(11.49f,.063f,-13.8f),
                new(11.82f,.063f,-13.94f),new(11.96f,.063f,-14.25f),new(11.96f,.063f,-15.9f));
            garageTrail=Trail("B1 aisle",new(13.64f,-3.74f,-16.5f),new(13.64f,-3.74f,-14.8f),
                new(13.35f,-3.74f,-14.49f),new(10.4f,-3.74f,-14.49f),new(9.94f,-3.74f,-15.62f),
                new(9.68f,-3.74f,-15.75f),new(4.1f,-3.74f,-15.75f));
            journalInk=ShiftCanvas.Print(false);
            nightSeal=ShiftCanvas.Print(true);
            journalFont=ShiftCanvas.JournalFont(null);
            pointer=new Texture2D(48,36,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            for(int y=0;y<36;y++)
                for(int x=0;x<48;x++)
                    pointer.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01((y+.5f)*.66f+.45f-Mathf.Abs(x-23.5f))));
            pointer.Apply(false,true);
        }

        void UpdateTrails()
        {
            var p=transform.position;
            bool stair=p.x>11 && p.x<14.6f && p.z< -16;
            courtTrail.enabled=beat==Beat.Walk && p.y>-.25f && !stair;
            garageTrail.enabled=p.y< -3.18f && (beat==Beat.Walk || beat>=Beat.Search && beat<=Beat.ResetBreaker && p.x>5.45f);
        }

        void ClearGuide()
        {
            if(courtTrail)Destroy(courtTrail.gameObject);
            if(garageTrail)Destroy(garageTrail.gameObject);
            if(trailInk)Destroy(trailInk);
            if(pointer)Destroy(pointer);
            if(journalInk)Destroy(journalInk);
            if(nightSeal)Destroy(nightSeal);
            if(journalFont)Destroy(journalFont);
            guideType=null;
        }

        void GuideText(out string goal,out string detail)
        {
            Vector3 p=transform.position;
            if(beat==Beat.Visit) {goal="경비실 방문객";detail="주민의 이야기를 들어 보세요.";return;}
            if(beat==Beat.Pickup)
            {
                goal="손전등을 챙기세요";
                detail=CanTakeTorch() ? "E 키를 눌러 집습니다." : "경비실 책상 위에 있습니다.";
                return;
            }
            if(beat==Beat.Walk)
            {
                if(garageTrail.enabled) {goal="계단을 나와 왼쪽으로";detail="노란 선을 따라가세요.";return;}
                if(courtTrail.enabled)
                {
                    goal="지하주차장으로";
                    detail=p.z< -19.9f && p.x< -4 ? "경비실 문을 나서면 노란 선이 보입니다." : "노란 선을 따라 입구까지 이동하세요.";
                    return;
                }
                goal="지하 1층 계단";
                detail=waypoint==5 ? "계단참에서 왼쪽으로 돌아 내려가세요." : "계단을 내려가면 왼쪽으로 가세요.";
            }
            else if(beat==Beat.Search && garageTrail.enabled)
            {
                goal="기계실로 가는 길";
                detail="계단에서 나와 왼쪽으로 가세요.";
            }
            else if(beat==Beat.Search || beat==Beat.Check)
            {
                goal=beat==Beat.Search ? "주민을 찾으세요" : "뒤에서 난 소리";
                detail=beat==Beat.Search ? "손전등으로 주민을 잠시 비추세요." : "뒤돌아 주민에게 손전등을 비추세요.";
            }
            else if(beat==Beat.Reveal)
            {
                goal="전원 복구 완료";detail="뒤돌아 주민을 확인하세요.";return;
            }
            else
            {
                goal=beat==Beat.Repair ? "기계실 옆 배전함 점검" : "배전함 전원 올리기";
                detail=AtPanel() ? "E 키를 길게 누르세요." : "기계실 문 오른쪽에 있습니다.";
            }
            if(!flashlight.enabled)detail="F 키로 손전등을 켜세요.";
        }

        void GuideBox(Rect rect, Color color)
        {
            GUI.color=color;
            GUI.DrawTexture(rect,Texture2D.whiteTexture);
            GUI.color=Color.white;
        }
        void GuideLabel(Rect rect,string text,int size,Color color,TextAnchor align=TextAnchor.MiddleLeft)
        {
            guideType.fontSize=size;
            guideType.alignment=align;
            guideType.normal.textColor=color;
            guideType.normal.textColor=new Color(0,0,0,.96f);
            var shade=rect;shade.y+=Mathf.Max(1,size*.07f);
            GUI.Label(shade,text,guideType);
            guideType.normal.textColor=color;
            GUI.Label(rect,text,guideType);
        }

        void DrawMarker(Vector3 point,string label,float scale)
        {
            Vector3 screen=guideCamera.WorldToScreenPoint(point);
            if(screen.z<=0 || screen.x<0 || screen.x>Screen.width || screen.y<0)return;
            float x=screen.x, y=Mathf.Max(52*scale,Screen.height-screen.y)-4*scale*Mathf.Sin(Time.time*3);
            bool active=beat==Beat.Pickup ? CanTakeTorch() : beat!=Beat.Walk && AtPanel();
            float width=(active?108:78)*scale;
            x=Mathf.Clamp(x,width/2+6*scale,Screen.width-width/2-6*scale);
            // Keep the label clear of the fixed night log in the upper left.
            if(x-width/2<370*scale) y=Mathf.Max(y,201*scale);
            var box=new Rect(x-width/2,y-47*scale,width,28*scale);
            GUI.color=new Color(0,0,0,.76f);
            GUI.DrawTexture(new Rect(box.x-10*scale,box.y-4*scale,width+36*scale,36*scale),journalInk);
            GUI.color=Color.white;
            if(active)
            {
                GuideBox(new Rect(box.x+9*scale,box.y+4*scale,21*scale,20*scale),Paper);
                guideType.fontSize=Mathf.RoundToInt(14*scale);
                guideType.normal.textColor=Color.black;
                guideType.alignment=TextAnchor.MiddleCenter;
                GUI.Label(new Rect(box.x+9*scale,box.y+3*scale,21*scale,20*scale),"E",guideType);
                box.x+=15*scale;
            }
            GuideLabel(box,label,Mathf.RoundToInt(16*scale),Paper,TextAnchor.MiddleCenter);
            if(work>0) GuideBox(new Rect(x-48*scale,y-20*scale,96*scale*work,2*scale),Gold);
            GUI.color=Color.black;
            GUI.DrawTexture(new Rect(x-10*scale,y-13*scale,20*scale,16*scale),pointer);
            GUI.color=Gold;
            GUI.DrawTexture(new Rect(x-8*scale,y-13*scale,16*scale,12*scale),pointer);
            GUI.color=Color.white;
        }

        void DrawGuide()
        {
            if(Event.current.type!=EventType.Repaint || beat>=Beat.Stare)return;
            var old=GUI.color;
            GUI.color=Color.white;
            guideType??=new GUIStyle(GUI.skin.label){padding=new RectOffset(),wordWrap=false,clipping=TextClipping.Clip};
            if(feeds && feeds.LabelFont)guideType.font=feeds.LabelFont;
            float scale=Mathf.Clamp(Mathf.Min(Screen.width/1280f,Screen.height/720f),.76f,2.6f);
            if(beat==Beat.Pickup)DrawMarker(opening.torch.position+Vector3.up*.075f,"손전등",scale);
            if(beat==Beat.Repair || beat==Beat.ResetBreaker)
                DrawMarker(opening.panel.position+new Vector3(0,.54f,.15f),"배전함",scale);
            if(beat==Beat.Walk && courtTrail.enabled && transform.position.x>2)
                DrawMarker(new Vector3(11.96f,2.22f,-15.95f),"B1 입구",scale);
            GuideText(out var goal,out var detail);
            float y=10*scale;
            Rect At(float a,float b,float width,float height)=>new(a*scale,y+b*scale,width*scale,height*scale);
            GUI.DrawTexture(At(0,0,422,143),journalInk);
            var matrix=GUI.matrix;
            GUIUtility.RotateAroundPivot(-4,new Vector2(48*scale,y+36*scale));
            GUI.DrawTexture(At(27,26,42,23),nightSeal);
            GUI.matrix=matrix;
            GuideLabel(At(79,23,270,26),"지하주차장 정전",Mathf.RoundToInt(15*scale),new Color(.92f,.85f,.72f));
            GuideBox(At(29,55,273,1),new Color(.88f,.83f,.72f,.39f));
            var regular=guideType.font;
            if(journalFont) guideType.font=journalFont;
            GuideLabel(At(28,60,355,35),goal,Mathf.RoundToInt(24*scale),Paper);
            guideType.font=regular;
            GuideLabel(At(30,96,355,26),detail,Mathf.RoundToInt(16*scale),Paper);
            GUI.color=old;
        }
    }
}
