using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using System.Linq;
var sc=SceneManager.GetActiveScene();
if(sc.path!="Assets/Scenes/MirimV4.unity"||(!Application.isPlaying && sc.isDirty)) throw new System.Exception("Check active scene");
string dir="Assets/World/Interiors01/";
string[] names={"Left","Right","Compact","Wide","Deep"};
var keys="Oak Chestnut Cedar Iron Steel Bolt Rubber Teal Blue Red Gold Ivory Leaf Clay Aqua Sand Grass Paper Box Glass Lamp Screen Black Roof Walnut Brass Linen Sage Denim Porcelain Cream Plank Honey Shadow Flax Wine".Split(' ');
var colors="ac6031 804328 bf743c 293334 66787c bfc3bb 20252b 247876 326183 ae4032 e0a337 d7d3bf 586839 934f42 559994 c3a47c 39574b e8e3d2 9b774e 829fa3 ffe3ab 66a3b0 12161a 364451 644332 bd9056 ddd4bf 768b80 445c69 eee9dd c8b89e be946b bd8252 3b3935 ae947b 8a4d44".Split(' ');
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
 if(k=="Plank"||k=="Honey"||k=="Walnut"){mat.mainTexture=timber;mat.mainTextureScale=new Vector2(.91f,1.91f);}
 if(k=="Brass"){mat.SetFloat("_Metallic",.68f);mat.SetFloat("_Smoothness",.68f);}
 if(k=="Glass"){
 mat.color=new Color(.46f,.73f,.74f,.29f);
 mat.SetFloat("_Surface",1);mat.SetFloat("_Blend",0);mat.SetFloat("_ZWrite",0);mat.SetFloat("_Smoothness",.94f);
 mat.SetFloat("_SrcBlend",5);mat.SetFloat("_DstBlend",10);mat.SetFloat("_SrcBlendAlpha",1);mat.SetFloat("_DstBlendAlpha",10);
 mat.SetOverrideTag("RenderType","Transparent");mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");mat.renderQueue=3000;
 mat.SetShaderPassEnabled("ShadowCaster",false);mat.SetShaderPassEnabled("DepthOnly",false);
 }
 mat.enableInstancing=true;
 AssetDatabase.CreateAsset(mat,path);return mat;
}

foreach(string n in names){
 var f=AssetDatabase.LoadAssetAtPath<GameObject>(dir+n+".fbx");
 var model=UnityEngine.Object.Instantiate(f);
 var root=new GameObject(n);
 model.transform.SetParent(root.transform,false);
 model.transform.rotation=Quaternion.Euler(0,180,0)*model.transform.rotation;
 var meshes=root.GetComponentsInChildren<MeshRenderer>();
 foreach(var o in meshes){
  string key=o.name.Split('_').Last().Split('.')[0];o.sharedMaterial=Mat(key);
  if(key=="Glass")o.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 }
 if(n!="Left"&&n!="Right"){
  float width=n=="Compact"?4.333333f:5.166667f;
  float depth=n=="Wide"?6.344f:8f;
  float y=(depth*.524f+depth-.89f)/2;
  void Solid(float x,float z,float w,float l,float h){var c=root.AddComponent<BoxCollider>();c.center=new Vector3(x,h/2,z);c.size=new Vector3(w,h,l);}
  Solid(.251f,.737f,.347f,1.09f,1.07f);
  Solid(.335f,y,.526f,1.53f,2.19f);
  Solid(width-1.864f,y+.592f,.4f,.52f,.56f);
  var lod=root.AddComponent<LODGroup>();lod.SetLODs(new[]{new LOD(.149f,meshes)});lod.RecalculateBounds();
 }
 PrefabUtility.SaveAsPrefabAsset(root,dir+n+".prefab");
 UnityEngine.Object.DestroyImmediate(root);
}
AssetDatabase.SaveAssets();
return names;
