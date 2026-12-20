using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Mirim
{
    public static class NightDemo
    {
        static Transform Shape(string name,Vector3 p,Vector3 size,PrimitiveType type=PrimitiveType.Cube)
        {
            var o=GameObject.CreatePrimitive(type);
            o.name=name;
            o.transform.position=p;
            o.transform.localScale=size;
            return o.transform;
        }
        static Light Lamp(Vector3 p,float power)
        {
            var l=new GameObject("Lamp").AddComponent<Light>();
            l.transform.position=p;
            l.intensity=power;
            l.range=12;
            return l;
        }
        public static void Create()
        {
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.075f,.09f,.11f);
            var fx=new GameObject("Night VFX").AddComponent<NightVFX>();
            fx.demo=true;
            fx.motes=Shader.Find("Mirim/NightMotes");
            fx.burn=Shader.Find("Mirim/InkBurn");
            if(!fx.motes || !fx.burn || ShaderUtil.ShaderHasError(fx.motes) || ShaderUtil.ShaderHasError(fx.burn))
                throw new System.Exception("Night shader error");
            var camera=fx.eye=new GameObject("Eye").AddComponent<Camera>();
            camera.tag="MainCamera";
            camera.transform.position=new Vector3(0,1.55f,-4);
            camera.transform.rotation=Quaternion.Euler(9,0,0);
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=Color.black;
            fx.flashlight=Lamp(camera.transform.position,6);
            fx.flashlight.type=LightType.Spot;
            fx.flashlight.spotAngle=53;
            fx.flashlight.innerSpotAngle=22;
            fx.flashlight.transform.rotation=camera.transform.rotation;
            fx.flashlight.transform.SetParent(camera.transform);
            fx.tube=Lamp(new Vector3(-1,2.7f,1),4);
            fx.tube.color=new Color(.62f,.9f,.8f);
            Shape("Concrete",new Vector3(0,-.1f,1),new Vector3(9,.2f,12));
            Shape("Wall",new Vector3(0,2,4),new Vector3(9,4,.1f));
            for(int i=-1;i<=1;i+=2)
                Shape("Pillar",new Vector3(i*2,1.6f,1),new Vector3(.55f,3.2f,.55f));
            fx.chest=Shape("Stand-in",new Vector3(0,.86f,0),new Vector3(.51f,.77f,.4f),PrimitiveType.Capsule);
            var head=Shape("Head",new Vector3(0,1.74f,0),Vector3.one*.32f,PrimitiveType.Sphere);
            fx.body=new[]{fx.chest.GetComponent<Renderer>(),head.GetComponent<Renderer>()};
            fx.key=Shape("Key",new Vector3(-.85f,.025f,.25f),new Vector3(.16f,.04f,.05f));
            fx.charm=Shape("Paper",new Vector3(0,1.15f,-.24f),new Vector3(.13f,.32f,.005f));
            fx.charm.gameObject.SetActive(false);
            fx.leak=new GameObject("Leak").transform;
            fx.leak.position=new Vector3(1.23f,3,0);
            fx.fog=new GameObject("Mist").transform;
            fx.fog.position=new Vector3(0,.12f,1);
            if(!EditorSceneManager.SaveScene(scene,"Assets/NightVFX/NightDemo.unity")) throw new System.Exception("Save failed");
            Debug.Log("Night demo saved");
        }
    }
}
