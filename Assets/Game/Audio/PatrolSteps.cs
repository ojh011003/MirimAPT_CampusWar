using UnityEngine;

namespace Mirim.World
{
    internal sealed class PatrolSteps
    {
        readonly AudioClip[] dry = new AudioClip[8], garage = new AudioClip[8];
        readonly AudioSource[] feet = new AudioSource[2];
        readonly AudioSource room;
        readonly int[] order = { 0, 3, 6, 1, 4, 7, 2, 5 };
        int index;
        float distance, lastMove = -1;
        bool first = true;

        public PatrolSteps(Transform player)
        {
            for (int i = 0; i < dry.Length; i++)
            {
                dry[i] = Resources.Load<AudioClip>("PatrolSteps/Step" + (i+1));
                garage[i] = Resources.Load<AudioClip>("PatrolSteps/Garage" + (i+1));
                if (!dry[i] || !garage[i]) Debug.LogError("Missing patrol step pair " + (i+1));
            }
            var node = new GameObject("Guard footsteps");
            node.transform.SetParent(player, false);
            AudioSource Channel(float pan)
            {
                var a = node.AddComponent<AudioSource>();
                a.playOnAwake = false;
                a.volume = 1f / 3f;
                a.spatialBlend = 0;
                a.panStereo = pan;
                return a;
            }
            feet[0] = Channel(-.09f);
            feet[1] = Channel(.09f);
            room = Channel(0);
        }

        public void Reset()
        {
            distance = 0;
            first = true;
        }

        public void Move(Vector3 delta, float height, bool grounded, bool running, float speed)
        {
            delta.y = 0;
            float moved = delta.magnitude;
            if (!grounded || moved < .0001f || Time.deltaTime <= 0) return;
            if (Time.time - lastMove > .22f) Reset();
            lastMove = Time.time;
            distance += moved;
            float stride = first ? .18f : speed * (running ? .275f : .405f);
            if (distance < stride) return;
            distance %= stride;
            first = false;
            int take = order[index];
            index = (index + 1) % order.Length;
            float gain = running ? .59f : .43f;
            float echo = Mathf.SmoothStep(0,1,Mathf.InverseLerp(-1.9f,-3.65f,height));
            if (dry[take]) feet[take%2].PlayOneShot(dry[take],gain);
            if (echo > .001f && garage[take]) room.PlayOneShot(garage[take],gain*echo);
        }
    }
}
