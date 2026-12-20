using System;
using UnityEngine;

[CreateAssetMenu(menuName = "MirimAPT/Dialogue Set", fileName = "DialogueSet")]
public sealed class DialogueSet : ScriptableObject
{
    public DialogueLine[] lines = Array.Empty<DialogueLine>();

    public bool TryGet(string key, out DialogueLine line)
    {
        if (lines != null)
            foreach (var candidate in lines)
                if (candidate != null && string.Equals(candidate.key, key, StringComparison.Ordinal))
                { line = candidate; return true; }
        line = null;
        return false;
    }
}
