using UnityEngine;using UnityEditor;using System.Linq;using System.IO;using System.Collections.Generic;
string dir="Assets/World/GuardLamp01/",src=@"C:/Projects/MirimAPT_CampusWar/ArtSource/GuardLamp01/";
var mats=new Dictionary<string,Material>();
void Make(string key,string hex,float metal,float gloss,float glow=0,bool paint=false){
 var file=dir+key+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(file);if(!mat){mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(mat,file);}
 ColorUtility.TryParseHtmlString("#"+hex,out var c);mat.SetColor("_BaseColor",c);mat.SetFloat("_Metallic",metal);mat.SetFloat("_Smoothness",gloss);
 if(paint){var paintMat=AssetDatabase.LoadAssetAtPath<Material>("Assets/World/Opening/Resources/Breaker02/Paint.mat");mat.SetTexture("_BaseMap",paintMat.GetTexture("_BaseMap"));mat.SetTexture("_BumpMap",paintMat.GetTexture("_BumpMap"));mat.SetFloat("_BumpScale",.32f);mat.EnableKeyword("_NORMALMAP");}
 if(glow>0){
 if(key!="Amber"){var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(dir+key+".png");mat.SetTexture("_EmissionMap",tex);mat.SetTexture("_BaseMap",tex);}
 mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",c.linear*glow);mat.globalIlluminationFlags=MaterialGlobalIlluminationFlags.BakedEmission;}
 EditorUtility.SetDirty(mat);mats[key]=mat;}
Make("Soot","211F19",.1f,.25f);Make("Steel","938F7E",.54f,.41f);Make("Case","FCEBC9",.17f,.33f,0,true);Make("Enamel","DBD4B5",.12f,.26f);Make("Ceramic","BAAC86",.06f,.32f);Make("Rust","946547",.22f,.27f,0,true);Make("Cage","4D4C40",.32f,.39f,0,true);
Make("Daylight","E6FFD9",0,.13f,3.2f);Make("Tungsten","FFF8D9",0,.11f,.84f);Make("Amber","FFCE82",0,.12f,2.05f);
var root=new GameObject("BoothLights");
mats["Chrome"]=mats["Steel"];mats["Ink"]=mats["Soot"];
try{
 var groups=new Dictionary<string,List<(string mat,int len)>>();
 var vs=new Dictionary<string,List<Vector3>>();var ns=new Dictionary<string,List<Vector3>>();var uv=new Dictionary<string,List<Vector2>>();
 using(var reader=new BinaryReader(File.OpenRead(src+"lamp.bin"))){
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
 go.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 }
 var front=root.transform.Find("Porch");var rear=Object.Instantiate(front,root.transform,false);rear.name="Rear";
 front.localPosition=new Vector3(.91f,-.246f,1.793f);
 rear.localPosition=new Vector3(-.91f,-.246f,-1.211f);
 rear.localRotation=Quaternion.Euler(0,180,0);
 void Spot(Transform parent,string key,Vector3 pos,Vector3 direction,Color color,float power,float range,float angle,float inner){
 var g=new GameObject(key);g.transform.SetParent(parent,false);g.transform.localPosition=pos;g.transform.localRotation=Quaternion.LookRotation(direction,Vector3.forward);
 var l=g.AddComponent<Light>();l.type=LightType.Spot;l.spotAngle=angle;l.innerSpotAngle=inner;l.intensity=power;l.range=range;l.shadows=LightShadows.None;l.color=color;}
 Spot(root.transform,"Primary",new Vector3(-.19f,-.167f,-.077f),new Vector3(.085f,-1,-.08f),new Color(.91f,1,.855f),7.7f,4.15f,143,63);
 Spot(root.transform,"Ballast",new Vector3(.23f,-.167f,.077f),new Vector3(-.08f,-1,.03f),new Color(1,.815f,.58f),4.8f,3.85f,145,72);
 Spot(root.transform,"Bounce",new Vector3(0,-.43f,0),Vector3.up,new Color(.91f,.98f,.82f),1.1f,2.4f,155,104);
 foreach(var t in new[]{front,rear})Spot(t,"Porch glow",new Vector3(-.06f,-.03f,.28f),new Vector3(-.72f,-.74f,-.33f),new Color(1,.746f,.44f),t==front?3.7f:1.65f,4.1f,146,82);
 if(!AssetDatabase.IsValidFolder(dir+"Resources"))AssetDatabase.CreateFolder(dir.TrimEnd('/'),"Resources");
 AssetDatabase.SaveAssets();PrefabUtility.SaveAsPrefabAsset(root,dir+"Resources/BoothLights.prefab");return root.transform.childCount;
}finally{Object.DestroyImmediate(root);}