using UnityEngine;

[CreateAssetMenu(menuName = "MirimAPT/Resident routine")]
public sealed class ResidentRoutineSettings : ScriptableObject
{
    public const float DefaultMoveSpeed = .9775f;
    public bool EnableWander = true;
    [Tooltip("Local to the resident's living-area origin, in metres.")]
    public Vector3 IdlePoint;
    [Tooltip("Ordered points in the same local space. The resident retraces this path.")]
    public Vector3[] WanderPoints;
    [Min(0)] public float IdleDurationMin = 2;
    [Min(0)] public float IdleDurationMax = 5;
    [Min(.1f)] public float MoveSpeed = DefaultMoveSpeed;
    public string[] DailyDialogues;
}
