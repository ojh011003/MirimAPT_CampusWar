using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using Mirim.World;
public class StairQA{
 static void Picture(Camera camera,string name){
 var rt=new RenderTexture(960,540,24);
 camera.targetTexture=rt;camera.Render();camera.Render();
 RenderTexture.active=rt;
 var tex=new Texture2D(960,540,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,960,540),0,0);tex.Apply();
 File.WriteAllBytes(name+".jpg",tex.EncodeToJPG(94));
 RenderTexture.active=null;camera.targetTexture=null;
 Object.DestroyImmediate(tex);Object.DestroyImmediate(rt);
 }

 public static void Run(){
 
 var s=EditorSceneManager.OpenScene("Assets/Scenes/MirimV4.unity");
 var p=Object.FindAnyObjectByType<Patrol>();var cc=p.GetComponent<CharacterController>();var cam=p.GetComponentInChildren<Camera>();
 foreach(var r in Object.FindObjectsByType<Collider>(FindObjectsSortMode.None))if(r.name.Contains("Roof")&&r.name.Contains("Leaf"))Debug.Log("TEST "+r.name+" "+r.bounds);
 for(int b=0;b<3;b++){
 Vector3 o=b==0?new(-16.92f,0,-1):b==1?new(0,0,19):new(19,0,-1);
 var d=b==0?Vector3.left:b==1?Vector3.forward:Vector3.right;var u=Vector3.Cross(Vector3.up,d);
 float c=b==0?2.08f:1.656f;
 Vector3 W(float x,float y,float z)=>o+x*u+(z+c)*d+Vector3.up*y;
 void Shot(string id,Vector3 pos,Vector3 dest){cam.transform.position=pos;cam.transform.LookAt(dest);cam.fieldOfView=76;Picture(cam,id);}
 if(b==2){
 Shot("side",W(.73f,2.34f,.87f),W(-.5f,2.04f,.44f));
 for(int i=0;i<3;i++){
 float depth=.21f+i*.51f;
 if(!Physics.Raycast(W(.7f,1.92f,depth),-u,out var h,1.7f)||h.collider.name!="103-1F_StairClosure"||h.distance>.67f)throw new System.Exception("Side gap "+depth);}
 if(!Physics.Raycast(W(-.78f,2,-.84f),d,out var face,1f)||face.collider.name!="103-1F_Solid_Ink")throw new System.Exception("Lift face");
 Shot("gap",W(.29f,2.34f,-1.34f),W(.25f,1.45f,1.4f));
 Shot("low",W(.74f,2.35f,.24f),W(-.18f,1.4f,2.76f));
 Shot("upper",W(-.74f,19.63f,2.76f),W(-.53f,19.55f,.1f));
 Shot("turn",W(.74f,17.34f,.24f),W(.57f,18.43f,4.76f));}
 var t=p.transform;
 void Place(float x,float y,float z){cc.enabled=false;t.position=W(x,y+.045f,z);cc.enabled=true;Physics.SyncTransforms();}
 string Loc(){var v=t.position-o;return $"{Vector3.Dot(v,u):F2} {v.y:F2} {Vector3.Dot(v,d)-c:F2}";}
 void Walk(Vector3 dir,int n){for(int i=0;i<n;i++)cc.Move(dir*.046f-Vector3.up*.05f);}
 if(b==2){
 Place(.72f,.8f,.68f);Walk(-u,26);if(Vector3.Dot(t.position-o,u)<.25f)throw new System.Exception("Lift intrusion "+Loc());
 Place(.72f,.8f,-.81f);Walk(-u,33);if(Vector3.Dot(t.position-o,u)>-.6f)throw new System.Exception("Lift inaccessible "+Loc());
 Debug.Log("TEST lift OK "+Loc());}
 for(int floor=0;floor<6;floor++){
 if(floor!=5 && !(b==2 && floor==0))continue;float baseY=.8f+3*floor;
 Place(.72f,baseY,.71f);Walk(d,88);string a=Loc();Walk(-u,31);a+=" | "+Loc();Walk(-d,87);a+=" | "+Loc();if(floor==5){Walk(u,16);Walk(-d,36);}else{Walk(u,31);Walk(-d,36);}
 a+=" | "+Loc();
 if(t.position.y<baseY+2.96f||Vector3.Dot(t.position-o,d)-c>-.65f)throw new System.Exception("Exit blocked "+Loc());
 Walk(d,36);Walk(-u,floor==5?16:31);Walk(d,87);Walk(u,31);Walk(-d,88);
 if(Mathf.Abs(t.position.y-baseY)>.07f||Vector3.Dot(t.position-o,d)-c>1)throw new System.Exception("Return blocked "+Loc());
 Debug.Log("TEST "+b+" F"+floor+" "+a+" back "+Loc());
 }
 }}
}
