using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using System.Linq;
var sc=SceneManager.GetActiveScene();
if(sc.path!="Assets/Scenes/MirimV4.unity"||(!Application.isPlaying && sc.isDirty)) throw new System.Exception("Check active scene");
string dir="Assets/World/Facilities01/";
string[] names={"Benches","Play","Bikes","Gym","Pavilion","Services","Office"};
var keys="Oak Chestnut Cedar Iron Steel Bolt Rubber Teal Blue Red Gold Ivory Leaf Clay Aqua Sand Grass Paper Box Glass Lamp Screen Black Roof".Split(' ');
var colors="ac6031 804328 bf743c 293334 66787c bfc3bb 20252b 247876 326183 ae4032 e0a337 d7d3bf 586839 934f42 559994 c3a47c 39574b e8e3d2 9b774e 829fa3 ffe3ab 66a3b0 12161a 364451".Split(' ');
Texture2D Surface(string type){
 string path=dir+type+".png";
 var tx=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
 if(tx)return tx;
 tx=new Texture2D(512,512,TextureFormat.RGB24,false);
 var pixels=new Color32[512*512];
 for(int j=0;j<512;j++)for(int i=0;i<512;i++){
 float u=i/512f,v=j/512f;
 float n=Mathf.PerlinNoise(u*6,v*6),f=Mathf.PerlinNoise(u*150,v*150);
 float w=u+.009f*Mathf.Sin(v*12.56f)+.022f*Mathf.PerlinNoise(u*7,v*3);
 float t=type=="Grain"?.51f+.31f*Mathf.PerlinNoise(w*120,v*3)+.13f*f+.05f*Mathf.Sin(480*w):.62f+.23f*n+.15f*f;
 pixels[i+512*j]=new Color(t,t,t,1);
 }
 tx.SetPixels32(pixels);tx.Apply();System.IO.File.WriteAllBytes(path,tx.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tx);AssetDatabase.ImportAsset(path);return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
}
var timber=Surface("Grain");var paint=Surface("Patina");
Material Mat(string k){
 var path=dir+k+".mat";
 var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
 if(mat)return mat;
 int id=System.Array.IndexOf(keys,k);
 ColorUtility.TryParseHtmlString("#"+colors[id],out var color);
 mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));mat.color=color;
 mat.mainTexture=id<3?timber:paint;mat.mainTextureScale=id<3?new Vector2(.66f,2.1f):Vector2.one*.62f;
 mat.SetFloat("_Metallic",id>=3&&id<=5?.62f:.06f);
 mat.SetFloat("_Smoothness",id==5?.8f:id<=5?.47f:id==6||id==13?.18f:.34f);
 if(k=="Screen"||k=="Lamp"){mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",color.linear*.68f);}
 AssetDatabase.CreateAsset(mat,path);return mat;
}
var old=UnityEngine.Object.FindObjectsByType<MeshRenderer>().Where(m=>m.name.StartsWith("Ground-")).ToArray();
foreach(string nm in names){
 if(GameObject.Find("Facilities_"+nm))continue;
 var asset=AssetDatabase.LoadAssetAtPath<GameObject>(dir+nm+".fbx");
 if(!asset)throw new System.Exception(nm);
 var obj=Application.isPlaying?UnityEngine.Object.Instantiate(asset):(GameObject)PrefabUtility.InstantiatePrefab(asset);
 obj.name="Facilities_"+nm;obj.transform.rotation=Quaternion.Euler(0,180,0)*obj.transform.rotation;
 foreach(var mr in obj.GetComponentsInChildren<MeshRenderer>()){
  mr.sharedMaterial=Mat(mr.name.Split('_').Last().Split('.')[0]);
  if(!Application.isPlaying)PrefabUtility.RecordPrefabInstancePropertyModifications(mr);
 }
 if(!Application.isPlaying){PrefabUtility.RecordPrefabInstancePropertyModifications(obj.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(obj);}
 foreach(var mr in old){
 string key=mr.name.Substring(7);
 bool hide=nm switch{
 "Benches"=>key=="Play_Solid_Wood"||key=="Play_Solid_Ink",
 "Play"=>key.StartsWith("Play_"),
 "Bikes"=>key=="Bikes_Art_Ink"||key=="Bikes_Art_Blue"||key=="Bikes_Solid_Jade",
 "Gym"=>key.StartsWith("Gym_")&&!key.EndsWith("Concrete"),
 "Pavilion"=>key.StartsWith("Pavilion_"),
 "Services"=>key.StartsWith("Recycling_Solid_")&&!key.EndsWith("Ink")&&!key.EndsWith("Window")&&!key.EndsWith("Jade")||key=="Smoking_Solid_Wood",
 _=>false};
 if(hide){mr.enabled=false;if(!Application.isPlaying)PrefabUtility.RecordPrefabInstancePropertyModifications(mr);}
 }
}
AssetDatabase.SaveAssets();
if(!Application.isPlaying){UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(sc);UnityEditor.SceneManagement.EditorSceneManager.SaveScene(sc);}
return names.Select(n=>GameObject.Find("Facilities_"+n).GetComponentsInChildren<MeshRenderer>().Length).ToArray();
