using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;
public static class StairFix {
 public static void Apply(){
 const string path="Assets/World/MirimV4.prefab";
 var g=PrefabUtility.LoadPrefabContents(path);
 try{
 if(g.transform.Find("103-1F_StairClosure"))throw new System.Exception("Already applied");
 if(!AssetDatabase.IsValidFolder("Assets/World/StairAccess"))AssetDatabase.CreateFolder("Assets/World","StairAccess");
 for(int b=0;b<3;b++){
 var t=g.transform.Find((101+b)+"-Roof_Solid_Ink");
 var mf=t.GetComponent<MeshFilter>();var mc=t.GetComponent<MeshCollider>();
 var mesh=Object.Instantiate(mf.sharedMesh);
 var old=mesh.triangles;var v=mesh.vertices;
 var keep=new List<int>();int removed=0;
 var d=b==0?Vector3.left:b==1?Vector3.forward:Vector3.right;
 var o=b==0?new Vector3(-16.92f,0,-1):b==1?new Vector3(0,0,19):new Vector3(19,0,-1);
 float offset=b==0?2.08f:1.656f;
 bool Crossbar(int i){
 var p=t.TransformPoint(v[i])-o;
 return Mathf.Abs(Vector3.Dot(p,d)-offset-4.12f)<.045f && Vector3.Dot(p,Vector3.Cross(Vector3.up,d))>.08f && Mathf.Abs(p.y-19.3f)<.51f;}
 for(int i=0;i<old.Length;i+=3){
 if(Crossbar(old[i])&&Crossbar(old[i+1])&&Crossbar(old[i+2]))removed++;
 else {keep.Add(old[i]);keep.Add(old[i+1]);keep.Add(old[i+2]);}}
 Debug.Log("TEST removed "+removed+" of "+old.Length/3);
 if(removed!=12||keep.Count!=72)throw new System.Exception("Unexpected guard shape");
 mesh.triangles=keep.ToArray();mesh.RecalculateBounds();mesh.name="RoofRail"+(101+b);
 AssetDatabase.CreateAsset(mesh,"Assets/World/StairAccess/"+mesh.name+".asset");mf.sharedMesh=mc.sharedMesh=mesh;
 }
 var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.name="103-1F_StairClosure";
 wall.transform.position=new Vector3(19+1.656f+.76f,.8f+1.4f,-1+.67f);
 wall.transform.localScale=new Vector3(1.28f,2.8f,1.44f);
 wall.GetComponent<MeshRenderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/World/Cream.mat");
 wall.transform.SetParent(g.transform,true);
 PrefabUtility.SaveAsPrefabAsset(g,path);
 }finally{PrefabUtility.UnloadPrefabContents(g);}
 }
}
