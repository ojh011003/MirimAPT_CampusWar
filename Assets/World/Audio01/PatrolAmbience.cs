using UnityEngine;

namespace Mirim.World
{
    [DisallowMultipleComponent]
    public sealed class PatrolAmbience : MonoBehaviour
    {
        [Range(0,1)] public float rainLevel = .75f;
        [Range(0,1)] public float musicLevel = .075f;
        AudioSource outside, room, music;
        AudioLowPassFilter rainFilter;
        float weatherLevel = 1, outdoorLevel = 1;
        float shelter, depth, fade;

        public void SetWeather(float enabledWeight, float cover, float wind)
        {
            weatherLevel = enabledWeight;
            outdoorLevel = Mathf.Lerp(1, .13f, cover) * (1 + wind * .18f);
            if (rainFilter) rainFilter.cutoffFrequency = Mathf.Lerp(15000, 540, Mathf.Sqrt(cover));
        }

        AudioSource Track(string id)
        {
            var clip = Resources.Load<AudioClip>("MirimAmbience/" + id);
            if (!clip)
            {
                Debug.LogError("Missing Mirim ambience: " + id, this);
                return null;
            }
            var host = gameObject;
            if (id == "OutdoorRain")
            {
                // Isolate the roof filter from music, guard rain and the listener.
                host = new GameObject("Outdoor rain");
                host.transform.SetParent(transform, false);
                rainFilter = host.AddComponent<AudioLowPassFilter>();
            }
            var source = host.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.spatialBlend = 0;
            source.volume = 0;
            source.clip = clip;
            return source;
        }

        void Awake()
        {
            outside = Track("OutdoorRain");
            room = Track("GuardRain");
            music = Track("NightPatrol");
        }

        void OnEnable()
        {
            // Both rain mixes share a 60 s envelope. Keep their clocks running.
            double start = AudioSettings.dspTime + .35;
            foreach (var source in new[] { outside, room, music })
                if (source) source.PlayScheduled(start);
            fade = 0;
            Mix(1);
        }

        void OnDisable()
        {
            if (outside) outside.Stop();
            if (room) room.Stop();
            if (music) music.Stop();
        }

        void LateUpdate()
        {
            fade = Mathf.MoveTowards(fade, 1, Time.unscaledDeltaTime / 1.8f);
            Mix(1 - Mathf.Exp(-Time.unscaledDeltaTime / .35f));
        }

        void Mix(float blend)
        {
            // V4 guard booth walls x=-8.5..-4.5, z=-23..-20, roof y=3.05.
            Vector3 p = transform.position;
            float edge = Mathf.Min(2 - Mathf.Abs(p.x + 6.5f), 1.5f - Mathf.Abs(p.z + 21.5f));
            float booth = p.y < 3.05f ? Mathf.InverseLerp(-.45f, .45f, edge) : 0;
            float underground = Mathf.InverseLerp(.1f, -2.4f, p.y);
            depth = Mathf.Lerp(depth, underground, blend);
            shelter = Mathf.Lerp(shelter, Mathf.Max(booth, underground), blend);
            // Related recordings: linear crossfade avoids a boost at the entrance.
            float rain = rainLevel * fade * (1 - depth) * weatherLevel;
            if (outside) outside.volume = rain * (1 - shelter) * outdoorLevel;
            if (room) room.volume = rain * shelter;
            if (music) music.volume = musicLevel * fade;
        }
    }
}
