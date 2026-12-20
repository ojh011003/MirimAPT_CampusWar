using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using Mirim.World;
public class LiftQA{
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
 
 if(!File.Exists("Assets/World/LiftSide/103-6F_Art_Gold.asset"))LiftSide.Apply();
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
 if(!Physics.Raycast(W(-.72f,1.9f,.4f),d,out var hit,1.1f)||hit.collider.name!="103-1F_StairClosure")throw new System.Exception("Open gap");
 Shot("lobby",W(.16f,2.38f,-1.57f),W(-.14f,2.03f,.59f));
 Shot("lift",W(1.04f,2.38f,.76f),W(-1.3f,2.1f,.7f));
 Shot("down",W(-.7f,6.21f,2.58f),W(-.54f,4.98f,0));
 Shot("low",W(.74f,2.35f,.24f),W(-.18f,1.4f,2.76f));
 Shot("upper",W(-.74f,19.63f,2.76f),W(-.53f,19.55f,.1f));
 Shot("turn",W(.74f,17.34f,.24f),W(.57f,18.43f,4.76f));}
 var t=p.transform;
 void Place(float x,float y,float z){cc.enabled=false;t.position=W(x,y+.045f,z);cc.enabled=true;Physics.SyncTransforms();}
 string Loc(){var v=t.position-o;return $"{Vector3.Dot(v,u):F2} {v.y:F2} {Vector3.Dot(v,d)-c:F2}";}
 void Walk(Vector3 dir,int n){for(int i=0;i<n;i++)cc.Move(dir*.046f-Vector3.up*.05f);}
 for(int floor=0;floor<6;floor++){
 float baseY=.8f+3*floor;
 if(b>0){
 Place(-.7f,baseY,-.8f);Walk(d,32);
 if(Vector3.Dot(t.position-o,d)-c<.55f)throw new System.Exception("Front obstructed "+Loc());
 var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
 typeof(Patrol).GetMethod("LocateLift",flags).Invoke(p,null);
 if((int)typeof(Patrol).GetField("lift",flags).GetValue(p)!=b)throw new System.Exception("No lift "+Loc());
 if(!Physics.Raycast(W(-.7f,baseY+1.4f,.7f),-u,out var h,1f)||!h.collider.name.Contains("Solid_Ink"))throw new System.Exception("No wall "+Loc());
 Walk(-d,32);if(Vector3.Dot(t.position-o,d)-c>-.6f)throw new System.Exception("Blocked exit "+Loc());}
 Place(.72f,baseY,.71f);Walk(d,88);string a=Loc();Walk(-u,31);a+=" | "+Loc();Walk(-d,87);a+=" | "+Loc();if(floor==5){Walk(u,16);Walk(-d,36);}else{Walk(-d,36);}
 a+=" | "+Loc();
 if(t.position.y<baseY+2.96f||Vector3.Dot(t.position-o,d)-c>-.65f)throw new System.Exception("Exit blocked "+Loc());
 Walk(d,36);Walk(-u,floor==5?16:0);Walk(d,87);Walk(u,31);Walk(-d,88);
 if(Mathf.Abs(t.position.y-baseY)>.07f||Vector3.Dot(t.position-o,d)-c>1)throw new System.Exception("Return blocked "+Loc());
 Debug.Log("TEST "+b+" F"+floor+" "+a+" back "+Loc());
 }
 }}
}
