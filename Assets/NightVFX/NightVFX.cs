using UnityEngine;
using System.Collections.Generic;

namespace Mirim
{
    public class NightVFX : MonoBehaviour
    {
        public Camera eye;
        public Light flashlight, tube;
        public Transform key, leak, fog, chest, charm;
        public Renderer[] body;
        public Shader motes, burn;
        public bool demo;
        ParticleSystem particles;
        Material soft, ink, paper;
        Material[][] original;
        float normal, start, nextDrop, ripple, nextTrail;
        Vector3 impact;
        Cue state;
        readonly List<GameObject> trails = new();
        static readonly Color Ember = new(1,.24f,.035f);
        static readonly Color Smoke = new(.024f,.009f,.015f,.84f);
        float Age => Time.time - start;

        void OnEnable()
        {
            normal = tube.intensity;
            original = System.Array.ConvertAll(body, r => r.sharedMaterials);
            soft = new Material(motes);
            ink = new Material(burn);
            paper = new Material(burn);
            if(demo) charm.GetComponent<Renderer>().sharedMaterial=paper;
            var holder = new GameObject("Night particles");
            holder.transform.SetParent(transform,false);
            particles = holder.AddComponent<ParticleSystem>();
            particles.Stop();
            var main = particles.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 1600;
            var emission = particles.emission;
            emission.enabled = false;
            var fade = particles.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
                new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(.7f,.45f),new GradientAlphaKey(0,1)});
            fade.color = gradient;
            holder.GetComponent<ParticleSystemRenderer>().sharedMaterial = soft;
            particles.Play();
            GameSignals.OnCue += Handle;
            Handle(Cue.Stop,default);
        }

        void OnDisable()
        {
            GameSignals.OnCue -= Handle;
            Handle(Cue.Stop,default);
            if(particles) Destroy(particles.gameObject);
            Destroy(soft);
            Destroy(ink);
            Destroy(paper);
        }

        void Handle(Cue cue, Mission mission)
        {
            switch(cue)
            {
                case Cue.Stop: case Cue.Dismiss: case Cue.Spawn:
                case Cue.Wrong: case Cue.Exorcised: case Cue.Reveal: case Cue.Death: break;
                default: return;
            }
            state = cue;
            start = Time.time;
            nextTrail = ripple = 0;
            if(particles) particles.Clear();
            foreach(var trail in trails) if(trail) Destroy(trail);
            trails.Clear();
            if(tube) tube.intensity = normal;
            if(charm) charm.gameObject.SetActive(cue is Cue.Wrong or Cue.Exorcised);
            for(int i=0;i<body.Length;i++)
                if(body[i]) body[i].sharedMaterials = cue is Cue.Exorcised or Cue.Reveal
                    ? System.Array.ConvertAll(original[i], _ => ink) : original[i];
            ink.SetFloat("_Progress",0);
            ink.SetFloat("_Warp",cue==Cue.Reveal?.055f:0);
        }

        void Dot(Vector3 p,Vector3 v,float size,float life,Color color)
        {
            particles.Emit(new ParticleSystem.EmitParams {
                position=p, velocity=v, startSize=size, startLifetime=life, startColor=color
            },1);
        }

        void Ring(Vector3 center,Vector3 axis,float radius,Color color)
        {
            for(int i=0;i<48;i++)
                Dot(center+Quaternion.AngleAxis(i*7.5f,axis)*Vector3.right*radius,
                    Vector3.zero,.018f+radius*.07f,.085f,color);
        }

        void EnvironmentFX()
        {
            var beam = flashlight.transform;
            if(flashlight.isActiveAndEnabled && flashlight.intensity>0)
            {
                var delta = key.position-beam.position;
                float angle = Vector3.Angle(beam.forward,delta);
                if(delta.magnitude<flashlight.range && angle<flashlight.spotAngle*.45f &&
                    (!Physics.Raycast(beam.position,delta,out var hit,delta.magnitude) || hit.transform.IsChildOf(key)))
                    Dot(key.position-delta.normalized*.035f,Vector3.zero,
                        .045f+.065f*Mathf.Pow(Mathf.Abs(Mathf.Sin(Time.time*2)),12),.07f,new Color(1,.94f,.7f));
                if(Random.value<Time.deltaTime*38)
                {
                    float z=Random.Range(.5f,4f);
                    Vector2 d=Random.insideUnitCircle*z*Mathf.Tan(flashlight.spotAngle*Mathf.Deg2Rad*.45f);
                    Dot(beam.TransformPoint(d.x,d.y,z),Vector3.up*.032f,.014f,2,new Color(1,1,.9f,.45f));
                }
            }
            if(Random.value<Time.deltaTime*5)
                Dot(fog.position+new Vector3(Random.Range(-2f,2f),0,Random.Range(-1f,1f)),
                    Vector3.right*.16f,1.65f,4,new Color(.58f,.68f,.68f,.045f));
            if(Time.time>=nextDrop)
            {
                nextDrop=Time.time+1.5f;
                impact=leak.position+Vector3.down*2.95f;
                if(Physics.Raycast(leak.position,Vector3.down,out var ground,4)) impact=ground.point+Vector3.up*.01f;
                float duration=Vector3.Distance(leak.position,impact)/4;
                Dot(leak.position,Vector3.down*4,.04f,duration,Color.white);
                ripple=Time.time+duration;
            }
            if(ripple>0 && Time.time>=ripple && Time.time-ripple<.32f)
                Ring(impact,Vector3.up,(Time.time-ripple)*.5f,new Color(.6f,.8f,1,.35f));
            float phase=Time.time%7;
            tube.intensity=normal*((phase<.055f || phase>.17f && phase<.24f)?.16f:1);
        }

        void Trail()
        {
            trails.RemoveAll(t=>!t);
            var ghost=new GameObject("Ink echo");
            trails.Add(ghost);
            Destroy(ghost,.19f);
            foreach(var r in body)
            {
                if(!r || !r.enabled) continue;
                Mesh mesh=null;
                if(r is SkinnedMeshRenderer skin)
                {
                    mesh=new Mesh();
                    skin.BakeMesh(mesh);
                    Destroy(mesh,.2f);
                }
                else if(r.TryGetComponent<MeshFilter>(out var filter)) mesh=filter.sharedMesh;
                if(!mesh) continue;
                var part=new GameObject("Echo");
                part.transform.SetParent(ghost.transform);
                part.transform.SetPositionAndRotation(r.transform.position+eye.transform.right*.065f,r.transform.rotation);
                part.transform.localScale=r.transform.lossyScale;
                part.AddComponent<MeshFilter>().sharedMesh=mesh;
                part.AddComponent<MeshRenderer>().sharedMaterials=System.Array.ConvertAll(r.sharedMaterials,_=>ink);
            }
        }

        void Update()
        {
            var saved=Random.state;
            Random.InitState(Time.frameCount);
            EnvironmentFX();
            float t=Age;
            if(state==Cue.Reveal)
            {
                if(Time.time>=nextTrail && t<3) { Trail(); nextTrail=Time.time+.28f; }
                if(Random.value<Time.deltaTime*30)
                    Dot(chest.position+Random.insideUnitSphere*.45f,Vector3.up*.45f,.52f,1.3f,Smoke);
            }
            if(state is Cue.Wrong or Cue.Exorcised)
            {
                bool success=state==Cue.Exorcised;
                if(t<.65f)
                {
                    paper.SetFloat("_Progress",Mathf.Clamp01(t/.60f));
                    var p=charm.position;
                    Dot(p,Vector3.zero,.24f,.07f,new Color(1,.12f,.01f,.38f));
                    Dot(p+Random.insideUnitSphere*.06f,Random.onUnitSphere*.4f+Vector3.up,.038f,.6f,Ember);
                }
                else charm.gameObject.SetActive(false);
                if(success)
                {
                    ink.SetFloat("_Progress",Mathf.SmoothStep(0,1,(t-.55f)/1.5f));
                    if(t>.28f && t<.62f) Ring(chest.position,Vector3.forward,(t-.28f)*2.5f,Ember);
                    if(t>.55f && t<2.1f)
                        for(int i=0;i<3;i++)
                            Dot(chest.position+Vector3.Scale(Random.insideUnitSphere,new Vector3(.4f,1,.35f)),
                                Random.insideUnitSphere*.6f+Vector3.up*.55f,.044f,1.6f,i==0?Ember:Smoke);
                }
            }
            Random.state=saved;
        }

        void OnGUI()
        {
            if(state==Cue.Death)
            {
                GUI.color=new Color(0,0,0,Mathf.Clamp01(Age*1.6f));
                GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
                GUI.color=Color.white;
            }
            if(!demo) return;
            int x=10;
            foreach(var cue in new[]{Cue.Reveal,Cue.Exorcised,Cue.Wrong,Cue.Death,Cue.Stop})
            {
                if(GUI.Button(new Rect(x,12,94,34),cue.ToString())) Handle(cue,default);
                x+=98;
            }
        }
    }
}


