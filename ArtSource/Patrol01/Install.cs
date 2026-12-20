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
if(sc.isDirty||GameObject.Find("Night shift"))throw new System.Exception("check original");
var bays=new[]{2,5,8,10,14,20,24,31,33,35,40,49};
var centers=bays.Select(n=>new Vector3(((n-1)%13<4?-23.3f:-16.7f)+(n-1)%13*2.6f,-3.8f,new[]{-12.5f,-1.5f,13.3f,24.3f}[(n-1)/13])).ToArray();
var updates=new List<(MeshFilter filter, Mesh mesh)>();
var counts=new List<string>();
foreach(var mf in UnityEngine.Object.FindObjectsByType<MeshFilter>()){
 var n=mf.name;
 bool garage=n.StartsWith("B1-Garage_")&&!n.Contains("Leaf")&&new[]{"Ink","Rust","Glass","White","Zinc","Blue"}.Contains(n.Split('_').Last());
 bool office=mf.transform.parent&&mf.transform.parent.name=="Facilities_Office";
 if(!garage&&!office&&!n.StartsWith("Ground-Guard_Art_")&&n!="Ground-Guard_Solid_Wood")continue;
 var m=mf.sharedMesh;
 if(m.subMeshCount!=1)throw new System.Exception(n);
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
 bool remove=n=="Ground-Guard_Solid_Wood" || (garage? q.y< -2.09f && q.y> -3.799f && centers.Any(p=>Mathf.Abs(p.x-q.x)<1.13f&&Mathf.Abs(p.z-q.z)<2.29f):
 Mathf.Abs(q.x+6.5f)<1.4f&&q.z> -22.83f&&q.z< -21.42f&&q.y<1.41f);
 if(!remove)keep.AddRange(new[]{indices[i],indices[i+1],indices[i+2]});
 }
 if(keep.Count==indices.Length)continue;
 counts.Add(n+" "+(indices.Length-keep.Count)/3+" kept "+keep.Count/3);
 Mesh cleaned=null;
 if(keep.Count>0){
 cleaned=new Mesh{name=n,indexFormat=m.indexFormat};cleaned.SetVertices(verts);cleaned.SetNormals(normals);cleaned.SetUVs(0,uv);cleaned.SetTriangles(keep,0);cleaned.RecalculateTangents();
 AssetDatabase.CreateAsset(cleaned,path+n+".asset");
 }
 updates.Add((mf,cleaned));
}
void Edited(UnityEngine.Object o){PrefabUtility.RecordPrefabInstancePropertyModifications(o);EditorUtility.SetDirty(o);}
foreach(var u in updates){
 if(!u.mesh){var mr=u.filter.GetComponent<Renderer>();mr.enabled=false;Edited(mr);}
 else{u.filter.sharedMesh=u.mesh;Edited(u.filter);}
 var mc=u.filter.GetComponent<MeshCollider>();if(mc){mc.sharedMesh=u.mesh;mc.enabled=u.mesh!=null;Edited(mc);}
}
var root=new GameObject("Night shift");
for(int i=0;i<=12;i++){
 var nm=i==12?"Station":new[]{"City","Utility","City","Sedan","Sedan","Utility","Sedan","City","Sedan","Utility","City","Utility"}[i];
 var obj=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path+nm+".prefab"),root.transform);
 obj.transform.SetPositionAndRotation(i==12?new Vector3(-6.5f,0,-22.5f):centers[i],Quaternion.Euler(0,i<12&&((bays[i]-1)/13)%2==1?180:0,0));Edited(obj.transform);
 if(i==12)continue;
 var paint=AssetDatabase.LoadAssetAtPath<Material>(path+new[]{"Silver","Paint","Merlot","Pearl","Forest"}[i%5]+".mat");
 foreach(var mr in obj.GetComponentsInChildren<MeshRenderer>())if(mr.sharedMaterial.name=="Paint"){mr.sharedMaterial=paint;Edited(mr);}
}
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(sc);
AssetDatabase.SaveAssets();return string.Join("\n",counts);