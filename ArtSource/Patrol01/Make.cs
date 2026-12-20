using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using Unity.Collections;
using System.Linq;
using System.Collections.Generic;
using Mirim.World;
var sc=SceneManager.GetActiveScene();
if(sc.path!="Assets/Scenes/MirimV4.unity"||Application.isPlaying)throw new System.Exception("Wrong scene");
string path="Assets/World/Patrol01/";
var palette=new Dictionary<string,string>{{"Paint","456482"},{"Tyre","22232a"},{"Alloy","b6c1c9"},{"Tint","526471"},{"Lens","bed8e1"},{"Tail","b52218"},{"Gold","f69c23"},{"LCD","111515"},{"Vinyl","43464a"},{"Log","dcd4b3"},{"Walnut","694632"},{"Coffee","4a2a18"},{"LED","63f7bf"},{"Label","e9e6ce"},{"Dirt","65615c"},{"Oak","b07848"},{"Chestnut","916041"},{"Iron","293334"},{"Steel","66787c"},{"Bolt","bfc3bb"},{"Rubber","20252b"},{"Teal","247876"},{"Blue","326183"},{"Red","ae4032"},{"Ivory","d7d3bf"},{"Black","12161a"},{"Pearl","deded5"},{"Merlot","8b352e"},{"Silver","919b9f"},{"Forest","335a53"}};
Material Mat(string k){
 var mat=AssetDatabase.LoadAssetAtPath<Material>(path+k+".mat");
 if(mat)return mat;
 bool car=new[]{"Paint","Merlot","Silver","Pearl","Forest"}.Contains(k);
 mat=new Material(Shader.Find(k=="LCD"?"Universal Render Pipeline/Unlit":"Universal Render Pipeline/Lit"));
 ColorUtility.TryParseHtmlString("#"+palette[k],out var color);
 mat.color=k=="LCD"?Color.white:color;
 if(k!="LCD"){
 mat.SetFloat("_Smoothness",car||k=="Alloy"||k=="Tint"?.84f:k=="Lens"||k=="Tail"?.74f:.3f);
 mat.SetFloat("_Metallic",k=="Alloy"?.62f:car?.32f:.04f);
 if(car||k=="Walnut"||k=="Chestnut"||k=="Vinyl"||k=="Tyre")mat.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/World/Interiors01/Patina.png");
 if(k=="LED"||k=="Lens"||k=="Tail"){mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",color.linear*(k=="LED"?1.4f:.13f));}
 if(k=="Tint"){
 mat.SetFloat("_Surface",1);mat.SetFloat("_SrcBlend",5);mat.SetFloat("_DstBlend",10);mat.SetFloat("_ZWrite",0);
 mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");mat.SetOverrideTag("RenderType","Transparent");mat.renderQueue=3000;
 color.a=.54f;mat.color=color;mat.SetShaderPassEnabled("ShadowCaster",false);}
 }
 mat.enableInstancing=true;AssetDatabase.CreateAsset(mat,path+k+".mat");return mat;
}
foreach(var k in new[]{"Merlot","Silver","Pearl","Forest"})Mat(k);
foreach(var nm in new[]{"Station","Sedan","Utility","City"}){
 var root=new GameObject(nm);
 var model=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path+nm+".fbx"));
 model.transform.SetParent(root.transform,false);model.transform.rotation=Quaternion.Euler(0,180,0)*model.transform.rotation;
 var screens=new Renderer[2];
 foreach(var mr in model.GetComponentsInChildren<MeshRenderer>()){
 var k=mr.name.Split('_').Last().Split('.')[0];mr.sharedMaterial=Mat(k);
 if(k=="LCD"){
 var plane=GameObject.CreatePrimitive(PrimitiveType.Quad);UnityEngine.Object.DestroyImmediate(plane.GetComponent<Collider>());
 plane.transform.SetParent(root.transform,false);plane.transform.position=mr.bounds.center+Vector3.forward*.007f;
 plane.transform.rotation=Quaternion.Euler(0,180,0);plane.transform.localScale=new Vector3(.57f,.321f,1);
 var panel=plane.GetComponent<Renderer>();panel.sharedMaterial=Mat(k);screens[mr.name.StartsWith("East")?0:1]=panel;
 mr.enabled=false;
 }
 }
 void Solid(Vector3 p,Vector3 size){var c=root.AddComponent<BoxCollider>();c.center=p;c.size=size;}
 if(nm=="Station"){
 if(screens.Any(t=>!t))throw new System.Exception("screen");
 root.AddComponent<PatrolFeeds>().panels=screens;
 Solid(new Vector3(0,.405f,0),new Vector3(2.76f,.81f,.73f));
 Solid(new Vector3(-.837f,.47f,.782f),new Vector3(.54f,.94f,.5f));
 }else{
 Solid(new Vector3(0,.55f,0),new Vector3(nm=="City"?1.61f:1.83f,.88f,nm=="City"?3.7f:4.39f));
 Solid(new Vector3(0,1.17f,.19f),new Vector3(nm=="City"?1.39f:1.6f,nm=="Utility"?1.04f:.67f,2.44f));
 }
 PrefabUtility.SaveAsPrefabAsset(root,path+nm+".prefab");UnityEngine.Object.DestroyImmediate(root);
}
AssetDatabase.SaveAssets();return "Ready";