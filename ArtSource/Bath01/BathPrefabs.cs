using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using Unity.Collections;
using System.Linq;
using System.Collections.Generic;
using Mirim.World;
var sc=SceneManager.GetActiveScene();
if(sc.path!="Assets/Scenes/MirimV4.unity"||Application.isPlaying)throw new System.Exception("Wrong scene");
string path="Assets/World/Bath01/";

var palette=new Dictionary<string,string>{
{"Ivory","d7d3bf"},{"Mint","81a9a2"},{"Salt","e4e5d9"},{"Water","799696"},{"Chrome","acbcc2"},{"Mirror","87a6ab"},{"Grout","576362"},{"Mist","b7c3b7"},{"Bottle","995121"},{"Stripe","254947"},{"Tile","798883"},{"Glaze","f5f4e8"},{"Petrol","387071"},{"Blue","326183"},{"Lamp","edfaff"}};
Material Mat(string k){
 var mat=AssetDatabase.LoadAssetAtPath<Material>(path+k+".mat");
 if(mat)return mat;
 if(!palette.ContainsKey(k))return AssetDatabase.LoadAssetAtPath<Material>("Assets/World/Interiors01/"+k+".mat");
 mat=new Material(Shader.Find(k=="Mirror"?"Mirim/BathMirror":"Universal Render Pipeline/Lit"));
 if(k!="Mirror"){
 ColorUtility.TryParseHtmlString("#"+palette[k],out var color);mat.color=color;
 mat.SetFloat("_Smoothness",k=="Chrome"?.88f:k=="Tile"?.36f:.62f);
 mat.SetFloat("_Metallic",k=="Chrome"?.68f:.02f);
 if(k=="Lamp"){mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",color.linear*2.1f);}
 if(k=="Tile"||k=="Mint"||k=="Salt"){mat.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/World/Interiors01/Patina.png");}
 mat.enableInstancing=true;
 }
 AssetDatabase.CreateAsset(mat,path+k+".mat");return mat;
}
foreach(var group in new[]{"Washroom","Panel"}){
 var root=new GameObject(group);
 foreach(var nm in group=="Panel"?new[]{"BathDoor"}:new[]{"Tiles","Vanity","Sanitary"}){
 var model=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path+nm+".fbx"));
 model.transform.SetParent(root.transform,false);model.transform.rotation=Quaternion.Euler(0,180,0)*model.transform.rotation;
 foreach(var mr in model.GetComponentsInChildren<MeshRenderer>()){
 var k=mr.name.Split('_').Last().Split('.')[0];mr.sharedMaterial=Mat(k);
 if(!mr.sharedMaterial)throw new System.Exception(k);
 if(k=="Mirror")mr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 }
 }
 if(group=="Washroom"){
 void Solid(Vector3 pos,Vector3 size){var c=root.AddComponent<BoxCollider>();c.center=pos;c.size=size;}
 Solid(new Vector3(1.268f,.45f,.613f),new Vector3(.541f,.898f,.851f));
 Solid(new Vector3(1.226f,.23f,1.392f),new Vector3(.644f,.46f,.411f));
 Solid(new Vector3(1.444f,.623f,1.392f),new Vector3(.204f,.383f,.426f));
 var lod=root.AddComponent<LODGroup>();lod.SetLODs(new[]{new LOD(.081f,root.GetComponentsInChildren<MeshRenderer>())});lod.RecalculateBounds();
 }
 PrefabUtility.SaveAsPrefabAsset(root,path+group+".prefab");UnityEngine.Object.DestroyImmediate(root);
}
AssetDatabase.SaveAssets();return "Ready";