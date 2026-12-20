using System.IO;using System.Collections.Generic;
string dir="Assets/World/Desk02/",src=@"C:/Projects/MirimAPT_CampusWar/ArtSource/Desk02/";
var imp=(TextureImporter)AssetImporter.GetAtPath(dir+"Print.png");imp.textureCompression=TextureImporterCompression.Uncompressed;imp.anisoLevel=8;imp.SaveAndReimport();
var mats=new Dictionary<string,Material>();
void Make(string key,string hex,float met,float sm,string tex=null,float scale=.11f){
 var file=dir+key+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(file);
 if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(m,file);}
 ColorUtility.TryParseHtmlString("#"+hex,out var col);m.SetColor("_BaseColor",col);m.SetFloat("_Metallic",met);m.SetFloat("_Smoothness",sm);
 if(tex!=null){
 var n=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/World/GuardFinish01/"+tex+"N.png");m.SetTexture("_BumpMap",n);m.SetFloat("_BumpScale",scale);m.EnableKeyword("_NORMALMAP");
 if(tex=="Kraft"||tex=="Walnut")m.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/World/GuardFinish01/"+tex+".png"));}
 if(key=="Print")m.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(dir+"Print.png"));
 EditorUtility.SetDirty(m);mats[key]=m;}
Make("Ink","131516",0,.29f);Make("Graphite","363635",.02f,.39f,"Vinyl",.29f);Make("Ivory","E5DEC5",0,.33f,"Plaster");Make("Cream","CBBF99",.02f,.39f,"Vinyl");Make("Red","85291D",0,.32f,"Vinyl");Make("Steel","BCBDB9",.67f,.57f);Make("Chrome","A9A79C",.69f,.6f);Make("Teal","47BE89",0,.35f);Make("Gold","DA953F",0,.19f,"Plaster");Make("Blue","203855",.1f,.49f);Make("Pad","255350",0,.22f,"Vinyl",.67f);Make("Coffee","35180C",0,.92f);Make("Ceramic","DFE1D3",0,.67f);Make("Mahogany","CC9581",0,.43f,"Walnut",.7f);Make("Brass","BF9048",.66f,.56f);Make("Kraft","FFFBEF",0,.16f,"Kraft",.9f);Make("Tape","A1723F",.1f,.55f,"Kraft",.25f);Make("Print","FFFBEF",0,.29f);
var root=new GameObject("Desk equipment");
try{
 var groups=new Dictionary<string,List<(string mat,int len)>>();
 var vs=new Dictionary<string,List<Vector3>>();var ns=new Dictionary<string,List<Vector3>>();var uv=new Dictionary<string,List<Vector2>>();
 using(var reader=new BinaryReader(File.OpenRead(src+"desk.bin"))){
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
 if(k=="Parcel"){string folder=dir+"Resources";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder(dir.TrimEnd('/'),"Resources");PrefabUtility.SaveAsPrefabAsset(go,folder+"/DeskParcel.prefab");Object.DestroyImmediate(go);}
 }
 AssetDatabase.SaveAssets();PrefabUtility.SaveAsPrefabAsset(root,dir+"Equipment.prefab");return root.transform.childCount;
}finally{Object.DestroyImmediate(root);}