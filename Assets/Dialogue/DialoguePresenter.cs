using UnityEngine;

/// <summary>Attach to a scene object and call Play(key) from mission or resident events.</summary>
public sealed class DialoguePresenter : MonoBehaviour
{
    public DialogueSet dialogue;
    public float displaySeconds = 4f;
    private string speaker;
    private DialoguePlayback playback;
    private float hideAt;

    public bool Play(string key)
    {
        if (dialogue == null || !dialogue.TryGet(key, out var line)) return false;
        speaker = line.speaker;
        playback ??= new DialoguePlayback(gameObject);
        playback.Begin(speaker, line.text, key, line.clip);
        hideAt = float.PositiveInfinity;
        return true;
    }

    private void Update()
    {
        if (playback == null) return;
        playback.Tick(Time.unscaledDeltaTime);
        if (!playback.Typing && !playback.Speaking && float.IsPositiveInfinity(hideAt))
            hideAt = Time.unscaledTime + Mathf.Max(.1f, displaySeconds);
    }

    public bool Skip() => playback != null && playback.Skip();
    private void OnDisable() { playback?.Stop(); hideAt = 0; }
    private void OnDestroy() => playback?.Dispose();

    private void OnGUI()
    {
        if (playback == null || Time.unscaledTime >= hideAt) return;
        var box = new Rect(24, Screen.height - 132, Screen.width - 48, 104);
        GUI.Box(box, GUIContent.none);
        GUI.Label(new Rect(box.x + 18, box.y + 12, box.width - 36, 24), speaker);
        GUI.Label(new Rect(box.x + 18, box.y + 40, box.width - 36, 54), playback.Visible);
    }
}
