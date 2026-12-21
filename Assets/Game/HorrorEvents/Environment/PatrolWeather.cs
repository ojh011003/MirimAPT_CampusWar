using Mirim.World;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Mirim.Atmosphere
{
    // Install after the authored scene loads, before the first rendered frame.
    public static class PatrolWeather
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            SceneManager.sceneLoaded -= Load;
            SceneManager.sceneLoaded += Load;
        }

        static void Load(Scene scene, LoadSceneMode mode)
        {
            if (scene.path != "Assets/Scenes/MirimV4.unity") return;
            foreach (var root in scene.GetRootGameObjects())
            {
                var patrol = root.GetComponentInChildren<Patrol>();
                if (!patrol) continue;
                Install(patrol.GetComponentInChildren<Camera>());
                return;
            }
        }

        static T Asset<T>(string name) where T : Object
        {
            var value = Resources.Load<T>("MirimWeather/" + name);
            if (!value) throw new System.InvalidOperationException("Missing weather asset: " + name);
            return value;
        }

        public static void Install(Camera cam)
        {
            var scene = cam.gameObject.scene;
            foreach (var root in scene.GetRootGameObjects())
                if (root.GetComponent<Monsoon>()) return;
            var group = new GameObject("Mirim | Monsoon");
            SceneManager.MoveGameObjectToScene(group,scene);
            var w = group.AddComponent<Monsoon>();
            w.viewer = cam;
            w.veil = new Material(Asset<Material>("Veil"));
            w.glass = new Material(Asset<Material>("Pane"));
            w.rain = new Material(Asset<Material>("Rain"));
            var data = cam.GetUniversalAdditionalCameraData();
            // Renderer 0 stays on security feeds and mirror cameras.
            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset pipeline &&
                pipeline.name == "PC_RPAsset" && SystemInfo.supportsComputeShaders)
            {
                data.SetRenderer(1);
                var optics = Child("Night optics").AddComponent<Volume>();
                optics.priority = 6;
                optics.isGlobal = true;
                optics.sharedProfile = Asset<VolumeProfile>("Night Optics");
            }
            data.renderPostProcessing = true;
            data.requiresDepthTexture = true;
            data.volumeLayerMask |= 5;
            data.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            cam.allowHDR = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(.057f,.087f,.126f);
            var wet = cam.GetComponent<CourtyardRain>();
            if (wet)
            {
                // OnEnable clones the paving material. Rebind before first LateUpdate.
                bool active = wet.enabled;
                wet.enabled = false;
                wet.wet = Asset<Material>("Runoff");
                wet.enabled = active;
            }

            GameObject Child(string name)
            {
                var go = new GameObject(name);
                go.transform.SetParent(group.transform,false);
                return go;
            }
            Renderer Draw(string name, Material mat)
            {
                var go = Child(name);
                go.AddComponent<MeshFilter>().sharedMesh = Asset<Mesh>(name);
                var r = go.AddComponent<MeshRenderer>();
                r.sharedMaterial = mat;
                r.shadowCastingMode = ShadowCastingMode.Off;
                r.receiveShadows = false;
                r.lightProbeUsage = LightProbeUsage.Off;
                r.reflectionProbeUsage = ReflectionProbeUsage.Off;
                return r;
            }
            w.storm = Draw("Showers",w.rain);
            w.air = Draw("Haze",w.veil);
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var r in root.GetComponentsInChildren<MeshRenderer>())
                {
                    if (!r.enabled || !(r.name.Contains("_RearPane") ||
                        r.name == "Ground-Guard_Solid_Window" ||
                        r.name.Contains("Guard") && r.name.Contains("Glass"))) continue;
                    var mats = r.sharedMaterials;
                    System.Array.Resize(ref mats,mats.Length+1);
                    mats[mats.Length-1] = w.glass;
                    r.sharedMaterials = mats;
                    if (r.name == "Ground-Guard_Solid_Window")
                    {
                        // Diffuse the lamp hotspot on the glass without touching the rain overlay.
                        var glassProps = new MaterialPropertyBlock();
                        r.GetPropertyBlock(glassProps, 0);
                        glassProps.SetFloat("_Smoothness", .4f);
                        r.SetPropertyBlock(glassProps, 0);
                    }
                }
                foreach (var light in root.GetComponentsInChildren<Light>()) NightLight(light);
            }

            GuardLamp.Install(group.transform);

            void Grade(string name, Vector3 position, Vector3 size, int priority)
            {
                var go = Child(name);
                go.transform.position = position;
                var v = go.AddComponent<Volume>();
                v.priority = priority;
                v.isGlobal = priority == 0;
                v.blendDistance = 1.15f;
                v.sharedProfile = Asset<VolumeProfile>(name);
                if (v.isGlobal) return;
                go.layer = 2;
                var box = go.AddComponent<BoxCollider>();
                box.isTrigger = true;
                box.size = size;
            }
            Grade("Rain Night", Vector3.zero, Vector3.zero, 0);
            Grade("Guard",new(-6.5f,1.6f,-21.5f),new(3.72f,2.8f,2.71f),4);
            Grade("Basement",new(0,-2,2),new(58,3.65f,51),4);
            for (int b=0;b<3;b++)
            {
                bool north = b==1;
                var o = new Vector3(b==0?-16.92f:north?0:19,9.8f,north?19:-1);
                var dir = b==0?Vector3.left:north?Vector3.forward:Vector3.right;
                Grade("Fluorescent",o+dir*.87f,north?new(34,18,1.74f):new(1.74f,18,34),2);
                Grade("Apartment",o+dir*(b==0?6:4.85f),north?new(34,18,6.2f):new(b==0?8:6.2f,18,34),1);
                Grade("Landing",o+dir*4.49f,north?new(3,20,5.3f):new(5.3f,20,3),3);
            }
            w.Apply(true);
        }

        static void NightLight(Light light)
        {
            if (light.type == LightType.Directional)
            {
                light.color = new Color(.59f,.75f,.85f);
                light.intensity = .205f;
                light.transform.rotation = Quaternion.Euler(34f, 319f, 0f);
                light.shadowStrength = .92f;
            }
            if (light.type != LightType.Point) return;
            var p = light.transform.position;
            bool booth = Mathf.Abs(p.x+6.5f)<2.4f && Mathf.Abs(p.z+21.5f)<2.15f;
            bool hall = Mathf.Abs(p.z+1)<17 && (Mathf.Abs(p.x+17.9f)<1.15f || Mathf.Abs(p.x-19.8f)<1.04f)
                        || Mathf.Abs(p.z-19.82f)<1 && Mathf.Abs(p.x)<17;
            bool stairs = Mathf.Abs(p.z+1)<1.6f && (p.x<-18 || p.x>20.6f)
                          || Mathf.Abs(p.x)<1.6f && p.z>20.6f;
            light.color = booth ? new Color(1,.80f,.57f) : p.y<0 ? new Color(.55f,.89f,.89f)
                : hall ? new Color(.79f,.96f,.79f) : stairs ? new Color(1,.89f,.64f)
                : Color.Lerp(light.color,new Color(.76f,.84f,.81f),.42f);
            // Keep the floor between fixtures dark and the wall nearest each lamp legible.
            light.intensity *= booth ? .77f : hall ? .95f : stairs ? .88f : .8f;
            if (hall || stairs)
                light.range *= .89f;
        }
    }
}
