using System;
using UnityEngine;

[Serializable]
public class DialogueLine
{
    public string key;
    public string speaker;
    [TextArea(2, 5)] public string text;
}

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

/// <summary>Attach to a scene object and call Play(key) from mission or resident events.</summary>
public sealed class DialoguePresenter : MonoBehaviour
{
    public DialogueSet dialogue;
    public float displaySeconds = 4f;
    private string speaker;
    private string text;
    private float hideAt;

    public bool Play(string key)
    {
        if (dialogue == null || !dialogue.TryGet(key, out var line)) return false;
        speaker = line.speaker;
        text = line.text;
        hideAt = Time.unscaledTime + Mathf.Max(0.1f, displaySeconds);
        return true;
    }

    private void OnGUI()
    {
        if (string.IsNullOrEmpty(text) || Time.unscaledTime >= hideAt) return;
        var box = new Rect(24, Screen.height - 132, Screen.width - 48, 104);
        GUI.Box(box, GUIContent.none);
        GUI.Label(new Rect(box.x + 18, box.y + 12, box.width - 36, 24), speaker);
        GUI.Label(new Rect(box.x + 18, box.y + 40, box.width - 36, 54), text);
    }
}
