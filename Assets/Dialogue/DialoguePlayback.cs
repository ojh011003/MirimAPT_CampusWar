using System;
using UnityEngine;

// Owned by one dialogue window. Does not subscribe to input or mission events.
public sealed class DialoguePlayback : IDisposable
{
    readonly DialogueVoices voices;
    readonly AudioSource source;
    readonly AudioClip beep;
    readonly System.Random random = new();
    DialogueVoices.Voice voice;
    string sentence = "";
    int index, untilBeep;
    float remaining;
    bool dubbed;
    public string Visible { get; private set; } = "";
    public bool Typing => index < sentence.Length;
    public bool Speaking => dubbed && source && source.isPlaying;

    public DialoguePlayback(GameObject owner)
    {
        voices = Resources.Load<DialogueVoices>("DialogueVoices");
        source = owner.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0;
        source.bypassReverbZones = true;
        beep = Synthesize();
    }

    static AudioClip Synthesize()
    {
        const int rate = 24000;
        float[] samples = new float[960];
        for (int i = 0; i < samples.Length; i++)
        {
            float t = i / (float)rate;
            float phase = 2 * Mathf.PI * (520 * t - 1000 * t * t);
            float envelope = Mathf.Min(t / .002f, 1) * Mathf.Pow(1 - i / (float)samples.Length, 2);
            samples[i] = envelope * (.76f * Mathf.Sin(phase) + .22f * Mathf.Sin(2 * phase));
        }
        var clip = AudioClip.Create("Dialogue pulse", samples.Length, 1, rate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    public void Begin(string speaker, string text, string key, AudioClip clip = null)
    {
        Stop();
        sentence = text ?? "";
        index = 0;
        remaining = 0;
        Visible = "";
        voice = voices.ForSpeaker(speaker ?? "");
        untilBeep = random.Next(2, 4);
        if (!clip) clip = voices.Find(key);
        dubbed = clip != null;
        source.clip = dubbed ? clip : beep;
        source.pitch = 1;
        source.volume = dubbed ? 1 : voice.volume;
        if (dubbed) source.Play();
    }

    public void Tick(float delta)
    {
        if (!Typing || delta <= 0) return;
        remaining -= delta;
        if (remaining > 0) return;
        bool ghost = voice == voices.revealedGhost;
        while (remaining <= 0 && Typing)
        {
            char c = sentence[index++];
            float delay = voices.interval / Mathf.Max(.1f, voice.speed);
            if (ghost) delay *= .7f + .7f * (float)random.NextDouble();
            remaining += Mathf.Max(.005f, delay);
            if (char.IsPunctuation(c)) remaining += voices.punctuationDelay;
            if (dubbed || !char.IsLetterOrDigit(c) || --untilBeep > 0) continue;
            untilBeep = random.Next(2, 4);
            if (!Typing) break;
            float jitter = ghost ? .22f : .035f;
            source.pitch = voice.pitch * (1 + jitter * (2 * (float)random.NextDouble() - 1));
            source.Play();
        }
        Visible = sentence.Substring(0, index);
        if (!Typing && !dubbed) source.Stop();
    }

    public bool Skip()
    {
        if (!Typing) return false;
        Stop();
        return true;
    }

    public void Stop()
    {
        if (source) source.Stop();
        index = sentence.Length;
        Visible = sentence;
    }

    public void Dispose()
    {
        Stop();
        if (source) UnityEngine.Object.Destroy(source);
        UnityEngine.Object.Destroy(beep);
    }
}
