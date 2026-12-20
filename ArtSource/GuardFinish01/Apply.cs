using UnityEngine;using UnityEditor;using System.Linq;using Mirim.World;var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/Scenes/MirimV4.unity"||GameObject.Find("Guard finishes"))return "check scene";
var path="Assets/World/GuardFinish01/";
Material Mat(string name)=>AssetDatabase.LoadAssetAtPath<Material>(path+name+".mat");
var all=Object.FindObjectsByType<MeshRenderer>();int changed=0;
void Finish(string parent,string name,string key){
 var tr=all.Single(x=>x.name==name&&x.transform.parent?.name==parent&&x.enabled&&Mathf.Abs(x.bounds.center.x+6.5f)<2.4f&&Mathf.Abs(x.bounds.center.z+21.5f)<2.2f);
 var mf=tr.GetComponent<MeshFilter>();string file=path+parent.Replace("(Clone)","")+"_"+name+".asset";
 if(!Application.isPlaying){
 var m=Object.Instantiate(mf.sharedMesh);var vs=m.vertices;var normals=m.normals;var uv=new Vector2[vs.Length];
 for(int i=0;i<vs.Length;i++){
 var v=tr.transform.TransformPoint(vs[i]);var n=tr.transform.TransformDirection(normals[i]);float x=v.x+6.5f,y=v.y,z=v.z+21.5f;
 bool top=Mathf.Abs(n.y)>.66f;float u=top||Mathf.Abs(n.z)>.64f?x:z;float b=top?z:y;
 Vector2 a=new Vector2(u,b);
 if(key=="Desk")a=new Vector2(x/2.744f+.5f,(z+1)/.721f+.5f);
 else if(key=="Notice"){int row=Mathf.Clamp(Mathf.RoundToInt((y-1.79f)/.142f),0,3);float cx=Mathf.Sign(x)*1.44f;float cy=1.79f+row*.142f;int idx=(x<0?0:4)+3-row;a=new Vector2(Mathf.Clamp(.5f+(x-cx)/.436f,.01f,.99f),1-(idx+Mathf.Clamp(.5f-(y-cy)/.122f,.02f,.98f))/8);}
 else if(key=="Walnut"||key=="Drawers"||key=="Board")a=new Vector2(u/2.76f+.51f,b/.85f+.07f);
 else if(key=="Plaster")a=new Vector2(u/2.5f+.5f,(b>2?b-2:b)/1.65f);
 else if(key=="Vinyl"||key=="Seat")a*=2.2f;
 else if(key=="Jade"||key=="Frame"||key=="Rail")a*=.71f;
 uv[i]=a;}
 m.uv=uv;m.RecalculateTangents();AssetDatabase.CreateAsset(m,file);}
 var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(file);if(!mesh||!Mat(key))throw new System.Exception(name);
 mf.sharedMesh=mesh;tr.sharedMaterial=Mat(key);if(!Application.isPlaying){PrefabUtility.RecordPrefabInstancePropertyModifications(mf);PrefabUtility.RecordPrefabInstancePropertyModifications(tr);}changed++;}
void Ground(string n,string key)=>Finish("Mirim Apartment V4","Ground-Guard_Solid_"+n,key);
Ground("Cream","Plaster");Ground("Jade","Jade");Ground("Ink","Frame");Ground("Concrete","Roof");
void Station(string n,string key)=>Finish("Station(Clone)","Fixed_"+n,key);
Station("Walnut","Walnut");Station("Walnut.001","Walnut");Station("Oak","Desk");Station("Chestnut","Drawers");Station("Iron","Vinyl");Station("Iron.001","Vinyl");Station("Teal.001","Seat");Station("Alloy","Rail");
void Office(string n,string key)=>Finish("Facilities_Office","Fixed_"+n,key);
Office("Teal","Jade");Office("Steel.001","Rail");Office("Chestnut","Board");Office("Paper.001","Notice");Office("Box","Kraft");Office("Sand","Kraft");Office("Sand.001","Kraft");
var root=new GameObject("Guard finishes");
void Trim(string name,float x,float y,float z,float w,float h,float d,string key){
 var go=GameObject.CreatePrimitive(PrimitiveType.Cube);Object.DestroyImmediate(go.GetComponent<Collider>());go.name=name;go.transform.SetParent(root.transform,false);go.transform.position=new Vector3(x,y,z);go.transform.localScale=new Vector3(w,h,d);go.GetComponent<Renderer>().sharedMaterial=Mat(key);}
Trim("Vinyl sheet",-6.5f,.0005f,-21.5f,3.76f,.009f,2.76f,"Tile");
Trim("Sill",-6.5f,.001f,-20.06f,1.30f,.011f,.125f,"Rail");
foreach(float s in new[]{-1f,1f}){
 Trim("Side base",-6.5f+s*1.866f,.049f,-21.5f,.024f,.098f,2.76f,"Skirting");
 Trim("Front base",-6.5f+s*1.26f,.049f,-20.134f,1.22f,.098f,.026f,"Skirting");
 Trim("Side rail",-6.5f+s*1.854f,.991f,-21.5f,.056f,.029f,2.76f,"Rail");
 Trim("Front sill",-6.5f+s*1.32f,1.006f,-20.06f,1.344f,.029f,.163f,"Frame");}
Trim("Back base",-6.5f,.049f,-22.866f,3.73f,.098f,.024f,"Skirting");
Trim("Back rail",-6.5f,1.023f,-22.867f,3.76f,.026f,.05f,"Frame");
if(!Application.isPlaying){AssetDatabase.SaveAssets();UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);}return changed;