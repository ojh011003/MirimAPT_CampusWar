using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.InputSystem;

namespace Mirim.Atmosphere {
 [DefaultExecutionOrder(110)]
 public sealed class Monsoon : MonoBehaviour {
 public Camera viewer;
 public Material veil,rain,glass;
 public Volume grade;
 Volume[] grades;
 public AudioSource outside,inside;
 public AudioLowPassFilter muffler;
 public Renderer storm,air;
 public bool enabledLook=true;
 public string zone;
 public Color tint;
 public float density;
 float shelter,booth,wind;
 bool ready;
 void Start(){
    outside.Play();inside.Play();
    Apply(true);
 }
 void LateUpdate(){
   if(Keyboard.current!=null && Keyboard.current.f8Key.wasPressedThisFrame)enabledLook=!enabledLook;
   Apply(false);
 }
 public void Apply(bool snap){
   var p=viewer.transform.position;float x=p.x,y=p.y,z=p.z;
   bool guard=In(x,-8.51f,-4.49f)&&In(z,-23,-20)&&y<3.12f;
   bool below=y<.05f;
   bool roof=y>19.5f;
   bool west=In(z,-18,16)&&In(x,-27,-16.92f);
   bool east=In(z,-18,16)&&In(x,19,27);
   bool north=In(x,-17,17)&&In(z,19,27);
   float d=west?-16.92f-x:east?x-19:z-19;
   float side=west||east?z+1:x;
   float c=west?2.08f:1.656f;
   bool core=(west||north||east)&&Mathf.Abs(side)<1.5f&&d>c&&d<c+5.5f;
   bool covered=(west||north||east)&&(!roof||core);
   bool flat=covered&&!core&&d>c;
   bool porch=y<3.35f&&
      ((In(x,-16.92f,-14.95f)||In(x,16.27f,19))&&Mathf.Abs(z+1)<1.8f||In(z,16.27f,19)&&Mathf.Abs(x)<1.8f);
   bool under=guard||below||covered||porch;
   zone=below?"B1":guard?"Guard":core?"Stairs":flat?"Home":covered?"Gallery":roof?"Roof":"Court";
   float damp=below?.99f:guard?.94f:flat?.92f:core?.85f:under?.48f:0;
   float k=snap||!ready?1:1-Mathf.Exp(-Time.deltaTime*3.8f);
   shelter=Mathf.Lerp(shelter,damp,k);booth=Mathf.Lerp(booth,guard?1:0,k);
   wind=Mathf.Lerp(wind,roof&&!core?1:0,k);
   Color target=below?new Color(.054f,.115f,.122f):guard?new Color(.18f,.136f,.076f):
       core?new Color(.17f,.165f,.092f):flat?new Color(.15f,.125f,.075f):
       covered?new Color(.105f,.153f,.126f):new Color(.083f,.131f,.169f);
   float thick=below?.064f:guard?.031f:flat?.039f:core?.078f:covered?.059f:roof?.086f:.055f;
   tint=Color.Lerp(tint,target,k);density=Mathf.Lerp(density,thick,k);
   float mix=enabledLook?1:0;
   Shader.SetGlobalFloat("_MirimRainWeight",mix);
   Vector4 eye=new Vector4(x,y,z,mix);
   veil.SetVector("_WatchEye",eye);glass.SetVector("_WatchEye",eye);
   veil.SetVector("_MistTone",new Vector4(tint.r,tint.g,tint.b,density));
   rain.SetVector("_WatchEye",eye);rain.SetVector("_Squall",new Vector4(mix*(1+wind*.4f),wind,0,0));
   storm.enabled=enabledLook&&!below;air.enabled=enabledLook;
   if(grades==null)grades=GetComponentsInChildren<Volume>();foreach(var v in grades)v.weight=mix;
   outside.volume=mix*Mathf.Lerp(.55f,.072f,shelter)*(1-.83f*booth)*(1+wind*.18f);
   inside.volume=mix*booth*.45f;
   muffler.cutoffFrequency=Mathf.Lerp(15000,540,Mathf.Sqrt(shelter));
   ready=true;
 }
 static bool In(float v,float a,float b)=>v>=a&&v<=b;
 }
}
