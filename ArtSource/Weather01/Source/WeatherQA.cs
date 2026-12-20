using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEditor.SceneManagement;
using Mirim.Atmosphere;
using System.IO;
public class WeatherQA{

 static void Picture(Camera camera,string name){
 var rt=new RenderTexture(960,540,24);
 camera.targetTexture=rt;camera.Render();camera.Render();
 RenderTexture.active=rt;
 var tex=new Texture2D(960,540,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,960,540),0,0);tex.Apply();
 File.WriteAllBytes(name+".jpg",tex.EncodeToJPG(94));
 RenderTexture.active=null;camera.targetTexture=null;
 Object.DestroyImmediate(tex);Object.DestroyImmediate(rt);
 }


 public static void Run(){
 EditorSceneManager.OpenScene("Assets/Weather01/NightRain.unity");
 var w=Object.FindAnyObjectByType<Monsoon>();var cam=w.viewer;
 if(!w.outside.clip||!w.inside.clip||!w.rain.GetTexture("_Cover")||!cam.GetUniversalAdditionalCameraData().renderPostProcessing)throw new System.Exception("Missing dependencies");
 void Shot(string id,Vector3 p,Vector3 look){
 cam.transform.position=p;cam.transform.LookAt(look);w.Apply(true);
 Debug.Log("WEATHER "+id+" "+w.zone+" "+w.outside.volume+" "+w.inside.volume+" "+w.muffler.cutoffFrequency);
 Picture(cam,id);}
 w.Apply(true);Picture(cam,"spawn");
 w.enabledLook=false;Shot("plain",new(-4,1.61f,-13),new(-16,5.2f,-1));
 w.enabledLook=true;Shot("night",new(-4,1.61f,-13),new(-16,5.2f,-1));
 Shot("gallery",new(-17.74f,2.4f,-12),new(-18,2.19f,-2));
 Shot("flat",new(-9.23f,2.32f,21.1f),new(-11.45f,1.94f,23.15f));
 Shot("guard",new(-6.31f,1.59f,-21.01f),new(-6.5f,1.13f,-22.51f));
 Shot("basement",new(4.8f,-2.32f,-17.12f),new(1.46f,-2.89f,-12.64f));
 Shot("stairs",new(21.2f,2.36f,-1.57f),new(25.8f,3.6f,-1.55f));
 Shot("roof",new(-17.72f,20.42f,-12),new(-14,19.9f,2));
 }
}
