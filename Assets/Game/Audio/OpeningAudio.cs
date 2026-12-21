using UnityEngine;

namespace Mirim.World
{
    internal sealed class OpeningAudio
    {
        readonly AudioSource presence, charge, lid, inspect, tools, breaker;
        AudioSource working;

        public OpeningAudio(Transform witness, Transform figure, Transform panel)
        {
            presence = Source(witness, "Presence", .59f, 1.44f);
            charge = Source(figure, "Charge", 1f, .18f);
            lid = Source(panel, "PanelOpen", .44f);
            inspect = Source(panel, "Inspect", .39f);
            tools = Source(panel, "Repair", .39f);
            breaker = Source(panel, "Breaker", .50f);
        }

        static AudioSource Source(Transform parent, string name, float volume, float height = 0)
        {
            var node = new GameObject(name);
            node.transform.SetParent(parent, false);
            node.transform.localPosition = Vector3.up * height;
            var source = node.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = Resources.Load<AudioClip>("OpeningAudio/" + name);
            if (!source.clip) Debug.LogError("Missing opening sound: " + name, node);
            source.volume = volume;
            source.spatialBlend = 1;
            source.dopplerLevel = 0;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 1.5f;
            source.maxDistance = 18;
            return source;
        }

        public void Call() => presence.Play();

        public void Rush() => charge.Play();

        public void Work(float before, bool final, bool held)
        {
            // The first third of inspection is the lid swing. It stays open for reset.
            const float swing = 2f / 3f;
            float seconds = before * (final ? 1.65f : 2f);
            var next = !held ? null : final ? tools : seconds < swing ? lid : inspect;
            if (next == working) return;
            // Let the lid's metal stop ring out under the first switch click.
            if (working && !(working == lid && next == inspect)) working.Stop();
            working = next;
            if (!working || !working.clip) return;
            float offset = working == inspect ? seconds - swing : seconds;
            working.time = Mathf.Clamp(offset, 0, working.clip.length - .001f);
            working.Play();
        }

        public void Finish(bool final)
        {
            if (working) working.Stop();
            working = null;
            if (final) breaker.Play();
        }
    }
}
