using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Mirim.World
{
    public sealed class PatrolFeeds : MonoBehaviour
    {
        public Renderer[] panels;
        // Pairs share a patrol task. Positions are in MirimV4 world space.
        static readonly Vector3[] mounts = {
            new(10,-.85f,-17.8f), new(3.35f,-.6f,-14),
            new(-8.9f,3.05f,19.2f), new(8.7f,2.92f,-16.65f),
            new(-4.5f,3.4f,-15.5f), new(-2,4,14)
        };
        static readonly Vector2[] angles = {
            new(16,-34), new(29,-143), new(29,-54), new(24,-158), new(24,-153), new(15,166)
        };
        static readonly string[] labels = {
            "지하주차장", "기계실 출입문", "102동 102호", "분리수거장", "경비실 입구", "놀이터"
        };
        static readonly string[] fallback = {
            "B1 PARKING", "MACHINE ROOM", "102 / 102", "RECYCLING", "GUARD POST", "PLAYGROUND"
        };
        readonly RenderTexture[] images = new RenderTexture[6];
        Camera cameraHead, eye;
        Font font;
        public Font LabelFont => font;
        bool korean, refresh, leaving;
        float next, blend, originalFov;
        int index, zoom=-1;
        Vector3 originalPosition, from;
        Quaternion originalRotation, rotation;
        public bool Watching => eye != null;

        // Six live channels share one staggered rendering camera.
        Renderer[] original;
        GameObject wall;
        Material edge, trim, diode;
        void BuildWall()
        {
            original=panels;
            wall=new GameObject("Security monitors");
            wall.transform.SetParent(transform,false);
            edge=new Material(Shader.Find("Universal Render Pipeline/Lit")){color=new Color(.058f,.071f,.084f)};
            trim=new Material(edge){color=new Color(.22f,.24f,.25f)};
            diode=new Material(Shader.Find("Universal Render Pipeline/Unlit")){color=new Color(.24f,.95f,.72f)};
            void Bar(Vector3 at,Vector3 size,Material mat){
                var obj=GameObject.CreatePrimitive(PrimitiveType.Cube);
                var col=obj.GetComponent<Collider>();col.enabled=false;Destroy(col);
                obj.transform.SetParent(wall.transform,false);
                obj.transform.localPosition=at;obj.transform.localScale=size;
                obj.GetComponent<Renderer>().sharedMaterial=mat;
            }
            var monitors=new Renderer[6];
            for(int i=0;i<6;i++){
                float x=(1-i%3)*.535f,y=i<3?1.491f:1.152f;
                Bar(new Vector3(x,y-.008f,-.047f),new Vector3(.529f,.332f,.065f),edge);
                Bar(new Vector3(x,y-.155f,-.012f),new Vector3(.515f,.033f,.009f),edge);
                Bar(new Vector3(x-.233f,y-.156f,-.006f),new Vector3(.012f,.004f,.003f),diode);
                if(i<3)Bar(new Vector3(x,1.32f,-.088f),new Vector3(.034f,.478f,.025f),trim);
                var panel=GameObject.CreatePrimitive(PrimitiveType.Quad);
                var collider=panel.GetComponent<Collider>();collider.enabled=false;Destroy(collider);
                panel.transform.SetParent(wall.transform,false);
                panel.transform.localPosition=new Vector3(x,y+.004f,-.012f);
                panel.transform.localRotation=Quaternion.Euler(0,180,0);
                panel.transform.localScale=new Vector3(.508f,.28575f,1);
                monitors[i]=panel.GetComponent<Renderer>();
                monitors[i].sharedMaterial=original[0].sharedMaterial;
                var id=new GameObject("Camera label").AddComponent<TextMesh>();
                id.transform.SetParent(wall.transform,false);
                id.transform.localPosition=new Vector3(x,y-.155f,-.005f);
                id.transform.localRotation=Quaternion.Euler(0,180,0);
                id.anchor=TextAnchor.MiddleCenter;
                if(korean){id.font=font;id.GetComponent<Renderer>().sharedMaterial=font.material;}
                id.fontSize=56;id.characterSize=.0042f;
                id.color=new Color(.84f,.94f,.92f);
                id.text="0"+(i+1)+"   "+(korean?labels[i]:fallback[i]);
            }
            foreach(var panel in original)panel.enabled=false;
            panels=monitors;
            var block=new MaterialPropertyBlock();
            for(int i=0;i<panels.Length;i++){
                block.SetTexture("_BaseMap",images[i]);
                panels[i].SetPropertyBlock(block);
            }
            zoom=-1;index=0;refresh=true;
        }
        void OnEnable()
        {
            cameraHead = new GameObject("Security video"){hideFlags=HideFlags.HideAndDontSave}.AddComponent<Camera>();
            cameraHead.enabled=false;
            cameraHead.fieldOfView=56;
            cameraHead.aspect=16f/9;
            cameraHead.nearClipPlane=.06f;
            cameraHead.farClipPlane=62;
            var data=cameraHead.GetUniversalAdditionalCameraData();
            data.renderShadows=false;
            data.renderPostProcessing=false;
            for(int i=0;i<6;i++){
                images[i]=new RenderTexture(768,432,24);
                images[i].Create();

            }
            font=Font.CreateDynamicFontFromOSFont(new[]{"Malgun Gothic","Apple SD Gothic Neo","Noto Sans CJK KR"},22);
            korean=font && font.HasCharacter('경');
            BuildWall();
        }

        public bool CanSit(Transform view)
        {
            var chair=transform.TransformPoint(0,.65f,.782f);
            var offset=view.position-chair;
            if(offset.y<.48f || offset.y>1.25f || offset.z<-.12f ||
               offset.x*offset.x+offset.z*offset.z>1.96f)return false;
            // Restrict the prompt to the central seat and monitor area.
            Vector3 forward=transform.InverseTransformDirection(view.forward);
            if(forward.z>=-.18f || forward.y>.12f)return false;
            float depth=Vector3.Dot(offset,transform.forward);
            float across=Vector3.Dot(offset,transform.right)+forward.x*depth/-forward.z;
            return Mathf.Abs(across)<.43f && Vector3.Dot(view.forward,(chair+Vector3.up*.34f-view.position).normalized)>.48f;
        }

        public void Sit(Transform view)
        {
            if(Watching || !CanSit(view))return;
            eye=view.GetComponent<Camera>();
            originalPosition=view.localPosition;
            originalRotation=view.localRotation;
            originalFov=eye.fieldOfView;
            from=view.position;
            rotation=view.rotation;
            leaving=false;
            zoom=-1;
            blend=0;
            refresh=true;
        }

        public void Controls(Keyboard keys,Mouse mouse)
        {
            if(leaving)return;
            if(keys.eKey.wasPressedThisFrame || keys.escapeKey.wasPressedThisFrame){
                leaving=true;
                return;
            }
            float wheel=mouse==null?0:mouse.scroll.ReadValue().y;
            for(int i=0;i<6;i++)if(keys[(Key)((int)Key.Digit1+i)].wasPressedThisFrame)zoom=zoom==i?-1:i;
            if(keys.aKey.wasPressedThisFrame||keys.leftArrowKey.wasPressedThisFrame||wheel>0)zoom=zoom<0?5:(zoom+5)%6;
            if(keys.dKey.wasPressedThisFrame||keys.rightArrowKey.wasPressedThisFrame||wheel<0)zoom=(zoom+1)%6;
            if(keys.spaceKey.wasPressedThisFrame)zoom=-1;
        }

        public void Restore()
        {
            if(!eye)return;
            eye.transform.localPosition=originalPosition;
            eye.transform.localRotation=originalRotation;
            eye.fieldOfView=originalFov;
            eye=null;
            zoom=-1;
        }

        void LateUpdate()
        {
            if(Watching){
                blend=Mathf.Clamp01(blend+Time.unscaledDeltaTime*(leaving ? -1.65f : 1.34f));
                // Approach first, then lower the eyes and settle into the seat.
                float approach=Mathf.SmoothStep(0,1,blend/.76f);
                float lower=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.22f,.91f,blend));
                float settle=Mathf.Sin(Mathf.PI*Mathf.InverseLerp(.69f,1f,blend));
                float t=Mathf.SmoothStep(0,1,blend);
                var mid=(panels[0].bounds.center+panels[panels.Length-1].bounds.center)*.5f;
                var seat=transform.TransformPoint(0,1.226f,.747f);
                var target=zoom<0?mid:panels[zoom].bounds.center;
                if(zoom>=0)seat.x+=.78f*(target.x-seat.x);
                float halfWidth=zoom<0 ? .89f : .335f;
                float fov=2*Mathf.Rad2Deg*Mathf.Atan(Mathf.Max(zoom<0?.462f:.225f,halfWidth/eye.aspect)/Vector3.Distance(target,seat));
                var position=Vector3.Lerp(from,seat,approach);
                position.y=Mathf.Lerp(from.y,seat.y,lower)-.022f*settle;
                position-=transform.forward*(.045f*Mathf.Sin(Mathf.PI*lower));
                eye.transform.position=blend>.99f ? Vector3.Lerp(eye.transform.position,position,1-Mathf.Exp(-13*Time.unscaledDeltaTime)) : position;
                var aim=Quaternion.LookRotation(target-seat);
                var pose=Quaternion.Slerp(rotation,aim,t)*Quaternion.Euler(2.5f*Mathf.Sin(Mathf.PI*lower),0,0);
                float ease=1-Mathf.Exp(-17*Time.unscaledDeltaTime);
                eye.transform.rotation=Quaternion.Slerp(eye.transform.rotation,pose,leaving ? Mathf.Max(ease,1-t) : ease);
                float focus=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.24f,1f,blend));
                eye.fieldOfView=Mathf.Lerp(eye.fieldOfView,Mathf.Lerp(originalFov,fov,focus),leaving ? Mathf.Max(ease,1-focus) : ease);
                if(leaving && blend<=0)Restore();
            }
            var viewer=Camera.main;
            if(!viewer || (viewer.transform.position-transform.position).sqrMagnitude>36)return;
            if(!refresh && Time.unscaledTime<next)return;
            // MirimV4 uses a camera background for its night sky, not the project skybox.
            cameraHead.clearFlags=viewer.clearFlags;
            cameraHead.backgroundColor=viewer.backgroundColor;
            next=Time.unscaledTime+(Watching ? .025f : .041f);
            int count=refresh?panels.Length:1;
            refresh=false;
            for(int i=0;i<count;i++){
                int id=index;
                cameraHead.transform.SetPositionAndRotation(mounts[id],Quaternion.Euler(angles[id].x,angles[id].y,0));
                // The entrance looks through the window onto these same displays.
                if(id==4)foreach(var screen in panels)screen.forceRenderingOff=true;
                try{
                    RenderPipeline.SubmitRenderRequest(cameraHead,new UniversalRenderPipeline.SingleCameraRequest{destination=images[index]});
                }finally{
                    if(id==4)foreach(var screen in panels)screen.forceRenderingOff=false;
                }
                index=(index+1)%panels.Length;
            }
        }

        public void Draw(bool seated)
        {
            if(Event.current.type!=EventType.Repaint)return;
            float scale=Mathf.Clamp(Mathf.Min(Screen.width/1200f,Screen.height/700f),.58f,2);
            var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=Mathf.RoundToInt(17*scale)};
            if(korean)style.font=font;
            void Tag(float x,float y,float width,string text,bool active){
                Rect box=new Rect(x-width*scale/2,y,width*scale,34*scale);
                var old=GUI.color;
                GUI.color=new Color(.025f,.067f,.075f,.94f);
                GUI.DrawTexture(box,Texture2D.whiteTexture);
                GUI.color=active?new Color(.45f,.96f,.78f):Color.white;
                GUI.DrawTexture(new Rect(box.x,box.y,3*scale,box.height),Texture2D.whiteTexture);
                style.normal.textColor=Color.white;
                GUI.Label(box,text,style);
                GUI.color=old;
            }
            string line=seated
                ? (korean?"1 ~ 6   개별 확대       A / D   전환       SPACE   전체       E / ESC   일어나기":"1-6   ZOOM      A/D   NEXT      SPACE   ALL      E / ESC   EXIT")
                : (korean?"[ E ]    앉아서 CCTV 보기":"[ E ]    SIT AND VIEW CCTV");
            Tag(Screen.width*.5f,Screen.height-76*scale,seated?760:275,line,false);
        }

        void OnDisable()
        {
            Restore();
            if(original!=null){panels=original;foreach(var p in panels)if(p)p.enabled=true;}
            if(wall)Destroy(wall);
            if(edge)Destroy(edge);
            if(trim)Destroy(trim);
            if(diode)Destroy(diode);
            if(font)Destroy(font);
            if(cameraHead)Destroy(cameraHead.gameObject);
            for(int i=0;i<2;i++){
                if(panels[i])panels[i].SetPropertyBlock(null);
            }
            for(int i=0;i<6;i++){
                if(images[i]){images[i].Release();Destroy(images[i]);}
            }
        }
    }
}
