using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Mirim.World;
using Mirim.Atmosphere;
using static UnityEngine.Mathf;
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class WeatherBuild{
 const string folder="Assets/Weather01/";
 const string sceneName=folder+"NightRain.unity";
 static T Save<T>(T item,string file) where T:Object {
  var old=AssetDatabase.LoadAssetAtPath<T>(folder+file);
  if(old){EditorUtility.CopySerialized(item,old);EditorUtility.SetDirty(old);return old;}
  AssetDatabase.CreateAsset(item,folder+file);return item;
 }
 static Material Mat(string name){
  var shader=AssetDatabase.LoadAssetAtPath<Shader>(folder+name+".shader");
  foreach(var msg in ShaderUtil.GetShaderMessages(shader))Debug.Log("WEATHER "+name+" "+msg.line+" "+msg.message);
  if(!shader||ShaderUtil.ShaderHasError(shader))throw new System.Exception("Shader "+name);
  return Save(new Material(shader){name=name},name+".mat");
 }
 static GameObject group;
 static GameObject Node(string label){
  var g=new GameObject(label);g.transform.SetParent(group.transform,false);return g;}
 static MeshRenderer Draw(string name,Mesh m,Material material){
  var g=Node(name);g.AddComponent<MeshFilter>().sharedMesh=Save(m,name+".asset");
  var r=g.AddComponent<MeshRenderer>();r.sharedMaterial=material;r.shadowCastingMode=ShadowCastingMode.Off;
  r.receiveShadows=false;r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;return r;
 }
 static Texture2D Cover(){
  const int n=512;
  Physics.SyncTransforms();
  var grid=new float[n*n];
  for(int j=0;j<n;j++)for(int i=0;i<n;i++){
    float x=(i+.5f)*80/n-40,z=(j+.5f)*80/n-40;
    float y=Physics.Raycast(new Vector3(x,32,z),Vector3.down,out var hit,40,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)?hit.point.y:0;
    if(Abs(z+1)<17.12f&&((x>-27.12f&&x<-16.8f)||(x>18.88f&&x<27.12f))||Abs(x)<17.12f&&z>18.88f&&z<27.12f)y=Max(y,18.8f);
    if(Abs(x+6.5f)<2.08f&&Abs(z+21.5f)<1.59f)y=Max(y,3.05f);
    if(Abs(x+8.5f)<4.55f&&Abs(z-15.65f)<1.2f||Abs(x-6.9f)<2.95f&&Abs(z+21.5f)<1.55f||Abs(x-19)<2.06f&&Abs(z+21.5f)<1.55f)y=Max(y,2.55f);
    grid[j*n+i]=y;
  }
  var tex=new Texture2D(n,n,TextureFormat.RFloat,false,true){name="Weather cover",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
  tex.SetPixelData(grid,0);tex.Apply();
  float At(float x,float z)=>grid[(int)((z+40)*n/80)*n+(int)((x+40)*n/80)];
  if(At(-6.5f,-21)<3||At(21,-1)<18||At(-18,2)<18||At(4,22)<18)throw new System.Exception("Weather cover incomplete");
  Debug.Log("WEATHER guard "+At(-6.5f,-21)+" courtyard "+At(-6,-18)+" gallery "+At(21,-1));
  return Save(tex,"Cover.asset");
 }
 static Mesh Storm(){
  var rand=new System.Random(7201);
  float R()=> (float)rand.NextDouble();
  var v=new List<Vector3>();var uv=new List<Vector2>();var parms=new List<Vector2>();var f=new List<int>();
  void Quad(Vector3 seed,float type,float speed){
   int i=v.Count;for(int n=0;n<4;n++){v.Add(seed);uv.Add(new Vector2((n==0||n==3)?-1:1,n<2?-1:1));parms.Add(new Vector2(type,speed));}
   f.AddRange(new[]{i,i+1,i+2,i,i+2,i+3});
  }
  for(int i=0;i<8700;i++)Quad(new Vector3(26*R(),R(),26*R()),0,7+R()*5);
  for(int i=0;i<2300;i++)Quad(new Vector3(16*R(),R(),16*R()),1,2+R()*8);
  for(int i=0;i<120;i++){
   Quad(new Vector3(-8.53f+4.06f*R(),3.03f,-19.91f),2,4+R()*6);
   Quad(new Vector3(-14.89f,3.27f,-2.8f+3.6f*R()),2,4+R()*6);
   Quad(new Vector3(16.22f,3.27f,-2.8f+3.6f*R()),2,4+R()*6);
   Quad(new Vector3(-1.8f+3.6f*R(),3.27f,16.22f),2,4+R()*6);}
  var m=new Mesh{name="Local rain"};m.SetVertices(v);m.SetUVs(0,uv);m.SetUVs(1,parms);m.SetTriangles(f,0);m.bounds=new Bounds(Vector3.zero,Vector3.one*220);return m;
 }
 static AudioSource Loop(string name){
  var importer=(AudioImporter)AssetImporter.GetAtPath(folder+name+".wav");
  var settings=importer.defaultSampleSettings;settings.loadType=AudioClipLoadType.CompressedInMemory;settings.compressionFormat=AudioCompressionFormat.Vorbis;settings.quality=.77f;
  importer.defaultSampleSettings=settings;importer.SaveAndReimport();
  var a=Node(name).AddComponent<AudioSource>();a.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(folder+name+".wav");
  a.playOnAwake=false;a.loop=true;a.spatialBlend=0;a.volume=0;return a;
 }
 static Volume Grade(string label,Vector3 pos,Vector3 size,float exposure,int warmth,float saturation,int priority){
  var v=Node(label).AddComponent<Volume>();v.priority=priority;v.isGlobal=priority==0;v.blendDistance=1.15f;
  if(!v.isGlobal){v.transform.position=pos;var col=v.gameObject.AddComponent<BoxCollider>();col.size=size;col.isTrigger=true;v.gameObject.layer=2;}
  var path=folder+label+".asset";var pr=AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
  if(!pr){pr=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(pr,path);}
  T Add<T>()where T:VolumeComponent{
   if(!pr.TryGet<T>(out var c)){c=pr.Add<T>();AssetDatabase.AddObjectToAsset(c,pr);}
   EditorUtility.SetDirty(c);return c;}
  var color=Add<ColorAdjustments>();color.postExposure.Override(exposure);color.saturation.Override(saturation);color.contrast.Override(9);
  var wb=Add<WhiteBalance>();wb.temperature.Override(warmth);wb.tint.Override(priority==2?-13:-5);
  if(v.isGlobal){
   var b=Add<Bloom>();b.intensity.Override(.39f);b.threshold.Override(.89f);b.scatter.Override(.76f);
   var vi=Add<Vignette>();vi.intensity.Override(.244f);vi.smoothness.Override(.43f);
   var grain=Add<FilmGrain>();grain.intensity.Override(.18f);grain.response.Override(.74f);
   Add<ChromaticAberration>().intensity.Override(.023f);
   Add<Tonemapping>().mode.Override(TonemappingMode.ACES);}
  EditorUtility.SetDirty(pr);v.sharedProfile=pr;return v;
 }
 [MenuItem("Mirim/Weather/Build isolated review")]
 public static void Run(){
  var scene=EditorSceneManager.OpenScene("Assets/Scenes/MirimV4.unity");
  if(!EditorSceneManager.SaveScene(scene,sceneName))throw new System.Exception("Review save failed");
  var cam=Object.FindAnyObjectByType<Patrol>().GetComponentInChildren<Camera>();
  var data=cam.GetUniversalAdditionalCameraData();data.renderPostProcessing=true;data.requiresDepthTexture=true;data.volumeLayerMask=5;
  data.antialiasing=AntialiasingMode.FastApproximateAntialiasing;
  cam.allowHDR=true;cam.backgroundColor=new Color(.057f,.087f,.126f);cam.clearFlags=CameraClearFlags.SolidColor;
  group=new GameObject("Mirim | Monsoon");var w=group.AddComponent<Monsoon>();w.viewer=cam;
  w.rain=Mat("Rain");w.veil=Mat("Veil");w.glass=Mat("Pane");
  w.rain.SetTexture("_Cover",Cover());EditorUtility.SetDirty(w.rain);
  w.storm=Draw("Showers",Storm(),w.rain);
  var screen=new Mesh{name="Haze"};screen.vertices=new[]{new Vector3(-1,-1),new Vector3(3,-1),new Vector3(-1,3)};screen.triangles=new[]{0,1,2};screen.bounds=new Bounds(Vector3.zero,Vector3.one*220);
  w.air=Draw("Haze",screen,w.veil);
  var wet=cam.GetComponent<CourtyardRain>();wet.wet=Mat("Runoff");
  int windows=0;
  foreach(var r in Object.FindObjectsByType<MeshRenderer>()){
   if(!r.enabled||!(r.name.Contains("_RearPane")||r.name=="Ground-Guard_Solid_Window"||r.name.Contains("Guard")&&r.name.Contains("Glass")))continue;
   var list=r.sharedMaterials.ToList();list.Add(w.glass);r.sharedMaterials=list.ToArray();PrefabUtility.RecordPrefabInstancePropertyModifications(r);windows++;}
  Debug.Log("WEATHER windows "+windows);
  foreach(var l in Object.FindObjectsByType<Light>()){
   var p=l.transform.position;
   if(l.type==LightType.Directional){l.color=new Color(.59f,.75f,.85f);l.intensity=.14f;}
   if(l.type!=LightType.Point)continue;
   bool booth=Abs(p.x+6.5f)<2.4f&&Abs(p.z+21.5f)<2.15f;
   bool corridor=Abs(p.z+1)<17&&(Abs(p.x+17.9f)<1.15f||Abs(p.x-19.8f)<1.04f)||Abs(p.z-19.82f)<1&&Abs(p.x)<17;
   bool stairs=Abs(p.z+1)<1.6f&&(p.x<-18||p.x>20.6f)||Abs(p.x)<1.6f&&p.z>20.6f;
   l.color=booth?new Color(1,.80f,.57f):p.y<0?new Color(.55f,.89f,.89f):corridor?new Color(.79f,.96f,.79f):stairs?new Color(1,.89f,.64f):Color.Lerp(l.color,new Color(.76f,.84f,.81f),.42f);
   l.intensity*=booth?.7f:corridor?.84f:.8f;PrefabUtility.RecordPrefabInstancePropertyModifications(l);
  }
  w.grade=Grade("Rain Night",Vector3.zero,Vector3.zero,-.25f,-8,-24,0);
  Grade("Guard",new(-6.5f,1.6f,-21.5f),new(3.72f,2.8f,2.71f),-.28f,9,-16,4);
  Grade("Basement",new(0,-2,2),new(58,3.65f,51),-.04f,-12,-29,4);
  for(int b=0;b<3;b++){
   bool n=b==1;float x=b==0?-16.92f:n?0:19,z=n?19:-1;Vector3 dir=b==0?Vector3.left:n?Vector3.forward:Vector3.right;
   var o=new Vector3(x,9.8f,z);
   Grade("Fluorescent",o+dir*.87f,n?new(34,18,1.74f):new(1.74f,18,34),.06f,2,-23,2);
   Grade("Apartment",o+dir*(b==0?6:4.85f),n?new(34,18,6.2f):new(b==0?8:6.2f,18,34),-.17f,12,-21,1);
   Grade("Landing",o+dir*4.49f,n?new(3,20,5.3f):new(5.3f,20,3),.12f,15,-26,3);}
  w.outside=Loop("Outdoor");w.inside=Loop("Booth");w.muffler=w.outside.gameObject.AddComponent<AudioLowPassFilter>();
  if(!Object.FindAnyObjectByType<AudioListener>())cam.gameObject.AddComponent<AudioListener>();
  AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
  Debug.Log("WEATHER ready "+scene.path);
 }
}
