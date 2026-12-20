using UnityEngine;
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
        readonly List<AudioClip> sounds=new();
        readonly Transform lid;
        readonly Animator animator;
        readonly AudioSource audio;
        public readonly GameObject visitor,book;
        public readonly Transform torch,panel,face;
        public readonly Light fill;
        public bool opened,running;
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

        public OpeningScene(OpeningCast cast,Transform eye)
        {
            garage.transform.SetParent(root.transform);
            foreach(var l in FindObjectsByType<Light>())
                if(l.gameObject.scene==eye.gameObject.scene && l.enabled && l.type!=LightType.Directional && l.transform.position.y<-.15f && !l.transform.IsChildOf(eye))
                {lights.Add(l);l.enabled=false;}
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

            var car=Group(garage.transform,"B1 11",new(9.3f,-3.8f,-12.5f));
            Part(car,"Chassis",new(0,.63f,0),new(1.83f,.68f,4.27f),Paint,true);
            Part(car,"Interior",new(0,.97f,0),new(1.75f,.07f,2.6f),Ink);
            Part(car,"Roof",new(0,1.61f,0),new(1.68f,.08f,2.56f),Paint,true);
            foreach(int s in new[]{-1,1})
            {
                Part(car,"Bumper",new(0,.48f,s*2.11f),new(1.85f,.16f,.14f),Ink);
                Part(car,"Plate",new(0,.74f,s*2.14f),new(.45f,.12f,.022f),Color.white);
                Part(car,"Seat",new(s*.43f,1.06f,.23f),new(.61f,.48f,.18f),Ink);
                Part(car,"Handle",new(.93f*s,.84f,0),new(.028f,.05f,.23f),Steel);
                foreach(int a in new[]{-1,1})
                {
                    Part(car,"Lamp",new(.64f*s,.81f,2.14f*a),new(.45f,.17f,.035f),a<0?Color.white:Color.red);
                    Part(car,"Pillar",new(.84f*s,1.27f,1.05f*a),new(.075f,.72f,.085f),Paint).localEulerAngles=new(-16*a,0,0);
                    Part(car,"Tire",new(.864f*s,.345f,1.38f*a),new(.69f,.12f,.69f),Ink,false,PrimitiveType.Cylinder).localEulerAngles=new(0,0,90);
                    Part(car,"Hub",new(.99f*s,.345f,1.38f*a),new(.41f,.012f,.41f),Steel,false,PrimitiveType.Cylinder).localEulerAngles=new(0,0,90);
                }
            }
            Part(car,"Coat",new(.32f,1.085f,-.37f),new(.49f,.48f,.29f),new(.13f,.11f,.14f),false,PrimitiveType.Sphere);
            Part(car,"Collar",new(.32f,1.26f,-.37f),new(.115f,.18f,.11f),Steel);
            face=Instantiate(cast.face,car).transform;
            face.localPosition=new(.32f,1.29f,-.37f);
            face.localRotation=Quaternion.Euler(6,-135,0);
            fill=Group(garage.transform,"Impact",face.position).gameObject.AddComponent<Light>();
            fill.range=.7f;fill.intensity=0;fill.color=new(.72f,.81f,1);
            panel=Group(garage.transform,"B1 Power",new(10.91f,-2.34f,-16.63f));
            panel.rotation=Quaternion.Euler(0,-90,0);
            Part(panel,"Case",Vector3.zero,new(.72f,.93f,.15f),Steel,true);
            Part(panel,"Fuses",new(0,0,.081f),new(.59f,.68f,.05f),Ink);
            for(int i=0;i<6;i++) Part(panel,"Breaker",new(-.22f+i*.089f,.09f,.127f),new(.063f,.17f,.06f),Color.white);
            lid=Group(panel,"Hinge",new(.36f,0,.14f));
            Part(lid,"Cover",new(-.36f,0,0),new(.7f,.89f,.025f),Paint);
            Part(lid,"Caution",new(-.36f,.12f,.02f),new(.24f,.24f,.015f),Amber).localEulerAngles=new(0,0,45);
            Part(lid,"Latch",new(-.61f,-.1f,.03f),new(.05f,.19f,.07f),Ink);
            for(int i=0;i<3;i++) Part(panel,"Conduit",new(-.15f+i*.15f,1.17f,0),new(.055f,.76f,.055f),Steel,false,PrimitiveType.Cylinder);
            audio=Group(root.transform,"Glass",Vector3.zero).gameObject.AddComponent<AudioSource>();
            audio.rolloffMode=AudioRolloffMode.Linear;audio.maxDistance=26;
            for(int i=0;i<3;i++)sounds.Add(Synthesize(i));
        }

        public void Visit(float t)
        {
            float exit=Mathf.Max(0,t-11);
            visitor.transform.SetPositionAndRotation(new(-6.5f+exit*1.5f,0,-19.26f+Mathf.Max(0,3-t)*1.16f+exit),
                Quaternion.Euler(0,180-122*Mathf.Clamp01(exit*3),0));
            if(animator)animator.SetFloat("Speed",t<3||exit>0?1:0);
        }
        public void OpenBox(){opened=true;lid.localRotation=Quaternion.Euler(0,105,0);}
        public void Restore()
        {
            if(garage)garage.SetActive(false);
            foreach(var l in lights)if(l)l.enabled=true;
            foreach(var r in tubes)if(r)r.enabled=true;
            lights.Clear();tubes.Clear();
        }
        public void Dispose()
        {
            Restore();if(root){root.SetActive(false);Destroy(root);}
            foreach(var clip in sounds)Destroy(clip);
        }
        public void Sound(int i,Vector3 p)
        {
            audio.transform.position=p;audio.spatialBlend=i==2?0:1;
            audio.PlayOneShot(sounds[i],.47f);
        }
        static AudioClip Synthesize(int index)
        {
            const int rate=24000;
            var rng=new System.Random(1943);
            var data=new float[rate*(index==2?3:2)];
            float noise=0;
            for(int i=0;i<data.Length;i++){
                float t=i/(float)rate;
                noise=.78f*noise+.22f*((float)rng.NextDouble()*2-1);
                if(index==2)
                    data[i]=(.45f*Mathf.Sin(380*t+11*Mathf.Sin(12*t))+noise)*Mathf.Exp(-5*t)+.08f*Mathf.Sin(2*Mathf.PI*1840*t)*Mathf.Exp(-1.5f*t);
                else{
                    float d=index==0?.31f:.208f;
                    float u=t%d;
                    if(t<d*(index==0?3:8))
                        data[i]=Mathf.Exp(-u*31)*(noise+.42f*Mathf.Sin((index==0?3020:512)*u)+.19f*Mathf.Sin(1400*u));
                }
            }
            var clip=AudioClip.Create("Opening"+index,data.Length,1,rate,false);
            clip.SetData(data,0);return clip;
        }
    }
}
