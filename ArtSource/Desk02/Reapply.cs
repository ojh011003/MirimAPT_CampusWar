using UnityEngine;using UnityEditor;using System.Linq;using Mirim.World;var dir="Assets/World/Desk02/";var p=GameObject.Find("Station(Clone)").transform;
if(GameObject.Find("Desk equipment"))return "already present";
int hidden=0;
foreach(string n in "Blue Coffee Gold Iron.002 Iron.003 Ivory Ivory.001 LED.001 Log Log.001 Red Red.001 Red.003 Rubber.001 Teal Teal.002 Teal.003 Vinyl Vinyl.001 Vinyl.002 Vinyl.003".Split(' ')){
var renderer=p.Find("Fixed_"+n).GetComponent<MeshRenderer>();renderer.enabled=false;hidden++;if(!Application.isPlaying)PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}
foreach(string n in new[]{"Black.001","Black.002","Steel.001","Walnut.001"}){
 var mf=p.Find("Fixed_"+n).GetComponent<MeshFilter>();var file=dir+"Retain_"+n+".asset";
 if(!Application.isPlaying){
 var m=Object.Instantiate(mf.sharedMesh);var v=m.vertices;var t=m.triangles;var keep=new System.Collections.Generic.List<int>();
 for(int i=0;i<t.Length;i+=3){
 var c=mf.transform.TransformPoint((v[t[i]]+v[t[i+1]]+v[t[i+2]])/3)-p.position;
 bool cut= n=="Walnut.001"?c.x>.5f&&c.x<.85f&&c.y>.8f:n=="Steel.001"?c.y>.79f&&(c.x>.6f||c.x<-.52f):c.y>.802f&&c.z<.4f&&(c.x>.63f||c.x<-.355f&&!(c.x>=-.4552f&&c.z<=-.0073f&&c.z>=-.211f)||c.z>.075f);
 if(!cut){keep.Add(t[i]);keep.Add(t[i+1]);keep.Add(t[i+2]);}}
 if(keep.Count==0)throw new System.Exception(n);m.triangles=keep.ToArray();EditorUtility.CopySerialized(m,AssetDatabase.LoadAssetAtPath<Mesh>(file));}
 mf.sharedMesh=AssetDatabase.LoadAssetAtPath<Mesh>(file);if(!Application.isPlaying)PrefabUtility.RecordPrefabInstancePropertyModifications(mf);}
var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(dir+"Equipment.prefab");
var desk=Application.isPlaying?Object.Instantiate(prefab):(GameObject)PrefabUtility.InstantiatePrefab(prefab);desk.name="Desk equipment";desk.transform.position=p.position;
if(!Application.isPlaying){AssetDatabase.SaveAssets();UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(desk.scene);}
else{
 var box=GameObject.Find("Shift world objects/Parcel");
 if(box){var detail=AssetDatabase.LoadAssetAtPath<GameObject>(dir+"Resources/DeskParcel.prefab");
 box.GetComponent<Renderer>().enabled=false;var skin=Object.Instantiate(detail,box.transform,false);skin.transform.localScale=new Vector3(1/.346f,1/.34f,1/.30f);}}
return hidden+" "+desk.transform.childCount;