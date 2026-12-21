using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Traverse every reachable state and record accepted AND rejected inputs.
// Replay paths from scratch so this test cannot mutate the state under inspection.
public static class MissionRegression
{
    static string Snapshot(NightShiftState s) =>
        $"{s.Stage},{s.CurrentMission},{s.Coins},{s.Charms},{s.Completed},{s.Mistakes},{s.Exorcisms},{s.Alive},{s.HasSeenKey}";

    public static void Run()
    {
        VerifyChallenge();
        var inputs = new List<Func<NightShiftState, string>>();
        foreach (ActionId action in Enum.GetValues(typeof(ActionId)))
            inputs.Add(s => s.Apply(action).ToString());
        foreach (Mission visitor in Enum.GetValues(typeof(Mission)))
            inputs.Add(s => s.CallVisitor(visitor).ToString());
        inputs.Add(s => s.EndCarKey(false).ToString());
        inputs.Add(s => s.EndCarKey(true).ToString());

        var visited = new HashSet<string>();
        var pending = new Queue<List<int>>();
        var trace = new StringBuilder();
        pending.Enqueue(new List<int>());
        visited.Add(Snapshot(new NightShiftState()));
        while (pending.Count != 0)
        {
            var path = pending.Dequeue();
            for (int i = 0; i < inputs.Count; i++)
            {
                var state = new NightShiftState();
                foreach (int step in path) inputs[step](state);
                string reply = inputs[i](state);
                string after = Snapshot(state);
                trace.Append(reply).Append('|').Append(after).Append(';');
                if (visited.Add(after)) pending.Enqueue(new List<int>(path) { i });
            }
            if (visited.Count > 1000) throw new InvalidOperationException("Unbounded shift graph");
        }
        using var hash = System.Security.Cryptography.SHA256.Create();
        var digest = Convert.ToBase64String(hash.ComputeHash(Encoding.UTF8.GetBytes(trace.ToString())));
        // Captured before extraction on ebcfcef.
        if (digest != "qJsIKkQIgLPfe3wCzt/6lhDfEGM3a//QY6PpEAVGhLE=")
            throw new InvalidOperationException("Shift transition regression: " + digest);
        Debug.Log($"MISSION TRACE {visited.Count} states {visited.Count * inputs.Count} edges {digest}");
    }

    static void VerifyChallenge()
    {
        if (!ExorcismChallenge.CanReact(.999f) || ExorcismChallenge.CanReact(1f))
            throw new InvalidOperationException("R reaction boundary");

        var run = new ExorcismChallenge();
        for (int i = 0; i < 8; i++) run.Directions[i] = i % 4;
        for (int i = 0; i < 7; i++) run.Enqueue(i % 4);
        if (run.Evaluate(1f) != ExorcismChallenge.Outcome.Pending || run.Matched != 7)
            throw new InvalidOperationException("Arrow order");
        run.Enqueue(3);
        if (run.Evaluate(1.999f) != ExorcismChallenge.Outcome.Success)
            throw new InvalidOperationException("Eighth arrow");
        var wrong = new ExorcismChallenge();
        wrong.Enqueue(1);
        if (wrong.Evaluate(.1f) != ExorcismChallenge.Outcome.Failure ||
            new ExorcismChallenge().Evaluate(2f) != ExorcismChallenge.Outcome.Failure)
            throw new InvalidOperationException("Wrong arrow / timeout");
    }
}
