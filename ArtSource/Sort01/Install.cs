using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using Unity.Collections;
using System.Linq;
using System.Collections.Generic;
using Mirim.World;
var sc=SceneManager.GetActiveScene();
if(sc.path!="Assets/Scenes/MirimV4.unity"||Application.isPlaying||sc.isDirty)throw new System.Exception("Check scene");
string path="Assets/World/Sort01/";
if(GameObject.Find("Recycling"))throw new System.Exception("Already present");
void Mark(Object obj){PrefabUtility.RecordPrefabInstancePropertyModifications(obj);EditorUtility.SetDirty(obj);}
var report=new List<string>();
void Trim(MeshFilter mf){
 var m=mf.sharedMesh;
 using var data=UnityEditor.MeshUtility.AcquireReadOnlyMeshData(m);
 var md=data[0];
 using var verts=new NativeArray<Vector3>(md.vertexCount,Allocator.Temp);
 using var normals=new NativeArray<Vector3>(md.vertexCount,Allocator.Temp);
 using var uv=new NativeArray<Vector2>(md.vertexCount,Allocator.Temp);
 using var indices=new NativeArray<int>(md.GetSubMesh(0).indexCount,Allocator.Temp);
 md.GetVertices(verts);md.GetNormals(normals);md.GetUVs(0,uv);md.GetIndices(indices,0);
 var keep=new List<int>();
 for(int i=0;i<indices.Length;i+=3){
 var q=mf.transform.TransformPoint((verts[indices[i]]+verts[indices[i+1]]+verts[indices[i+2]])/3f);
 if(q.x>4.18f&&q.x<9.6f&&q.z> -22.4f&&q.z< -21.05f&&q.y<1.45f)continue;
 keep.AddRange(new[]{indices[i],indices[i+1],indices[i+2]});
 }
 var count=(indices.Length-keep.Count)/3;
 if(count<=0||keep.Count==0)throw new System.Exception(mf.name);
 var mesh=new Mesh{name=mf.name,indexFormat=m.indexFormat};
 mesh.SetVertices(verts);mesh.SetNormals(normals);mesh.SetUVs(0,uv);mesh.SetTriangles(keep,0);mesh.RecalculateTangents();
 AssetDatabase.CreateAsset(mesh,path+mf.name+".asset");
 mf.sharedMesh=mesh;Mark(mf);
 if(mf.TryGetComponent<MeshCollider>(out var mc)){mc.sharedMesh=mesh;Mark(mc);}
 report.Add(mf.name+" "+count);
}
foreach(var k in new[]{"Ink","Jade","Saffron","Blue","Moss"}){
 var go=GameObject.Find("Ground-Recycling_Solid_"+k);
 if(k=="Ink"||k=="Jade")Trim(go.GetComponent<MeshFilter>());
 else{
 var mc=go.GetComponent<MeshCollider>();mc.enabled=false;Mark(mc);
 var mr=go.GetComponent<MeshRenderer>();mr.enabled=false;Mark(mr);
 }
}
foreach(var mr in GameObject.Find("Facilities_Services").GetComponentsInChildren<MeshRenderer>()){
 if(mr.name=="Fixed_Iron.001"||mr.name=="Fixed_Steel.001")Trim(mr.GetComponent<MeshFilter>());
 else if(mr.bounds.center.z< -20&&mr.bounds.center.x>4&&mr.bounds.center.x<10){mr.enabled=false;Mark(mr);}
}
var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path+"Recycling.prefab"));
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(sc);
AssetDatabase.SaveAssets();
return string.Join(", ",report)+" "+root.GetComponentsInChildren<RecyclingBin>().Length;