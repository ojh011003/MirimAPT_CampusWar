using UnityEngine;using UnityEditor;using System.Linq;using UnityEditor.SceneManagement;
var dir="Assets/World/CarKey01/";
var f=AssetDatabase.LoadAssetAtPath<GameObject>(dir+"MirimCarKey.fbx");
var palette=System.IO.File.ReadAllLines("ArtSource/CarKey01/palette.txt").Select(line=>line.Split(' ')).ToDictionary(a=>a[0]);
var preview=EditorSceneManager.NewPreviewScene();
try{
var g=(GameObject)PrefabUtility.InstantiatePrefab(f,preview);
PrefabUtility.UnpackPrefabInstance(g,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
var mr=g.GetComponentInChildren<MeshRenderer>();
var mats=mr.sharedMaterials;
for(int i=0;i<mats.Length;i++){
 var key=mats[i].name;var a=palette[key];string path=dir+key+".mat";
 var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(!mat){mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(mat,path);}
 if(key=="Nickel" || key=="Bezel" || key=="Tag"){
  mat.EnableKeyword("_EMISSION");
  mat.globalIlluminationFlags=MaterialGlobalIlluminationFlags.None;
  mat.SetColor("_EmissionColor",new Color(.12f,.067f,.015f));
 }
 ColorUtility.TryParseHtmlString("#"+a[1],out var col);mat.SetColor("_BaseColor",col);mat.SetFloat("_Metallic",float.Parse(a[2],System.Globalization.CultureInfo.InvariantCulture));mat.SetFloat("_Smoothness",float.Parse(a[3],System.Globalization.CultureInfo.InvariantCulture));EditorUtility.SetDirty(mat);mats[i]=mat;}
mr.sharedMaterials=mats;
AssetDatabase.SaveAssets();PrefabUtility.SaveAsPrefabAsset(g,dir+"MirimCarKey.prefab");
}finally{EditorSceneManager.ClosePreviewScene(preview);}
var saved=AssetDatabase.LoadAssetAtPath<GameObject>(dir+"MirimCarKey.prefab");var mesh=saved.GetComponentInChildren<MeshFilter>().sharedMesh;
return mesh.bounds.size.ToString("F5")+" slots "+mesh.subMeshCount+" valid "+saved.GetComponentInChildren<MeshRenderer>().sharedMaterials.Count(m=>m&&m.shader.isSupported&&AssetDatabase.GetAssetPath(m).StartsWith(dir))+" active scene dirty "+UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty;
