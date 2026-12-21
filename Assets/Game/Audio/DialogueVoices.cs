using System;
using UnityEngine;

[CreateAssetMenu(menuName = "MirimAPT/Dialogue Voices")]
public sealed class DialogueVoices : ScriptableObject
{
    [Serializable]
    public class Voice
    {
        [Range(.25f, 2)] public float pitch;
        [Range(0, 1)] public float volume;
        [Range(.4f, 2)] public float speed;

        public Voice(float pitch, float volume, float speed)
        {
            this.pitch = pitch;
            this.volume = volume;
            this.speed = speed;
        }
    }

    [Serializable]
    public struct Recording
    {
        [Tooltip("대화 원문 또는 DialogueLine.key")] public string key;
        public AudioClip clip;
    }

    [Range(.01f,.15f)] public float interval = .04f;
    [Range(0,.5f)] public float punctuationDelay = .12f;
    public Voice grandmother = new(1.18f, .23f, .8f);
    public Voice man = new(.72f, .29f, 1);
    public Voice woman = new(1.4f, .2f, 1.25f);
    public Voice guard = new(.83f, .22f, .9f);
    public Voice revealedGhost = new(.48f, .3f, .85f);
    public Recording[] recordings = Array.Empty<Recording>();

    // Use the displayed identity, never the underlying mission or NPC type.
    public Voice ForSpeaker(string speaker)
    {
        if (speaker.StartsWith("할머니")) return grandmother;
        if (speaker.StartsWith("아저씨")) return man;
        if (speaker.StartsWith("아줌마")) return woman;
        if (speaker == "귀신" || speaker == "귀신 본체") return revealedGhost;
        return guard;
    }

    public AudioClip Find(string key)
    {
        foreach (var entry in recordings)
            if (entry.key == key && entry.clip) return entry.clip;
        return null;
    }
}
