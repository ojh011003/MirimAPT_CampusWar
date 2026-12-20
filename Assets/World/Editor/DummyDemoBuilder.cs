using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;
using V = UnityEngine.Vector3;

namespace MirimAPT.World.Editor
{
    internal sealed partial class DummyDemoBuilder
    {
        internal const string ScenePath = "Assets/Scenes/DummyDemo.unity";
        private const string PalettePath = "Assets/World/DummyPalette.asset";
        private readonly DummyDemoLayout layout;
        private readonly Dictionary<string, DummyDemoLayout.Entry> entries;
        private readonly Dictionary<Transform, string> keys = new Dictionary<Transform, string>();
        private readonly Dictionary<PrimitiveType, Mesh> meshes = new Dictionary<PrimitiveType, Mesh>();
        private readonly Dictionary<string, Material> palette;

        [MenuItem("Tools/MirimAPT/Build Dummy Demo")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Exit Play Mode before building DummyDemo.");

            var previous = SceneManager.GetActiveScene();
            var scene = SceneManager.GetSceneByPath(ScenePath);
            bool wasLoaded = scene.isLoaded;
            if (wasLoaded && scene.isDirty)
            {
                Debug.LogWarning("DummyDemo has unsaved edits. Save it before rebuilding.");
                return;
            }
            if (!File.Exists(ScenePath) && Enumerable.Range(0, SceneManager.sceneCount)
                    .Any(index => string.IsNullOrEmpty(SceneManager.GetSceneAt(index).path)))
            {
                Debug.LogWarning("Unity needs each open scene to have a path before creating another one. Save the untitled scene, then build DummyDemo.");
                return;
            }

            try
            {
                if (!wasLoaded)
                    scene = File.Exists(ScenePath)
                        ? EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive)
                        : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);

                SceneManager.SetActiveScene(scene);
                var roots = scene.GetRootGameObjects();
                var layout = roots.SelectMany(r => r.GetComponentsInChildren<DummyDemoLayout>(true)).SingleOrDefault();
                if (!layout)
                    layout = CreateIn(scene, "MirimAPT Dummy Demo").AddComponent<DummyDemoLayout>();

                var builder = new DummyDemoBuilder(layout);
                builder.BuildLayout();
                EditorUtility.SetDirty(layout);
                EditorSceneManager.MarkSceneDirty(scene);
                if (!EditorSceneManager.SaveScene(scene, ScenePath))
                    throw new IOException("Could not save " + ScenePath);
                Debug.Log("Built " + ScenePath + " (" + layout.entries.Count + " generated nodes).");
            }
            finally
            {
                if (previous.IsValid() && previous.isLoaded)
                    SceneManager.SetActiveScene(previous);
                if (!wasLoaded && scene.IsValid() && scene.isLoaded)
                    EditorSceneManager.CloseScene(scene, true);
            }
        }

        private DummyDemoBuilder(DummyDemoLayout layout)
        {
            this.layout = layout;
            entries = layout.entries.ToDictionary(e => e.key);
            keys[layout.transform] = "";
            palette = LoadPalette();
        }

        private static Dictionary<string, Material> LoadPalette()
        {
            var colors = new Dictionary<string, Color32>
            {
                { "Concrete", new Color32(132, 137, 132, 255) }, { "Plaster", new Color32(178, 183, 164, 255) },
                { "Steel", new Color32(87, 111, 111, 255) }, { "Rubber", new Color32(49, 54, 57, 255) },
                { "Wood", new Color32(150, 105, 69, 255) }, { "Amber", new Color32(255, 212, 77, 255) },
                { "Blue", new Color32(67, 113, 147, 255) }, { "Skin", new Color32(209, 171, 144, 255) },
                { "Ash", new Color32(162, 178, 180, 255) }, { "Maroon", new Color32(98, 52, 67, 255) }
            };
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (!shader) throw new InvalidOperationException("URP Lit shader is unavailable.");
            var materials = AssetDatabase.LoadAllAssetsAtPath(PalettePath).OfType<Material>().ToDictionary(m => m.name);
            // Unity gives the main material the file name on reimport.
            if (materials.TryGetValue("DummyPalette", out var concrete))
                materials["Concrete"] = concrete;
            foreach (var pair in colors)
            {
                if (materials.ContainsKey(pair.Key)) continue;
                var material = new Material(shader) { name = pair.Key };
                material.SetColor("_BaseColor", pair.Value);
                if (pair.Key == "Amber")
                {
                    material.EnableKeyword("_EMISSION");
                    material.SetColor("_EmissionColor", (Color)pair.Value * 0.55f);
                }
                if (!File.Exists(PalettePath)) AssetDatabase.CreateAsset(material, PalettePath);
                else AssetDatabase.AddObjectToAsset(material, PalettePath);
                AssetDatabase.SaveAssetIfDirty(material);
                materials.Add(pair.Key, material);
            }
            return materials;
        }

        private Transform Node(Transform parent, string name, V position)
        {
            string key = keys[parent] + "/" + name;
            if (!entries.TryGetValue(key, out var entry))
            {
                entry = new DummyDemoLayout.Entry { key = key };
                layout.entries.Add(entry);
                entries.Add(key, entry);
            }
            if (!entry.node) entry.node = CreateIn(parent.gameObject.scene, name).transform;
            var t = entry.node;
            keys[t] = key;
            t.SetParent(parent, false);
            t.localPosition = position;
            t.localRotation = Quaternion.identity;
            t.localScale = V.one;
            return t;
        }

        private Transform Item(Transform parent, string name, V position)
        {
            var root = Node(parent, name, position);
            Node(root, "ArtMount", V.zero);
            Node(root, "DummyVisual", V.zero);
            return root;
        }

        private Transform Visual(Transform root) => entries[keys[root] + "/DummyVisual"].node;

        private static GameObject CreateIn(Scene scene, string name)
        {
            var go = new GameObject(name);
            SceneManager.MoveGameObjectToScene(go, scene);
            return go;
        }

        private static T Component<T>(Transform root) where T : Component =>
            root.TryGetComponent<T>(out var result) ? result : root.gameObject.AddComponent<T>();

        private Transform Shape(Transform root, string name, V center, V size, string color,
                                PrimitiveType type = PrimitiveType.Cube)
        {
            var part = Node(Visual(root), name, center);
            if (!meshes.TryGetValue(type, out var mesh))
            {
                var primitive = GameObject.CreatePrimitive(type);
                mesh = primitive.GetComponent<MeshFilter>().sharedMesh;
                Object.DestroyImmediate(primitive);
                meshes.Add(type, mesh);
            }
            Component<MeshFilter>(part).sharedMesh = mesh;
            Component<MeshRenderer>(part).sharedMaterial = palette[color];
            part.localScale = size;
            return part;
        }

        private static void Box(Transform root, V center, V size, bool trigger = false)
        {
            var box = Component<BoxCollider>(root);
            box.center = center;
            box.size = size;
            box.isTrigger = trigger;
        }

        private Transform Block(Transform parent, string name, V position, V size, string color)
        {
            var root = Item(parent, name, position);
            Shape(root, "Body", V.zero, size, color);
            Box(root, V.zero, size);
            return root;
        }
    }
}
