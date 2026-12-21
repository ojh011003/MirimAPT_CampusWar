using Mirim.World;
using UnityEngine;
using UnityEditor.SceneManagement;
using System.Linq;

public static class BindPatrolLayout
{
    // One-time migration of the legacy V4 scene, never run during gameplay.
    public static void Run()
    {
        if (!Application.isBatchMode) throw new System.InvalidOperationException();
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/MirimV4.unity");
        var player = Object.FindAnyObjectByType<Patrol>();
        var layout = player.Layout;
        var doors = Object.FindObjectsByType<ApartmentDoor>();
        layout.deliveryDoor = doors.Single(d => d.label == "102   /   102");
        layout.lobby = doors.First(d => d.kind == ApartmentDoor.Kind.Lobby && d.name == "Lobby 102");
        layout.machineDoor = GameObject.Find("B1-Garage_Leaf기계실_Blue").transform;
        layout.desk = GameObject.Find("Ground-Guard_Solid_Wood").GetComponent<Collider>();
        layout.recycling = Object.FindObjectsByType<Collider>()
            .Where(c => c.name.StartsWith("Ground-Recycling_Solid_",System.StringComparison.Ordinal))
            .OrderBy(c => c.name).ToArray();
        if (!layout.Valid) throw new System.Exception("Layout incomplete: "+layout.desk+" "+layout.recycling.Length+" "+layout.openingRoute.Length);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new System.Exception("Cannot save layout");
    }
}
