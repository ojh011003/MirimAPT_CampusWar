using System;
using System.Linq;
using Mirim.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ShiftRegression
{
    static void Check(bool valid, string message)
    {
        if (!valid) throw new InvalidOperationException(message);
    }

    // Batch only. Loading fixtures must never close an artist's unsaved scene.
    public static void Run()
    {
        Check(Application.isBatchMode, "Run with -batchmode");
        ValidateNightShift.Run();
        MissionRegression.Run();
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        Check(scenes.Take(2).SequenceEqual(new[] {"Assets/Scenes/MainMenu.unity", "Assets/Scenes/MirimV4.unity"}), "Build order");
        foreach (var path in scenes.Take(2))
        {
            var scene = EditorSceneManager.OpenScene(path);
            foreach (var root in scene.GetRootGameObjects())
                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                    Check(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0, "Missing script on "+t.name);
        }
        var player = UnityEngine.Object.FindAnyObjectByType<Patrol>();
        Check(player && player.GetComponent<CharacterController>() && player.GetComponentInChildren<Camera>(), "Player");
        var doors = UnityEngine.Object.FindObjectsByType<ApartmentDoor>();
        Check(doors.Count(d=>d.kind==ApartmentDoor.Kind.Unit)==108, "Unit count");
        Check(player.Layout.Valid, "Patrol references");
        Check(player.Layout.deliveryDoor.label == "102   /   102", "Delivery target");
        Check(player.Layout.machineDoor.GetComponent<Collider>(), "Machine door");
        var light = Resources.Load<GameObject>("BoothLights");
        foreach (var child in new[] {"Weak","Steady","Porch","Rear"})
            Check(light.transform.Find(child)?.GetComponent<Renderer>(), "Booth "+child);
        foreach (var child in new[] {"Primary","Ballast"})
            Check(light.transform.Find(child)?.GetComponent<Light>(), "Booth "+child);
        Debug.Log("MIRIM REGRESSION PASS");
    }

    public static void Build()
    {
        Run();
        var report = BuildPipeline.BuildPlayer(EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),
            "Logs/Win64/Mirim.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);
        Check(report.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded, "Player build");
    }
}
