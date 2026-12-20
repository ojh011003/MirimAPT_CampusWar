using UnityEngine;using UnityEditor;using System.Linq;using Mirim.World;using System.IO;using System.Collections.Generic;
string dir="Assets/World/Opening/Resources/Breaker02/",src=@"C:/Projects/MirimAPT_CampusWar/ArtSource/Breaker02/";
Texture2D Read(string key){var tx=new Texture2D(2,2,TextureFormat.RGBA32,false,true);tx.LoadImage(File.ReadAllBytes(src+"PaintedMetal013_1K-JPG_"+key+".jpg"));return tx;}
var color=Read("Color");var c=color.GetPixels32();var rough=Read("Roughness");var rr=rough.GetPixels32();var metal=Read("Metalness");var mm=metal.GetPixels32();
for(int i=0;i<c.Length;i++){
 var a=c[i];float rust=Mathf.Clamp01((a.r-a.b-16)/73f);float lum=(a.r+2*a.g+a.b)/1020f;
 var grey=new Color(.30f+.45f*lum,.36f+.48f*lum,.34f+.46f*lum);
 c[i]=Color.Lerp(grey,new Color(a.r/300f,a.g/320f,a.b/345f),rust*.86f);
 mm[i]=new Color32((byte)(22+mm[i].r*.52f),0,0,(byte)(158-rr[i].r*.39f));
}
color.SetPixels32(c);color.Apply();metal.SetPixels32(mm);metal.Apply();
File.WriteAllBytes(dir+"Enamel.png",color.EncodeToPNG());File.WriteAllBytes(dir+"Wear.png",metal.EncodeToPNG());
File.Copy(src+"PaintedMetal013_1K-JPG_NormalGL.jpg",dir+"Grain.jpg",true);
foreach(var tx in new[]{color,metal,rough})Object.DestroyImmediate(tx);
AssetDatabase.Refresh();
Texture2D Map(string file){
 var p=dir+file;var imp=(TextureImporter)AssetImporter.GetAtPath(p);
 if(file=="Grain.jpg")imp.textureType=TextureImporterType.NormalMap;
 if(file=="Wear.png")imp.sRGBTexture=false;
 if(file=="Markings.png"){imp.maxTextureSize=4096;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.anisoLevel=8;}
 imp.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
}
var paint=Map("Enamel.png");var wear=Map("Wear.png");var normal=Map("Grain.jpg");var print=Map("Markings.png");
var mats=new Dictionary<string,Material>();
void Make(string key,string hex,float m,float s){
 var path=dir+key+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
 if(!mat){mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(mat,path);}
 ColorUtility.TryParseHtmlString("#"+hex,out var col);mat.SetColor("_BaseColor",col);mat.SetFloat("_Metallic",m);mat.SetFloat("_Smoothness",s);
 if(key=="Paint"||key=="Pipe"){mat.SetTexture("_BaseMap",paint);mat.SetTexture("_BumpMap",normal);mat.SetFloat("_BumpScale",.58f);mat.SetTexture("_MetallicGlossMap",wear);mat.EnableKeyword("_METALLICSPECGLOSSMAP");mat.EnableKeyword("_NORMALMAP");}
 if(key=="Print")mat.SetTexture("_BaseMap",print);
 EditorUtility.SetDirty(mat);mats[key]=mat;
}
Make("Paint","DCE3DE",.23f,.94f);Make("Pipe","909C99",.5f,.9f);Make("Dark","51595B",.43f,.36f);Make("Rubber","282928",0,.24f);Make("Chrome","B5B5AC",.7f,.61f);Make("Ink","212426",.09f,.35f);Make("Ivory","D4CEB9",0,.32f);Make("Red","913524",.02f,.42f);Make("Blue","274665",0,.42f);Make("Amber","ED9725",0,.41f);Make("Print","F1EBD9",0,.31f);Make("Paper","D3C9AF",0,.2f);
var root=new GameObject("Cabinet");root.AddComponent<BoxCollider>().size=new Vector3(.72f,.93f,.15f);
try{
 var groups=new Dictionary<string,List<(string mat,int len)>>();
 var vs=new Dictionary<string,List<Vector3>>();var ns=new Dictionary<string,List<Vector3>>();var uv=new Dictionary<string,List<Vector2>>();
 using(var reader=new BinaryReader(File.OpenRead(src+"cabinet.bin"))){
 while(reader.BaseStream.Position<reader.BaseStream.Length){
 string line="";char ch;while((ch=reader.ReadChar())!='\n')line+=ch;
 var a=line.Split(' ');var k=a[0];int count=reader.ReadInt32();
 if(!groups.ContainsKey(k)){groups[k]=new();vs[k]=new();ns[k]=new();uv[k]=new();}
 groups[k].Add((a[1],count));float F()=>reader.ReadSingle();
 for(int i=0;i<count;i++){vs[k].Add(new Vector3(F(),F(),F()));ns[k].Add(new Vector3(F(),F(),F()));uv[k].Add(new Vector2(F(),F()));}
 }}
 foreach(var k in groups.Keys){
 var go=new GameObject(k);go.transform.SetParent(root.transform,false);
 var path=dir+k+".asset";var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(!mesh){mesh=new Mesh();AssetDatabase.CreateAsset(mesh,path);}
 mesh.Clear();mesh.SetVertices(vs[k]);mesh.SetNormals(ns[k]);mesh.SetUVs(0,uv[k]);mesh.subMeshCount=groups[k].Count;
 int offset=0,index=0;foreach(var pair in groups[k]){mesh.SetTriangles(Enumerable.Range(offset,pair.len).ToArray(),index++);offset+=pair.len;}
 mesh.RecalculateTangents();mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);
 go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterials=groups[k].Select(pair=>mats[pair.mat]).ToArray();
 if(k=="Hinge"){var pivot=new GameObject("Door");pivot.transform.SetParent(root.transform,false);pivot.transform.localPosition=new Vector3(.354f,0,.202f);go.transform.SetParent(pivot.transform,false);go.transform.localPosition=new Vector3(-.354f,0,0);}
 if(k.StartsWith("Switch")){go.transform.localPosition=new Vector3(-.2225f+int.Parse(k.Substring(6))*.089f,.068f,.157f);go.transform.localRotation=Quaternion.Euler(33,0,0);}
 }
 AssetDatabase.SaveAssets();PrefabUtility.SaveAsPrefabAsset(root,dir+"Cabinet.prefab");return root.transform.childCount;
}finally{Object.DestroyImmediate(root);}