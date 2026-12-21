using UnityEngine;
using System.Collections.Generic;

namespace Mirim
{
    public partial class NightVFX : MonoBehaviour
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
        System.Action<float> tickEffect;
        System.Action drawEffect;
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
            // Unrelated escort cues leave the active effect running.
            switch (cue)
            {
                case Cue.Stop:
                case Cue.Dismiss:
                case Cue.Spawn:
                case Cue.Death:
                    tickEffect = null;
                    break;
                case Cue.Reveal:
                    tickEffect = TickReveal;
                    break;
                case Cue.Wrong:
                case Cue.Exorcised:
                    tickEffect = TickCharm;
                    break;
                default:
                    return;
            }
            drawEffect = cue == Cue.Death ? DrawDeath : null;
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

        void Update()
        {
            var saved=Random.state;
            Random.InitState(Time.frameCount);
            EnvironmentFX();
            tickEffect?.Invoke(Age);
            Random.state=saved;
        }

        void OnGUI()
        {
            drawEffect?.Invoke();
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


