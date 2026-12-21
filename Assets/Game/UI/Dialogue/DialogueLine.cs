using System;
using UnityEngine;

[Serializable]
public class DialogueLine
{
    public string key;
    public string speaker;
    [TextArea(2, 5)] public string text;
    public AudioClip clip;
}
