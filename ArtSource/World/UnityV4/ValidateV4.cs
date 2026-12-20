using UnityEngine;
using UnityEditor.SceneManagement;
using System.Reflection;
using System.Linq;
using System.IO;
using Mirim.World;
using static Mirim.World.ApartmentDoor;
public static class ValidateV4 {
 static int errors;
 static void Check(bool condition,string detail){
  if(condition)return;
  if(++errors<=60)Debug.Log("FAIL "+detail);
 }
 static void Picture(Camera camera,string name){
 var rt=new RenderTexture(960,540,24);
 camera.targetTexture=rt;camera.Render();camera.Render();
 RenderTexture.active=rt;
 var tex=new Texture2D(960,540,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,960,540),0,0);tex.Apply();
 File.WriteAllBytes(name+".jpg",tex.EncodeToJPG(94));
 RenderTexture.active=null;camera.targetTexture=null;
 Object.DestroyImmediate(tex);Object.DestroyImmediate(rt);
 }
 public static void Rebuild(){BuildMirimV4.Build();CheckMap();}
 public static void CheckMap(){
 var scene=EditorSceneManager.OpenScene("Assets/Scenes/MirimV4.unity");
 var patrol=Object.FindAnyObjectByType<Patrol>();var cc=patrol.GetComponent<CharacterController>();var t=patrol.transform;
 var cam=patrol.GetComponentInChildren<Camera>();
 var flags=BindingFlags.Instance|BindingFlags.NonPublic;
 typeof(Patrol).GetField("eye",flags).SetValue(patrol,cam.transform);
 var doors=Object.FindObjectsByType<ApartmentDoor>(FindObjectsSortMode.None);
 var entries=doors.Where(d=>d.kind==Kind.Unit).ToArray();
 Check(entries.Length==108 && doors.Length==438,"count");
 foreach(var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
  Check(r.sharedMaterial && r.GetComponent<MeshFilter>().sharedMesh,"material/mesh "+r.name);
 foreach(var d in doors){
  typeof(ApartmentDoor).GetMethod("Awake",flags).Invoke(d,null);
  if(d.kind==Kind.Lobby||d.kind==Kind.Bedroom)Check(d.partner && d.partner.partner==d,"pair "+d.name);
 }
 void Pose(ApartmentDoor d,float amount){
 object[] args={amount,null,null};
 typeof(ApartmentDoor).GetMethod("Pose",flags).Invoke(d,args);
 d.transform.SetPositionAndRotation((Vector3)args[1],(Quaternion)args[2]);
 }
 void Place(Vector3 p,Vector3 face){
 cc.enabled=false;t.position=p+Vector3.up*.035f;t.rotation=Quaternion.LookRotation(face);cc.enabled=true;
 Physics.SyncTransforms();
 }
 void Go(Vector3 d,int count){for(int j=0;j<count;j++)cc.Move(d*.047f-Vector3.up*.04f);}
 Picture(cam,"Start");
 var sample=entries.First(d=>d.label=="102   /   102");
 Debug.Log("V4 sample "+sample.transform.position+" "+sample.GetComponent<BoxCollider>().bounds);
 foreach(var d in entries){
  Vector3 inward=d.name.StartsWith("101")?Vector3.left:d.name.StartsWith("102")?Vector3.forward:Vector3.right;
  var center=d.transform.position+Vector3.Cross(Vector3.up,inward)*.48f;
  Place(center-inward*1.12f,inward);
  Check(patrol.Target()==d,"aim "+d.name+" "+patrol.Target());
  if(d==sample)Picture(cam,"Closed");
  Go(inward,34);
  Check(Vector3.Dot(t.position-center,inward)<0,"closed "+d.name);
  Pose(d,1);Place(center-inward*1.12f,inward);
  if(d==sample)Picture(cam,"Open");
  Go(inward,41);
  Check(Vector3.Dot(t.position-center,inward)>.67f,"in "+d.name+" "+t.position+" "+center);
  if(d==sample)Picture(cam,"Inside");
  Go(-inward,41);
  Check(Vector3.Dot(t.position-center,inward)<-.95f,"out "+d.name);
  Pose(d,0);
 }
 foreach(var d in doors)Pose(d,1);
 Physics.SyncTransforms();
 foreach(var d in doors.Where(d=>d.kind==Kind.Bathroom || (d.kind==Kind.Bedroom&&d.name.Contains("L_Timber")))){
  var inner=d.name.StartsWith("101")?Vector3.left:d.name.StartsWith("102")?Vector3.forward:Vector3.right;
  var right=Vector3.Cross(Vector3.up,inner);
  var v=d.kind==Kind.Bathroom?right:inner;
  var origin=d.transform.position-d.slide-Vector3.up*(d.kind==Kind.Bathroom?1.035f:1.08f);
  if(d.kind==Kind.Bedroom)origin+=right*.53f;
  Place(origin-v*.52f,v);Go(v,23);
  Check(Vector3.Dot(t.position-origin,v)>.42f,"slide "+d.name+" "+t.position+" "+origin);
 }
 foreach(var v in new[]{Vector3.left,Vector3.forward,Vector3.right}){
  var ctr=v==Vector3.left?new Vector3(-16.92f,0,-1):v==Vector3.right?new Vector3(19,0,-1):new Vector3(0,0,19);
  Place(ctr-3.2f*v,v);Go(v,89);
  Check(t.position.y>.76f && Vector3.Dot(t.position-ctr,v)>.78f,"lobby "+t.position);
  Go(-v,89);Check(t.position.y<.1f,"return "+t.position);
 }
 Place(new(11.96f,0,-14),Vector3.back);
 Go(Vector3.back,151);Go(Vector3.right,36);Go(Vector3.forward,150);
 Check(t.position.y< -3.7f,"garage "+t.position);
 Go(Vector3.back,150);Go(Vector3.left,36);Go(Vector3.forward,151);
 Check(Mathf.Abs(t.position.y)<.12f,"garage return "+t.position);
 Debug.Log("V4 result "+errors+" issues. Count "+entries.Length+" units "+doors.Length+" leaves");
 if(errors>0)throw new System.Exception("Failed V4 verification");
 }
}
