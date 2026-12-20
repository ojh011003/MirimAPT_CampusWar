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
var root=GameObject.Find("Night shift").transform;
if(sc.isDirty||root.childCount!=13||root.GetChild(0).Find("Registration"))throw new System.Exception("Unexpected scene");
var numbers=new[]{"24가1863","81가5227","34가8712","17가6720","42가1918","69가6042","25가9075","32가0087","11가3825","72가4128","54가6162","19가2164"};
string[] digits={"111101101101111","010110010010111","111001111100111","111001111001111","101101111001001","111100111001111","111100111101111","111001001001001","111101111101111","111101111001111"};
for(int i=0;i<12;i++){
 var t=root.GetChild(i);
 t.localPosition+=t.forward*(t.name=="City"?0f:.097f);PrefabUtility.RecordPrefabInstancePropertyModifications(t);
 var tex=new Texture2D(256,64,TextureFormat.RGBA32,true);
 var random=new System.Random(55+i);
 for(int y=0;y<64;y++)for(int x=0;x<256;x++){
 float shade=(float)(.93+.06*random.NextDouble()-.18*Mathf.Exp(-y*.17f));
 bool edge=x<4||x>251||y<3||y>60||((x==9||x==246)&&y>=29&&y<=35);
 tex.SetPixel(x,y,edge?Color.gray:new Color(.96f*shade,.97f*shade,.88f*shade,1));
 }
 void Ink(int x,int y,int w,int h){
 for(int a=0;a<w;a++)for(int b=0;b<h;b++)tex.SetPixel(x+a,y+b,new Color(.055f,.065f,.066f,1));
 }
 for(int k=0;k<7;k++){
 int x=16+k*32;
 if(k==2){Ink(x,39,14,4);Ink(x+10,20,4,19);Ink(x+19,15,4,33);Ink(x+22,30,6,4);continue;}
 string glyph=digits[numbers[i][k]-'0'];
 for(int n=0;n<15;n++)if(glyph[n]=='1')Ink(x+n%3*8,12+(4-n/3)*8,8,8);
 }
 tex.Apply();AssetDatabase.CreateAsset(tex,path+"Tag"+i+".asset");
 var mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));mat.mainTexture=tex;
 mat.SetFloat("_Smoothness",.34f);AssetDatabase.CreateAsset(mat,path+"Tag"+i+".mat");
 foreach(int k in new[]{-1,1}){
 var go=GameObject.CreatePrimitive(PrimitiveType.Quad);go.name="Registration";
 UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());go.GetComponent<Renderer>().sharedMaterial=mat;
 go.transform.SetParent(t,false);go.transform.localRotation=Quaternion.Euler(0,k==1?180:0,0);
 go.transform.localPosition=new Vector3(0,.538f,k*((t.name=="City"?1.85f:t.name=="Utility"?2.195f:2.21f)+.051f));
 go.transform.localScale=new Vector3(.537f,.132f,1);
 }
}
AssetDatabase.SaveAssets();
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(sc);
return UnityEditor.SceneManagement.EditorSceneManager.SaveScene(sc);