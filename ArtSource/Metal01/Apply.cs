using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using Unity.Collections;
using System.Linq;
using System.Collections.Generic;
using Mirim.World;
var sc=SceneManager.GetActiveScene();
if(sc.path!="Assets/Scenes/MirimV4.unity"||Application.isPlaying||sc.isDirty)throw new System.Exception("Wrong scene or state");
string path="Assets/World/Metal01/";
Material Mat(string k)=>AssetDatabase.LoadAssetAtPath<Material>(path+k+".mat");
void Mark(Object o){PrefabUtility.RecordPrefabInstancePropertyModifications(o);EditorUtility.SetDirty(o);}
var shared=new Dictionary<string,Mesh>();
Mesh Map(MeshFilter mf,string key,int kind){
 if(shared.TryGetValue(key,out var ready))return ready;
 var m=mf.sharedMesh;
 if(m.subMeshCount!=1)throw new System.Exception(m.name+" submesh");
 using var data=MeshUtility.AcquireReadOnlyMeshData(m);
 var md=data[0];
 using var verts=new NativeArray<Vector3>(md.vertexCount,Allocator.Temp);
 using var normals=new NativeArray<Vector3>(md.vertexCount,Allocator.Temp);
 using var uv=new NativeArray<Vector2>(md.vertexCount,Allocator.Temp);
 using var ids=new NativeArray<int>(md.GetSubMesh(0).indexCount,Allocator.Temp);
 md.GetVertices(verts);md.GetNormals(normals);md.GetUVs(0,uv);md.GetIndices(ids,0);
 var mesh=new Mesh{name=key,indexFormat=m.indexFormat};
 mesh.SetVertices(verts);mesh.SetNormals(normals);
 var coords=uv.ToArray();
 if(kind==1){
 int wing=int.Parse(key.Substring(0,3));int floor=key[4]-'1';
 float baseY=.8f+3*floor;
 var selected=new bool[verts.Length];
 for(int i=0;i<verts.Length;i++){
 var p=mf.transform.TransformPoint(verts[i]);
 float across=wing==103?p.x:p.z;
 float width=wing==101?1.15f:1.08611f;
 float u=(across-(wing==101?1.75f:21.356f))/width+.5f;
 float y=(p.y-baseY)/2.16f;
 float delta=wing==101?p.x+18.97f:wing==102?p.x+1.335f:p.z-.335f;
 if(Mathf.Abs(delta)<.027f&&u>-.005f&&u<1.005f&&y>-.001f&&y<1.001f){
 selected[i]=true;coords[i]=new Vector2(Mathf.Clamp01(u),Mathf.Clamp01(y));
 }
 }
 var keep=new List<int>();var panels=new List<int>();
 for(int i=0;i<ids.Length;i+=3){
 var list=selected[ids[i]]&&selected[ids[i+1]]&&selected[ids[i+2]]?panels:keep;
 list.Add(ids[i]);list.Add(ids[i+1]);list.Add(ids[i+2]);
 }
 if(panels.Count!=72)throw new System.Exception(key+" lift indices="+panels.Count);
 mesh.subMeshCount=2;mesh.SetTriangles(keep,0);mesh.SetTriangles(panels,1);
 }else{
 for(int i=0;i<verts.Length;i++){
 var p=verts[i];
 if(kind==0)coords[i]=new Vector2(Mathf.Max(Mathf.Abs(p.x),Mathf.Abs(p.y))/.96f,p.z/2.14f);
 else{
 var world=mf.transform.TransformPoint(p);
 var normal=mf.transform.TransformDirection(normals[i]);
 var along=Mathf.Abs(normal.x)>Mathf.Abs(normal.z)?world.z:world.x;
 float u=along*1.1f,v=world.y/1.7f;
 if(Mathf.Abs(normal.y)>.87f){u=world.x;v=world.z;}
 if(kind==2){u=along*1.75f;v=world.y/4.35f;}
 coords[i]=new Vector2(u,v);
 }
 }
 mesh.SetTriangles(ids.ToArray(),0);
 }
 mesh.uv=coords;mesh.RecalculateTangents();mesh.RecalculateBounds();
 var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path+key+".asset");
 if(existing){EditorUtility.CopySerialized(mesh,existing);Object.DestroyImmediate(mesh);mesh=existing;}
 else AssetDatabase.CreateAsset(mesh,path+key+".asset");
 shared.Add(key,mesh);return mesh;
}
var doors=Object.FindObjectsByType<ApartmentDoor>().Where(t=>t.kind==ApartmentDoor.Kind.Unit).ToArray();
var lifts=Object.FindObjectsByType<MeshFilter>().Where(t=>System.Text.RegularExpressions.Regex.IsMatch(t.name,@"^10[123]-[1-6]F_Art_Zinc$")).ToArray();
var cameras=GameObject.Find("Site security").GetComponentsInChildren<MeshFilter>().Where(t=>new[]{"Ivory","Steel","Iron","Alloy","Bolt"}.Contains(t.name.Split('_').Last().Split('.')[0])).ToArray();
if(doors.Length!=108||lifts.Length!=18||cameras.Length<10)throw new System.Exception(doors.Length+"/"+lifts.Length+"/"+cameras.Length);
var tasks=new List<(MeshFilter mf,Mesh mesh,Material[] mats)>();
foreach(var mf in lifts)tasks.Add((mf,Map(mf,mf.name,1),new[]{mf.GetComponent<Renderer>().sharedMaterial,Mat("Lift")}));
foreach(var door in doors){
 var mf=door.GetComponent<MeshFilter>();
 int num=int.Parse(door.name.Split('_')[1].Substring(4));
 var k=door.name.EndsWith("Blue")?"DoorBlue":num%2==0?"DoorSage":"DoorJade";
 tasks.Add((mf,Map(mf,"Leaf"+door.name.Substring(0,3),0),new[]{Mat(k)}));
}
foreach(var mf in cameras){
 string k=mf.name.Split('_').Last().Split('.')[0];
 var surface=k=="Ivory"?"Enamel":k=="Iron"?"Iron":k=="Steel"?"Pole":"Fitting";
 tasks.Add((mf,Map(mf,"CCTV"+mf.name,surface=="Pole"?2:3),new[]{Mat(surface)}));
}
foreach(var job in tasks){
 job.mf.sharedMesh=job.mesh;Mark(job.mf);
 var mr=job.mf.GetComponent<MeshRenderer>();mr.sharedMaterials=job.mats;Mark(mr);
}
int handles=0;
foreach(var door in doors)foreach(var mr in door.GetComponentsInChildren<MeshRenderer>()){
 if(mr.name!="Lever"&&mr.name!="Lock")continue;
 mr.sharedMaterial=Mat(mr.name=="Lever"?"Fitting":"Iron");Mark(mr);handles++;
}
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(sc);
AssetDatabase.SaveAssets();
return new{doors=doors.Length,lifts=lifts.Length,cameras=cameras.Length,handles};