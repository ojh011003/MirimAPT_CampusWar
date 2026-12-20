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

var rooms=GameObject.Find("Room details").transform.Cast<Transform>().ToArray();
var centers=rooms.Select(t=>t.localToWorldMatrix*Matrix4x4.Translate(new Vector3((t.name=="Compact"?4.333333f:5.166667f)-1.64f,0,0))).ToArray();
var baths=UnityEngine.Object.FindObjectsByType<ApartmentDoor>().Where(o=>o.kind==ApartmentDoor.Kind.Bathroom).ToArray();
if(centers.Length!=108||baths.Length!=108||GameObject.Find("Bath details")||sc.isDirty)throw new System.Exception("Check original");
var cache=new Dictionary<string,Mesh>();
var removed=new Dictionary<string,int>();
var updates=new List<(MeshFilter filter, Mesh mesh)>();
void Trim(MeshFilter mf,Matrix4x4[] area,string key,bool old){
 var m=mf.sharedMesh;
 if(cache.TryGetValue(key,out var ready)){if(ready!=m)updates.Add((mf,ready));return;}
 if(m.subMeshCount!=1)throw new System.Exception(key);
 using(var data=UnityEditor.MeshUtility.AcquireReadOnlyMeshData(m)){
 var md=data[0];
 using var verts=new NativeArray<Vector3>(md.vertexCount,Allocator.Temp);
 using var normals=new NativeArray<Vector3>(md.vertexCount,Allocator.Temp);
 using var uv=new NativeArray<Vector2>(md.vertexCount,Allocator.Temp);
 using var indices=new NativeArray<int>(md.GetSubMesh(0).indexCount,Allocator.Temp);
 md.GetVertices(verts);md.GetNormals(normals);md.GetUVs(0,uv);md.GetIndices(indices,0);
 var keep=new List<int>();var maps=area.Select(a=>a.inverse*mf.transform.localToWorldMatrix).ToArray();
 for(int i=0;i<indices.Length;i+=3){
 var p=(verts[indices[i]]+verts[indices[i+1]]+verts[indices[i+2]])/3f;
 bool inside=false;
 foreach(var matrix in maps){
 var q=matrix.MultiplyPoint3x4(p);
 if(q.x>.58f && q.x<1.568f && q.y>-.01f && q.y<1.96f && q.z>.157f && q.z<1.712f){inside=true;break;}
 }
 if(!inside){keep.Add(indices[i]);keep.Add(indices[i+1]);keep.Add(indices[i+2]);}
 }
 int count=(indices.Length-keep.Count)/3;
 if(count==0){cache[key]=m;return;}
 removed[key]=count;
 Mesh cleaned=null;
 if(keep.Count>0){
 cleaned=new Mesh{name=key,indexFormat=m.indexFormat};cleaned.SetVertices(verts);cleaned.SetNormals(normals);cleaned.SetUVs(0,uv);cleaned.SetTriangles(keep,0);cleaned.RecalculateTangents();
 AssetDatabase.CreateAsset(cleaned,path+key+".asset");
 }
 cache[key]=cleaned;updates.Add((mf,cleaned));
 }
}
foreach(var mf in UnityEngine.Object.FindObjectsByType<MeshFilter>()){
 var n=mf.name;
 if(!n.StartsWith("10")||!n.Contains("F_")||!(n.EndsWith("_Solid_Porcelain")||n.EndsWith("_Art_Glass")||n.EndsWith("_Art_Zinc")))continue;
 var slice=centers.Where(t=>Mathf.Abs(t.m13-mf.GetComponent<Renderer>().bounds.center.y)<2.8f).ToArray();
 Trim(mf,slice,n,true);
}
for(int i=0;i<rooms.Length;i++){
 foreach(var mf in rooms[i].GetComponentsInChildren<MeshFilter>()){
 Trim(mf,new[]{centers[i]},rooms[i].name+"_"+mf.name,false);
 }
}
var summary=removed.Where(o=>o.Key.StartsWith("10")).GroupBy(o=>o.Key.Substring(7)).Select(g=>g.Key+" "+g.Count()+" "+g.Min(a=>a.Value)+"-"+g.Max(a=>a.Value)).ToArray();
if(removed.Count(a=>a.Key.EndsWith("_Solid_Porcelain")&&a.Value==144)!=18)throw new System.Exception(string.Join(",",summary));
void Edited(UnityEngine.Object obj){PrefabUtility.RecordPrefabInstancePropertyModifications(obj);}
foreach(var u in updates){
 if(!u.mesh){var mr=u.filter.GetComponent<Renderer>();mr.enabled=false;Edited(mr);}
 else{u.filter.sharedMesh=u.mesh;Edited(u.filter);}
 var mc=u.filter.GetComponent<MeshCollider>();if(mc){mc.sharedMesh=u.mesh;Edited(mc);}
}
var root=new GameObject("Bath details");
var surfaces=new List<Renderer>();
var wash=AssetDatabase.LoadAssetAtPath<GameObject>(path+"Washroom.prefab");var panel=AssetDatabase.LoadAssetAtPath<GameObject>(path+"Panel.prefab");
foreach(var t in centers){
 var obj=(GameObject)PrefabUtility.InstantiatePrefab(wash,root.transform);
 obj.transform.SetPositionAndRotation(t.GetColumn(3),t.rotation);Edited(obj.transform);
 surfaces.Add(obj.GetComponentsInChildren<MeshRenderer>().Single(m=>m.name=="Fixed_Mirror"));
}
foreach(var d in baths){
 var obj=(GameObject)PrefabUtility.InstantiatePrefab(panel,d.transform);
 var tangent=d.name.StartsWith("101-")?Vector3.forward:d.name.StartsWith("103-")?Vector3.back:Vector3.right;
 obj.transform.SetPositionAndRotation(d.transform.position,Quaternion.LookRotation(Vector3.Cross(tangent,Vector3.up)));Edited(obj.transform);
 var mr=d.GetComponent<MeshRenderer>();mr.enabled=false;Edited(mr);
}
var mirrors=Camera.main.gameObject.AddComponent<BathMirror>();mirrors.panels=surfaces.ToArray();EditorUtility.SetDirty(mirrors);
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(sc);
AssetDatabase.SaveAssets();
return new{summary,mirrors=surfaces.Count,updated=updates.Count};
