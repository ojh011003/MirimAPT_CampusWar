using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;
public static class LiftSide {
 const string path="Assets/World/MirimV4.prefab",folder="Assets/World/LiftSide/";
 static Mesh Relocate(Transform t,Mesh src,int block,int floor,string part,bool variant){
 var mesh=Object.Instantiate(src);
 Vector3 d=block==102?Vector3.forward:Vector3.right,u=Vector3.Cross(Vector3.up,d);
 var origin=(block==102?new Vector3(0,0,19):new Vector3(19,0,-1))+1.656f*d+Vector3.up*(.8f+3*floor);
 var v=mesh.vertices;var triangles=mesh.triangles;var selected=new HashSet<int>();
 bool Match(int i){
 Vector3 p=t.TransformPoint(v[i])-origin;
 float x=Vector3.Dot(p,u),z=Vector3.Dot(p,d);
 if(part=="Solid_Ink")return x>=-1.501f&&x<=-.059f&&z>=-.001f&&z<=.121f&&p.y>=-.001f&&p.y<2.801f;
 if(part=="Art_Zinc")return x>=-1.36f&&x<=-.2f&&z>=-.052f&&z<=-.008f&&p.y>=-.001f&&p.y<=2.161f;
 return x>=-1.46f&&x<=-.08f&&z>=-.092f&&z<=-.028f&&p.y>1.24f&&p.y<2.75f;}
 int count=0;
 for(int i=0;i<triangles.Length;i+=3){
 if(!Match(triangles[i])||!Match(triangles[i+1])||!Match(triangles[i+2]))continue;
 count++;for(int j=0;j<3;j++)selected.Add(triangles[i+j]);}
 Debug.Log("LIFT "+t.name+" "+count+" "+src.name);
 if(part=="Solid_Ink"?count!=12:part=="Art_Zinc"?count!=24:count<=12)throw new System.Exception("Geometry "+t.name+" "+count);
 var normals=mesh.normals;var tangents=mesh.tangents;
 Vector3 Rotate(Vector3 q)=>t.InverseTransformDirection(Quaternion.AngleAxis(-90,Vector3.up)*t.TransformDirection(q));
 foreach(int i in selected){
 Vector3 p=t.TransformPoint(v[i])-origin;
 float x=Vector3.Dot(p,u),z=Vector3.Dot(p,d);
 v[i]=t.InverseTransformPoint(origin+d*(.7f+(x+.78f)*.94444444f)+u*(-1.365f-z*(part=="Solid_Ink"?.18f:1f))+Vector3.up*p.y);
 normals[i]=Rotate(normals[i]);
 if(tangents.Length>0){var q=Rotate(tangents[i]);tangents[i]=new Vector4(q.x,q.y,q.z,tangents[i].w);}}
 mesh.vertices=v;mesh.normals=normals;if(tangents.Length>0)mesh.tangents=tangents;mesh.RecalculateBounds();
 mesh.name=variant?src.name:t.name;
 if(variant){EditorUtility.CopySerialized(mesh,src);EditorUtility.SetDirty(src);return src;}
 AssetDatabase.CreateAsset(mesh,folder+t.name+".asset");return mesh;
 }
 public static void Apply(){
 if(AssetDatabase.IsValidFolder("Assets/World/LiftSide"))throw new System.Exception("Already installed");
 AssetDatabase.CreateFolder("Assets/World","LiftSide");
 var g=PrefabUtility.LoadPrefabContents(path);
 try{
 var wall=g.transform.Find("103-1F_StairClosure");
 wall.position=new Vector3(21.996f,2.2f,-.28f);wall.localScale=new Vector3(.12f,2.8f,1.34f);
 var twin=Object.Instantiate(wall,g.transform);twin.name="102-1F_StairClosure";twin.position=new Vector3(-.72f,2.2f,21.996f);twin.localScale=new Vector3(1.34f,2.8f,.12f);
 for(int block=102;block<=103;block++)for(int floor=0;floor<6;floor++)
 foreach(var part in new[]{"Solid_Ink","Art_Zinc","Art_Gold"}){
 var t=g.transform.Find($"{block}-{floor+1}F_{part}");
 var mf=t.GetComponent<MeshFilter>();mf.sharedMesh=Relocate(t,mf.sharedMesh,block,floor,part,false);
 if(t.TryGetComponent<MeshCollider>(out var mc))mc.sharedMesh=mf.sharedMesh;
 if(part=="Art_Zinc")Relocate(t,AssetDatabase.LoadAssetAtPath<Mesh>("Assets/World/Bath01/"+t.name+".asset"),block,floor,part,true);
 }
 PrefabUtility.SaveAsPrefabAsset(g,path);AssetDatabase.SaveAssets();
 }finally{PrefabUtility.UnloadPrefabContents(g);}
 }
}
