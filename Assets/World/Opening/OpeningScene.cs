using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;
using static UnityEngine.Object;

namespace Mirim.World
{
    internal sealed class OpeningScene
    {
        readonly GameObject root=new("Opening • blackout");
        readonly GameObject garage=new("Temporary garage props");
        readonly List<Light> lights=new();
        readonly List<Renderer> tubes=new();
        public readonly OpeningAudio effects;
        readonly Transform lid;
        readonly Volume blackout;
        readonly List<(Light source,float power)> spill=new();
        readonly float reflections=RenderSettings.reflectionIntensity;
        readonly float ambient=RenderSettings.ambientIntensity;
        readonly Color sky=RenderSettings.ambientSkyColor,ground=RenderSettings.ambientGroundColor,horizon=RenderSettings.ambientEquatorColor;
        float lastWeight=0;
        readonly Light beam;
        readonly float beamPower;
        public readonly Transform figure;
        public float Gain {get; private set;}=1;
        public void Adapt(float height)
        {
            if(powered)return;
            float weight=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.3f,-1.95f,height));
            if(weight==lastWeight)return;
            lastWeight=weight;
            foreach(var (source,power) in spill)if(source)source.intensity=power*(1-weight);
            RenderSettings.reflectionIntensity=reflections*(1-weight);
            RenderSettings.ambientIntensity=ambient*(1-weight);
            RenderSettings.ambientSkyColor=Color.Lerp(sky,Color.black,weight);
            RenderSettings.ambientEquatorColor=Color.Lerp(horizon,Color.black,weight);
            RenderSettings.ambientGroundColor=Color.Lerp(ground,Color.black,weight);
            blackout.weight=weight;
            Gain=Mathf.Pow(2,1.25f*weight);
            if(beam)beam.intensity=beamPower*Gain*(1+weight*.35f);
        }
        readonly Animator animator;
        readonly AudioSource audio;
        public readonly GameObject visitor,book;
        public readonly Transform torch,panel,face;
        public readonly Light fill;
        public readonly GameObject stranded;
        readonly Transform[] switches=new Transform[6];
        readonly List<(Transform joint,Quaternion bind,float swing,float side,bool knee)> limbs=new();
        public bool powered { get; private set; }
        public Vector3 WitnessPoint=>stranded.transform.position+Vector3.up*1.44f;
        public Vector3 FacePoint=>face.position+Vector3.up*.079f;
        static readonly Color Ink=new(.055f,.064f,.067f),Steel=new(.33f,.39f,.38f),Paint=new(.27f,.33f,.36f),Amber=new(.94f,.59f,.08f);

        static Transform Part(Transform parent,string name,Vector3 p,Vector3 size,Color color,bool solid=false,PrimitiveType type=PrimitiveType.Cube)
        {
            var go=GameObject.CreatePrimitive(type);
            go.name=name;
            var t=go.transform;t.SetParent(parent,false);t.localPosition=p;t.localScale=size;
            var c=go.GetComponent<Collider>();
            if(!solid) { c.enabled=false;Destroy(c); }
            var props=new MaterialPropertyBlock();
            props.SetColor("_BaseColor",color);props.SetColor("_Color",color);
            go.GetComponent<Renderer>().SetPropertyBlock(props);
            return t;
        }
        static Transform Group(Transform parent,string name,Vector3 p)
        {
            var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=p;return t;
        }

        public OpeningScene(OpeningCast cast,Transform eye,Light flashlight)
        {
            garage.transform.SetParent(root.transform);
            beam=flashlight;
            beamPower=beam.intensity;
            blackout=garage.AddComponent<Volume>();
            blackout.isGlobal=true;
            blackout.priority=500;
            blackout.weight=0;
            blackout.profile.Add<ColorAdjustments>().postExposure.Override(-1.25f);
            blackout.profile.Add<Bloom>().intensity.Override(0);
            foreach(var l in FindObjectsByType<Light>())
                if(l.gameObject.scene==eye.gameObject.scene && l.enabled && l.type!=LightType.Directional && l.transform.position.y<-.15f && !l.transform.IsChildOf(eye))
                {lights.Add(l);l.enabled=false;}
            foreach(var l in FindObjectsByType<Light>())
                if(l.gameObject.scene==eye.gameObject.scene && l.enabled && !l.transform.IsChildOf(eye))
                    spill.Add((l,l.intensity));
            foreach(var r in FindObjectsByType<MeshRenderer>())
                if(r.gameObject.scene==eye.gameObject.scene && r.enabled && r.name.StartsWith("B1-Garage_Art_Tube")) {tubes.Add(r);r.enabled=false;}
            visitor=Instantiate(cast.resident,root.transform);
            animator=visitor.GetComponentInChildren<Animator>();
            Visit(0);
            torch=Group(root.transform,"Flashlight",new(-6.05f,.847f,-22.34f));
            Part(torch,"Grip",Vector3.zero,new(.055f,.096f,.055f),Ink,false,PrimitiveType.Cylinder).localEulerAngles=new(90,0,0);
            Part(torch,"Bezel",new(0,0,.1f),new(.083f,.036f,.083f),Amber,false,PrimitiveType.Cylinder).localEulerAngles=new(90,0,0);
            Part(torch,"Lens",new(0,0,.14f),new(.066f,.006f,.066f),Color.white,false,PrimitiveType.Cylinder).localEulerAngles=new(90,0,0);
            book=Group(root.transform,"Log",new(-6.08f,.833f,-22.33f)).gameObject;
            Part(book.transform,"Binding",Vector3.zero,new(.33f,.035f,.23f),Ink);
            foreach(int s in new[]{-1,1}) {
                Part(book.transform,"Page",new(.08f*s,.021f,0),new(.151f,.012f,.22f),new(.81f,.73f,.57f));
                for(int i=0;i<7;i++) Part(book.transform,"Writing",new(.08f*s,.028f,.072f-i*.021f),new(.105f,.002f,.003f),Steel);
            }
            Part(book.transform,"Seal",new(.07f,.034f,0),new(.065f,.004f,.165f),Amber).localEulerAngles=new(0,13,0);
            book.SetActive(false);

            var spot=new Vector3(4.14f,-3.79f,-12.1f);
            stranded=Instantiate(cast.body,spot,Quaternion.Euler(0,148,0),garage.transform);
            stranded.name="Stranded resident";
            figure=Group(garage.transform,"Apparition",spot);
            figure.localRotation=Quaternion.Euler(0,76,0);
            var body=Instantiate(cast.body,figure);
            var rig=body.GetComponentInChildren<Animator>();
            if(rig)rig.enabled=false;
            foreach(var r in body.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                r.enabled=r.name=="Skin" || r.name=="Jacket" || r.name=="Sneakers";
                if(!r.enabled)continue;
                var props=new MaterialPropertyBlock();
                props.SetColor("_BaseColor",r.name=="Skin"?new Color(.77f,.82f,.96f):new Color(.46f,.49f,.55f));
                r.SetPropertyBlock(props);
            }
            Transform skull=null;
            foreach(var bone in body.GetComponentsInChildren<Transform>())
            {
                if(bone.name.EndsWith("UpperLeg") || bone.name.EndsWith("LowerLeg") || bone.name.EndsWith("UpperArm"))
                {
                    bool knee=bone.name.EndsWith("LowerLeg");
                    limbs.Add((bone,bone.localRotation,bone.name.EndsWith("Arm")?44f:-38f,bone.name.StartsWith("Left")?1:-1,knee));
                }
                if(bone.name=="Head") skull=bone;
                if(bone.name=="Spine" || bone.name=="Chest")
                    bone.rotation=Quaternion.AngleAxis(8,figure.right)*bone.rotation;
                if(bone.name=="RightShoulder")bone.position-=Vector3.up*.055f;
                if(bone.name=="RightUpperArm" || bone.name=="LeftUpperArm")
                    bone.rotation=Quaternion.AngleAxis(-13,figure.right)*bone.rotation;
                if(bone.name=="LeftUpperArm")bone.localScale=new(1,1.16f,1);
                if(bone.name=="RightUpperArm")bone.localScale=new(1,1.27f,1);
                if(bone.name=="Neck")bone.localScale=new(1,1.23f,1);
            }
            skull.localScale=Vector3.one*.001f;
            face=Instantiate(cast.face,figure).transform;
            face.position=skull.position+figure.forward*.018f-Vector3.up*.047f;
            face.localRotation=Quaternion.Euler(23,-5,-14);
            figure.gameObject.SetActive(false);
            fill=Group(garage.transform,"Impact",face.position).gameObject.AddComponent<Light>();
            fill.range=.7f;fill.intensity=0;fill.color=new(.72f,.81f,1);
            panel=Group(garage.transform,"B1 Power",new(4.1f,-2.34f,-16.91f));
            Part(panel,"Case",Vector3.zero,new(.72f,.93f,.15f),Steel,true);
            Part(panel,"Fuses",new(0,0,.081f),new(.59f,.68f,.05f),Ink);
            for(int i=0;i<6;i++)
            {
                float x=-.22f+i*.089f;
                Part(panel,"Breaker",new(x,.09f,.127f),new(.078f,.21f,.06f),Color.white);
                switches[i]=Part(panel,"Switch",new(x,.05f,.17f),new(.058f,.06f,.048f),i==5?Amber:Ink);
                Part(panel,"Lead",new(x,-.14f,.13f),new(.017f,.107f,.017f),i%2==0?Amber:Paint,false,PrimitiveType.Cylinder);
            }
            lid=Group(panel,"Hinge",new(.36f,0,.14f));
            Part(lid,"Cover",new(-.36f,0,0),new(.7f,.89f,.025f),Paint);
            Part(lid,"Caution",new(-.36f,.12f,.02f),new(.24f,.24f,.015f),Amber).localEulerAngles=new(0,0,45);
            Part(lid,"Latch",new(-.61f,-.1f,.03f),new(.05f,.19f,.07f),Ink);
            for(int i=0;i<3;i++) Part(panel,"Conduit",new(-.15f+i*.15f,1.17f,0),new(.055f,.76f,.055f),Steel,false,PrimitiveType.Cylinder);
            effects=new OpeningAudio(stranded.transform,figure,panel);
            audio=Group(root.transform,"Impact",Vector3.zero).gameObject.AddComponent<AudioSource>();
            audio.playOnAwake=false;
            audio.clip=SynthesizeImpact();
            audio.volume=.47f;
        }

        float departure;
        public void Depart(float dt)
        {
            if(!visitor.activeSelf)return;
            departure+=dt;
            if(departure<5) Visit(11+departure);
            else visitor.SetActive(false);
        }

        public void Visit(float t)
        {
            float exit=Mathf.Max(0,t-11);
            visitor.transform.SetPositionAndRotation(new(-6.5f+exit*1.5f,0,-19.26f+Mathf.Max(0,3-t)*1.16f+exit),
                Quaternion.Euler(0,180-122*Mathf.Clamp01(exit*3),0));
            if(animator)animator.SetFloat("Speed",t<3||exit>0?1:0);
        }
        public void FocusPanel(bool close)
        {
            beam.intensity=beamPower*Gain*(close?.21f:1+.35f*lastWeight);
        }
        public void Repair(float amount,bool final)
        {
            lid.localRotation=Quaternion.Euler(0,112*(final?1:Mathf.SmoothStep(0,1,amount*3)),0);
            for(int i=0;i<6;i++)
            {
                bool up=i<5 ? final || amount>.34f+i*.135f : final && amount>=1;
                var pos=switches[i].localPosition;
                pos.y=up?.14f:.05f;
                switches[i].localPosition=pos;
            }
        }
        public void Run(float t)
        {
            foreach(var (joint,bind,swing,side,knee) in limbs)
            {
                float phase=side*Mathf.Sin(t*4*Mathf.PI);
                float a=knee ? 59*Mathf.Max(0,-phase) : phase*swing;
                joint.localRotation=bind;
                joint.rotation=Quaternion.AngleAxis(a,figure.right)*joint.rotation;
            }
        }
        public void PowerOn()
        {
            if(powered)return;
            Adapt(2);
            powered=true;
            foreach(var l in lights)if(l)l.enabled=true;
            foreach(var r in tubes)if(r)r.enabled=true;
            lights.Clear();tubes.Clear();spill.Clear();
            stranded.SetActive(false);
            figure.gameObject.SetActive(true);
            // Cold spill from the restored strip above the service aisle.
            var strip=Group(garage.transform,"Service light",new(4.55f,-1.36f,-13.55f)).gameObject.AddComponent<Light>();
            strip.color=new(.69f,.82f,.91f);strip.range=3.6f;strip.intensity=1.55f;
        }
        public void Restore()
        {
            if(blackout && !powered)Adapt(2);
            if(blackout && blackout.HasInstantiatedProfile())
            {
                var profile=blackout.profile;
                foreach(var effect in profile.components) if(effect)Destroy(effect);
                Destroy(profile);
                blackout.profile=null;
            }
            spill.Clear();
            if(garage)garage.SetActive(false);
            foreach(var l in lights)if(l)l.enabled=true;
            foreach(var r in tubes)if(r)r.enabled=true;
            lights.Clear();tubes.Clear();
        }
        public void Dispose()
        {
            if(audio && audio.clip)Destroy(audio.clip);
            Restore();if(root){root.SetActive(false);Destroy(root);}
        }
        public void Impact()=>audio.Play();
        static AudioClip SynthesizeImpact()
        {
            const int rate=24000;
            var rng=new System.Random(1943);
            var data=new float[rate*3];
            float noise=0;
            for(int i=0;i<data.Length;i++){
                float t=i/(float)rate;
                noise=.78f*noise+.22f*((float)rng.NextDouble()*2-1);
                data[i]=(.45f*Mathf.Sin(380*t+11*Mathf.Sin(12*t))+noise)*Mathf.Exp(-5*t)+.08f*Mathf.Sin(2*Mathf.PI*1840*t)*Mathf.Exp(-1.5f*t);
            }
            var clip=AudioClip.Create("OpeningImpact",data.Length,1,rate,false);
            clip.SetData(data,0);return clip;
        }
    }
}
