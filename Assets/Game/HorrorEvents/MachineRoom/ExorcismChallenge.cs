using System.Collections.Generic;

// No scene or input device dependencies. The caller supplies scaled time since phase start.
public sealed class ExorcismChallenge
{
    public const float ReactionTime = 1f;
    public const float SequenceTime = 2f;
    public int[] Directions { get; } = new int[8];
    public int Matched { get; private set; }
    readonly Queue<int> presses = new();

    public enum Outcome { Pending, Success, Failure }

    public static bool CanReact(float age) => age < ReactionTime;
    public void Enqueue(int direction) => presses.Enqueue(direction);

    public Outcome Evaluate(float age)
    {
        if (age >= SequenceTime) return Outcome.Failure;
        while (presses.Count > 0)
        {
            if (presses.Dequeue() != Directions[Matched]) return Outcome.Failure;
            if (++Matched == Directions.Length) return Outcome.Success;
        }
        return Outcome.Pending;
    }
}
