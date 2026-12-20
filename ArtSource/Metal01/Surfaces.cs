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
foreach(var k in new[]{"DoorJade","DoorSage","DoorBlue","Lift","Pole","Enamel","Iron","Fitting"}){
 foreach(var suffix in new[]{"","Normal","Metal"}){
 var importer=(TextureImporter)AssetImporter.GetAtPath(path+k+suffix+".png");
 importer.textureType=suffix=="Normal"?TextureImporterType.NormalMap:TextureImporterType.Default;
 importer.sRGBTexture=suffix=="";
 importer.wrapMode=k.StartsWith("Door")||k=="Lift"?TextureWrapMode.Clamp:TextureWrapMode.Repeat;
 importer.anisoLevel=4;
 importer.textureCompression=TextureImporterCompression.CompressedHQ;
 importer.SaveAndReimport();
 }
 var mat=AssetDatabase.LoadAssetAtPath<Material>(path+k+".mat");
 if(!mat){mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(mat,path+k+".mat");}
 mat.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(path+k+".png"));
 mat.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(path+k+"Normal.png"));
 mat.SetTexture("_MetallicGlossMap",AssetDatabase.LoadAssetAtPath<Texture2D>(path+k+"Metal.png"));
 mat.SetFloat("_Smoothness",1);mat.SetFloat("_BumpScale",k=="Lift"?.55f:.8f);
 mat.EnableKeyword("_METALLICSPECGLOSSMAP");mat.EnableKeyword("_NORMALMAP");
 mat.enableInstancing=true;EditorUtility.SetDirty(mat);
}
AssetDatabase.SaveAssets();return "materials ready";