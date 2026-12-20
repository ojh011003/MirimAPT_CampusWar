using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;
using Mirim.World;
using System.Linq;
public class BuildMirimV4 {
 const string dir="Assets/World/";
 static Camera cam;
 static void Lamp(Transform parent,Vector3 pos,Color color,float power,float range){
 var l=new GameObject("Lamp").AddComponent<Light>();
 l.transform.SetParent(parent);l.transform.position=pos;l.type=LightType.Point;l.color=color;l.intensity=power;l.range=range;
 }
 public static void Build(){
 var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
 var model=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(dir+"Models/MirimV4.fbx"));
 model.name="Mirim Apartment V4";model.transform.rotation=Quaternion.Euler(0,180,0)*model.transform.rotation;
 var materials=new Dictionary<string,Material>();
 foreach(var r in model.GetComponentsInChildren<MeshRenderer>()){
 string n=r.name;
 if(n.Contains("_Solid_") || n.Contains("_RearPane") || n.Contains("_InteriorPane") || n.Contains("_Door") ||
 n.Contains("_Leaf") && !n.EndsWith("_Leaf") || n.Contains("_Slide") || n.Contains("_Art_Glass") || n.Contains("RampFence")){
 if(n.Contains("_Leaf") && !n.EndsWith("_Leaf")||n.Contains("_Slide"))r.gameObject.AddComponent<BoxCollider>();
 else r.gameObject.AddComponent<MeshCollider>();
 }
 var src=r.sharedMaterial;
 if(!materials.TryGetValue(src.name,out var mat)){
 mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
 var names="Stone Cream Jade Ink Gold Tube Rust Blue Moss White Wood Tar Leaf Sand Glass Tile Timber Porcelain Saffron Slate Window Zinc RedPaver Concrete".Split(' ');
 var colors="898883 d2c9b3 416865 242c30 ffbb53 cbf6ff aa4535 386587 41553b e7e7d6 754537 414348 a88132 b89f77 283e45 959293 b9885d e6e3d6 e9af35 353b41 d4e2d8 86918b 9d6856 716f68".Split(' ');
 ColorUtility.TryParseHtmlString("#"+colors[System.Array.IndexOf(names,src.name)],out var tint);
 mat.color=tint;
 if(src.name=="Stone"||src.name=="Cream"||src.name=="Jade"||src.name=="Tar"||src.name=="Tile"||src.name=="RedPaver"||src.name=="Concrete"){
 int size=512;var tx=new Texture2D(size,size,TextureFormat.RGBA32,true);
 var pixels=new Color32[size*size];
 var rand=new System.Random(101);
 for(int j=0;j<size;j++)for(int i=0;i<size;i++){
 float x=i/512f,y=j/512f;
 float grain=(float)rand.NextDouble()*.16f;
 float value=.65f+grain+.23f*Mathf.PerlinNoise(9*x,9*y)+.15f*Mathf.PerlinNoise(39*x,39*y);
 if(src.name=="Tile"||src.name=="RedPaver"){
 int a=j/32,b=(i+16*(a%2))/64;
 value-=.13f*Mathf.PerlinNoise(b*3.7f,a*.33f);
 if(j%32<2||(i+16*(a%2))%64<2)value*=.62f;
 }else value-=.25f*Mathf.Pow(Mathf.PerlinNoise(90*x,3*y),2);
 pixels[i+j*size]=new Color(value,value,value);
 }
 tx.SetPixels32(pixels);tx.Apply();string file=dir+src.name+"Surface.png";
 File.WriteAllBytes(file,tx.EncodeToPNG());AssetDatabase.ImportAsset(file);mat.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(file);mat.mainTextureScale=Vector2.one*.25f;
 } mat.SetFloat("_Smoothness",.22f);
 if(src.name=="Gold"||src.name=="Tube"){
 mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",tint*1.35f);}
 if(src.name=="Window"){
 mat.SetFloat("_Surface",1);mat.SetFloat("_ZWrite",0);mat.SetFloat("_SrcBlend",5);mat.SetFloat("_DstBlend",10);
 mat.SetOverrideTag("RenderType","Transparent");mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");mat.renderQueue=3000;
 mat.color=new Color(.24f,.45f,.49f,.19f);mat.SetFloat("_Smoothness",.73f);
 }
 AssetDatabase.CreateAsset(mat,dir+src.name+".mat");materials.Add(src.name,mat);
 Debug.Log("Color "+src.name+" "+src.color);}
 r.sharedMaterial=mat;
 }

 var pairs=new Dictionary<string,ApartmentDoor>();
 int count=0;
 foreach(var r in model.GetComponentsInChildren<MeshRenderer>()){
 string n=r.name;
 if(!n.StartsWith("10") || !(n.Contains("_Leaf") && !n.EndsWith("_Leaf")||n.Contains("_Slide")) || n.Contains("Roof"))continue;
 string block=n.Substring(0,3);
 string part=n.Split('_')[1];
 var tangent=block=="101"?Vector3.forward:block=="103"?Vector3.back:Vector3.right;
 var inward=Vector3.Cross(tangent,Vector3.up);
 var d=r.gameObject.AddComponent<ApartmentDoor>();
 if(part.StartsWith("Leaf")){
 count++;
 d.kind=ApartmentDoor.Kind.Unit; d.label=block+"   /   "+part.Substring(4);
 var edge=r.transform.position;
 // Handle and escutcheon follow the hinge on both sides.
 foreach(int k in new[]{-1,1}){
  var point=edge+tangent*.826f+Vector3.up*1.01f+k*inward*.043f;
  Piece(r.transform,"Lock",point,tangent,new(.085f,.22f,.037f),materials["Ink"]);
  Piece(r.transform,"Lever",point-.065f*tangent+k*.035f*inward,tangent,new(.17f,.033f,.055f),materials["Zinc"]);
 }
 }else if(part.StartsWith("SlideBath")){
 d.kind=ApartmentDoor.Kind.Bathroom;d.label="Bathroom";d.slide=inward*.804f;
 }else{
 d.kind=ApartmentDoor.Kind.Bedroom;d.label="Bedroom";d.slide=tangent*(part.EndsWith("L")?-.63f:.63f);
 string id=block+part.Substring(5,3);
 if(pairs.TryGetValue(id,out var panel)){panel.partner=d;d.partner=panel;}else pairs.Add(id,d);
 }
 }
 if(count!=108 || pairs.Count!=108)throw new System.Exception("Unexpected door count "+count+" "+pairs.Count);
 for(int i=0;i<3;i++){
 var origin=new Vector3[]{new(-16.92f,.8f,-1),new(0,.8f,19),new(19,.8f,-1)}[i];
 var axis=i==0?Vector3.forward:i==1?Vector3.right:Vector3.back;
 ApartmentDoor first=null;
 foreach(int k in new[]{-1,1}){
 var ctr=origin+Vector3.up*1.14f+axis*(.35f*k)+Vector3.Cross(axis,Vector3.up)*.118f;
 var glass=Piece(model.transform,"Lobby "+(101+i),ctr,axis,new(.696f,2.28f,.035f),materials["Window"],true);
 var d=glass.gameObject.AddComponent<ApartmentDoor>();d.kind=ApartmentDoor.Kind.Lobby;d.slide=axis*(k*.718f);d.label=(101+i)+"   /   Lobby";
 if(first){d.partner=first;first.partner=d;}else first=d;
 foreach(int side in new[]{-1,1}){
 Piece(glass,"Frame",ctr+axis*(side*.332f),axis,new(.032f,2.28f,.051f),materials["Ink"]);
 Piece(glass,"Frame",ctr+Vector3.up*(side*1.11f),axis,new(.695f,.06f,.048f),materials["Ink"]);}
 Piece(glass,"Stripe",ctr,axis,new(.69f,.124f,.038f),materials["Jade"]);
 Piece(glass,"Handle",ctr-axis*.236f*k,axis,new(.032f,.49f,.096f),materials["Zinc"]);
 }
 }
 foreach(var line in File.ReadAllLines("Lights.csv")){
 var v=line.Split(',').Select(x=>float.Parse(x,System.Globalization.CultureInfo.InvariantCulture)).ToArray();
 Lamp(model.transform,new(v[0],v[2],v[1]),new(v[3],v[4],v[5]),Mathf.Clamp(v[6]*.11f,1,21),Mathf.Clamp(Mathf.Sqrt(v[6])*1.09f,4.2f,12));
 }
 RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
 RenderSettings.ambientLight=new Color(.22f,.24f,.29f);
 var moon=new GameObject("Moon").AddComponent<Light>();moon.type=LightType.Directional;moon.color=new Color(.74f,.78f,.91f);moon.intensity=.18f;moon.shadows=LightShadows.Soft;moon.transform.rotation=Quaternion.Euler(42,-32,0);
 PrefabUtility.SaveAsPrefabAssetAndConnect(model,dir+"MirimV4.prefab",InteractionMode.AutomatedAction);
 var p=new GameObject("Security Guard");var cc=p.AddComponent<CharacterController>();cc.center=Vector3.up*.91f;cc.height=1.8f;cc.radius=.26f;cc.stepOffset=.24f;p.layer=2;cc.skinWidth=.025f;
 p.transform.position=new Vector3(-6.5f,.06f,-19.5f);p.transform.rotation=Quaternion.Euler(0,16,0);
 cam=new GameObject("First person").AddComponent<Camera>();cam.tag="MainCamera";cam.transform.SetParent(p.transform,false);cam.transform.localPosition=Vector3.up*1.62f;cam.nearClipPlane=.04f;cam.fieldOfView=68;
 cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.035f,.057f,.11f);
 cam.gameObject.AddComponent<AudioListener>();p.AddComponent<Patrol>();
 EditorSceneManager.SaveScene(scene,"Assets/Scenes/MirimV4.unity");
 Physics.SyncTransforms();

 Debug.Log("V4 created doors "+model.GetComponentsInChildren<ApartmentDoor>().Length);
 }
 static Transform Piece(Transform parent,string label,Vector3 center,Vector3 right,Vector3 size,Material mat,bool solid=false){
 var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=label;
 if(!solid)Object.DestroyImmediate(g.GetComponent<Collider>());
 g.transform.SetPositionAndRotation(center,Quaternion.LookRotation(Vector3.Cross(right,Vector3.up),Vector3.up));
 g.transform.localScale=size;g.transform.SetParent(parent,true);g.GetComponent<Renderer>().sharedMaterial=mat;return g.transform;
 }
}
