using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Mirim.World;
using static UnityEngine.Mathf;

public static class EnvironmentBuild {
 const string root="Assets/EnvironmentArt/";
 static Dictionary<string,Material> mats=new();
 static Dictionary<string,GameObject> kit=new();
 static Dictionary<string,List<CombineInstance>> groups=new();
 static Transform parent;
 static Vector3 origin;
 static float yaw;
 static Texture2D Tex(string id)=>AssetDatabase.LoadAssetAtPath<Texture2D>(root+"Textures/"+id+".png") ?? AssetDatabase.LoadAssetAtPath<Texture2D>(root+"Textures/"+id+".jpg");
 static void Paint(string id,string hex,float gloss=.32f,float metal=0,string print=null,float tile=1,bool glow=false){
 var m=new Material(Shader.Find("Universal Render Pipeline/"+(glow?"Unlit":"Lit")));
 ColorUtility.TryParseHtmlString("#"+hex,out var col);m.color=col;
 if(!glow){m.SetFloat("_Smoothness",gloss);m.SetFloat("_Metallic",metal);}
 if(print!=null){
 m.mainTexture=Tex(print);m.mainTextureScale=Vector2.one*tile;
 if(Tex(print+"N")){
 m.SetTexture("_BumpMap",Tex(print+"N"));m.EnableKeyword("_NORMALMAP");
 m.SetTexture("_MetallicGlossMap",Tex(print+"M"));m.EnableKeyword("_METALLICSPECGLOSSMAP");m.EnableKeyword("_METALLICGLOSSMAP");m.SetFloat("_Smoothness",.9f);
 }}
 AssetDatabase.CreateAsset(m,root+"Materials/"+id+".mat");mats[id]=m;
 }
 static void Part(string mat,float x,float y,float z,float w,float h,float d,string shape="Cube",float rx=0,float ry=0,float rz=0){
 if(!groups.ContainsKey(mat))groups[mat]=new();
 var primitive=Resources.GetBuiltinResource<Mesh>(shape+".fbx");var size=primitive.bounds.size;
 groups[mat].Add(new CombineInstance{mesh=primitive,transform=Matrix4x4.TRS(new(x,y,z),Quaternion.Euler(rx,ry,rz),new(w/size.x,h/Max(.001f,size.y),d/Max(.001f,size.z)))});
 }
 static void Disc(string m,float x,float y,float z,float dia,float thick,float rx=90,float rz=0)=>Part(m,x,y,z,dia,thick,dia,"Cylinder",rx,0,rz);
 static void Print(string m,float x,float y,float z,float w,float h,float rx=0,float ry=0)=>Part(m,x,y,z,w,h,1,"Quad",rx,ry);
 static void Save(string label){
 var g=new GameObject(label);
 foreach(var p in groups){
 var mesh=new Mesh{name=label+"_"+p.Key};mesh.CombineMeshes(p.Value.ToArray());
 AssetDatabase.CreateAsset(mesh,root+"Meshes/"+mesh.name+".asset");
 var child=new GameObject(p.Key);child.transform.SetParent(g.transform);
 child.AddComponent<MeshFilter>().sharedMesh=mesh;child.AddComponent<MeshRenderer>().sharedMaterial=mats[p.Key];
 }
 kit[label]=PrefabUtility.SaveAsPrefabAsset(g,root+"Prefabs/"+label+".prefab");Object.DestroyImmediate(g);groups.Clear();
 }
 static void At(float x,float y,float z,float ang=0){origin=new(x,y,z);yaw=ang;}
 static void Put(string name,float x,float y,float z,float angle=0,Transform anchor=null){
 var t=((GameObject)PrefabUtility.InstantiatePrefab(kit[name])).transform;
 t.SetPositionAndRotation(origin+Quaternion.Euler(0,yaw,0)*new Vector3(x,y,z),Quaternion.Euler(0,yaw+angle,0));
 t.SetParent(anchor?anchor:parent,true);PrefabUtility.RecordPrefabInstancePropertyModifications(t);
 }
 static void Make(){
 foreach(var s in "Notice Warning Memo Plate Guide".Split(' '))Paint(s,"ffffff",.21f,0,s);
 foreach(string id in new[]{"gym","garage","entry","house"})Paint(id,"99caca",0,0,id,1,true);
 Paint("Concrete","ffffff",0,0,"Pour",.25f);Paint("Cream","fff5df",0,0,"Pour",.32f);
 Paint("Tar","dddddf",0,0,"Road",.26f);Paint("Tile","ffffff",0,0,"Glaze",.29f);
 Paint("Jade","ffffff",0,0,"Enamel",.5f);Paint("Blue","89b6ef",0,0,"Enamel",.5f);
 Paint("Steel","aeb8b7",.64f,.63f);Paint("Brass","dca760",.6f,.48f);
 Paint("Rubber","202227",.17f);Paint("Ash","464b4d");Paint("Paper","eee5cc");Paint("Ink","1b292d",.52f);
 Paint("Red","be3021",.49f);Paint("Amber","ed9c30");Paint("Tape","dcba81",.6f);Paint("Box","ad7952",.14f);
 Paint("Pine","355640");Paint("Fern","859657");Paint("Clay","974d39");Paint("Indigo","40546a");Paint("Mint","8cac9e");
 Paint("Signal","65ffbf",glow:true);Paint("LCD","375760",glow:true);Paint("Light","fff1c6",glow:true);
 Part("Steel",0,0,0,.164f,.28f,.024f);Part("Ink",0,0,-.014f,.14f,.255f,.012f);
 for(int i=-3;i<=3;i++)Part("Ash",0,.084f+i*.009f,-.022f,.091f,.004f,.004f);
 Disc("Steel",0,-.066f,-.025f,.066f,.014f);Disc("Signal",0,-.066f,-.034f,.044f,.004f);
 Disc("Rubber",0,-.066f,-.037f,.037f,.004f);Part("Paper",0,.017f,-.022f,.096f,.027f,.004f);Save("Intercom");
 Part("Box",0,.146f,0,.455f,.292f,.35f);Part("Tape",0,.147f,0,.065f,.296f,.355f);
 Part("Paper",.091f,.297f,0,.138f,.002f,.102f);
 for(int i=0;i<13;i++)Part("Ink",.047f+i*.007f,.299f,0,.002f+i%3*.001f,.001f,.04f);
 for(int i=0;i<2;i++)Part("Red",-.15f+i*.034f,.196f,-.176f,.012f,.06f,.003f);Save("Parcel");
 Part("Rubber",0,.008f,0,.82f,.016f,.45f);
 for(int i=-18;i<=18;i++)Part("Ash",i*.021f,.017f,0,.013f,.005f,.414f);Save("Mat");
 Disc("Clay",0,.14f,0,.28f,.28f,0);Disc("Clay",0,.26f,0,.32f,.06f,0);Disc("Ink",0,.291f,0,.264f,.01f,0);
 for(int i=0;i<14;i++){float a=i*137.5f,r=.06f+.008f*i;
 Part(i%3==0?"Fern":"Pine",r*Sin(a*Deg2Rad),.54f-i*.008f,r*Cos(a*Deg2Rad),.089f,.45f,.035f,"Sphere",12+4*i,a);}
 Save("Planter");
 Part("Brass",0,0,0,.058f,.089f,.012f);Disc("Ink",0,0,-.01f,.035f,.012f);Disc("Steel",0,0,-.018f,.018f,.007f);
 Part("Steel",0,.509f,0,.31f,.046f,.041f);Save("Viewer");
 Print("Notice",0,0,0,.32f,.45f);for(int i=-1;i<=1;i+=2)Part("Tape",0,i*.219f,-.002f,.102f,.031f,.002f);Save("Bulletin");
 Disc("Steel",0,0,0,.057f,2.62f,0);for(float y=-1;y<=1;y+=1)Disc("Ash",0,y,0,.074f,.06f,0);Save("Pipe");
 Part("Ash",0,0,0,.86f,.099f,.22f);
 foreach(float k in new[]{-.05f,.05f})Disc("Light",0,-.056f,k,.046f,.78f,0,90);Save("LightFixture");
 // Desktop equipment
 for(int i=0;i<2;i++){
 float x=-.88f+.6f*i;
 Part("Ink",x,.311f,.092f,.54f,.42f,.026f);Part("Ash",x,.061f,-.05f,.073f,.12f,.06f);
 Part("Rubber",x,.014f,-.05f,.28f,.025f,.18f);
 for(int k=0;k<4;k++){
 float a=x-.122f+.244f*(k%2),b=.31f+.18f*(k/2)-.09f;
 Print(new[]{"gym","garage","entry","house"}[(k+2*i)%4],a,b,.107f,.238f,.172f,0,180);
 Part("Signal",a+.085f,b+.068f,.112f,.033f,.006f,.003f);}
 }
 Part("Rubber",-.53f,.015f,.235f,.52f,.03f,.15f);
 for(int i=0;i<14;i++)for(int j=0;j<4;j++)Part("Ash",-.752f+i*.034f,.035f,.185f+j*.032f,.029f,.012f,.026f);
 Print("Memo",.42f,.078f,.02f,.47f,.32f,90,180);
 Disc("Red",.73f,.013f,.02f,.018f,.216f);
 Disc("Steel",.96f,.15f,.02f,.193f,.3f,0);Disc("Ink",.96f,.306f,.02f,.199f,.04f,0);
 for(int i=0;i<5;i++)Part(i%2==0?"Indigo":"Box",1.15f+i*.043f,.162f,0,.041f,.324f,.22f);
 Save("Desk");
 Part("Red",0,0,0,.067f,.15f,.008f);Part("Amber",0,0,-.006f,.046f,.115f,.006f);
 for(int i=-2;i<=2;i++)Part("Red",0,i*.019f,-.011f,.03f,.005f,.004f,"Cube",0,0,i*19);Save("Charm");
 foreach(int k in new[]{-1,1}){
 for(int j=-1;j<=1;j+=2){
 float x=k*1.01f,z=j*1.38f;
 Disc("Rubber",x,.35f,z,.685f,.064f,0,90);Disc("Steel",x+k*.035f,.35f,z,.456f,.021f,0,90);
 Disc("Ash",x+k*.048f,.35f,z,.36f,.012f,0,90);
 for(int i=0;i<5;i++)Part("Steel",x+k*.06f,.35f,z,.019f,.042f,.414f,"Cube",i*36);
 Part("Ink",.65f*k,.798f,j*2.188f,.526f,.23f,.055f);
 Part(j<0?"Paper":"Red",.65f*k,.802f,j*2.219f,.398f,.147f,.028f);
 Part("Amber",.874f*k,.802f,j*2.22f,.061f,.145f,.028f);
 Part("Ash",k*.839f,1.36f,j*1.304f,.05f,.55f,.059f);
 }
 Part("Steel",k*.862f,1.09f,0,.052f,.037f,2.72f);
 Part("Ink",k*.939f,.75f,0,.012f,.706f,.014f);
 Part("Rubber",k*.943f,.53f,0,.015f,.055f,2.09f);
 Part("Ink",0,1.35f,k*1.354f,1.68f,.536f,.024f);
 for(int i=0;i<5;i++)Part("Steel",0,.789f+i*.027f,k*2.218f,.702f,.009f,.015f);
 Print("Plate",0,.72f,2.267f*k,.46f,.139f,0,k==1?180:0);
 }
 Save("CarTrim");
 Part("Indigo",0,.69f,0,1.87f,.78f,4.34f);Part("Ink",0,1.33f,0,1.66f,.56f,2.68f);
 Part("Indigo",0,1.65f,0,1.71f,.09f,2.68f);
 foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})Disc("Rubber",i*.898f,.35f,j*1.38f,.69f,.215f,0,90);
 Save("Car");
 var car=PrefabUtility.LoadPrefabContents(root+"Prefabs/Car.prefab");
 PrefabUtility.InstantiatePrefab(kit["CarTrim"],car.transform);
 PrefabUtility.SaveAsPrefabAsset(car,root+"Prefabs/Car.prefab");PrefabUtility.UnloadPrefabContents(car);
 Disc("Brass",0,.009f,0,.048f,.013f,0);Part("Rubber",-.021f,.012f,0,.055f,.023f,.041f);
 Part("Brass",.042f,.009f,0,.065f,.006f,.012f);for(int i=0;i<4;i++)Part("Brass",.037f+i*.011f,.009f,.008f,.005f,.004f,.01f);
 Part("Amber",-.02f,.025f,0,.023f,.003f,.018f);Save("CarKey");
 Print("Warning",0,1.66f,-.012f,.88f,.293f);
 Part("Ash",0,.47f,0,.825f,.44f,.018f);
 for(int i=0;i<9;i++)Part("Steel",0,.29f+i*.044f,-.017f,.782f,.024f,.035f,"Cube",23);
 foreach(int k in new[]{-1,1})Part("Amber",k*.636f,1.13f,0,.037f,2.23f,.021f);
 Save("MachineDoor");
 foreach(int k in new[]{-1,1}){
 if(k==1)Disc("Steel",0,1.58f,-.081f,.203f,.042f);
 Disc("Amber",k*.51f,1.58f,-.105f,.06f,.198f);Disc("Rubber",k*.51f,1.58f,-.139f,.071f,.14f);
 if(k==1){Disc("Ink",0,1.58f,-.107f,.13f,.018f);Disc("Amber",0,1.58f,-.118f,.065f,.014f);}
 for(int i=0;i<5;i++)Disc("Ash",k*.51f,1.58f,-.09f-.022f*i,.074f,.006f);
 }
 Save("Rotor");
 Disc("Ink",0,.193f,-.5f,.764f,.026f,0);
 foreach(int k in new[]{-1,1}){
 Disc("Rubber",k*.396f,1.45f,0,.12f,.244f,0,90);
 for(int j=0;j<9;j++)Part("Ash",k*.14f,.212f,-.65f+j*.039f,.14f,.012f,.018f);}
 Save("Waist");
 Disc("Ash",0,.06f,0,.355f,.07f,0);Disc("Steel",0,.12f,0,.207f,.073f,0);
 for(int i=0;i<6;i++)Disc("Steel",.138f*Cos(i*PI/3),.105f,.138f*Sin(i*PI/3),.038f,.029f,0);
 Part("Ink",0,.754f,-.071f,.22f,.32f,.033f);Print("Guide",0,.754f,-.09f,.193f,.28f);Save("Post");
 for(int i=-1;i<=1;i+=2){
 for(int j=0;j<14;j++)Disc("Steel",i*.32f,.68f+.14f*j,0,.052f,.052f,0);
 Disc("Amber",i*.32f,2.6f,0,.204f,.118f,0,90);}
 for(int j=0;j<8;j++)Part("Ash",0,.605f,-.154f+j*.044f,.556f,.011f,.019f);Save("Swing");
 for(int i=0;i<4;i++){
 Part("Paper",.617f,.443f,-.655f+.438f*i,.023f,.735f,.426f);
 Part("Steel",.645f,.715f,-.655f+.438f*i,.042f,.032f,.172f);}
 for(int i=0;i<3;i++)Part("Steel",.607f,1.651f,-.56f+i*.54f,.037f,.024f,.19f);
 Part("Steel",.36f,.948f,-.43f,.416f,.012f,.532f);Part("Ash",.36f,.956f,-.43f,.358f,.005f,.472f);
 Disc("Steel",.345f,.961f,-.37f,.068f,.006f,0);
 Disc("Steel",.181f,1.076f,-.43f,.034f,.29f,0);
 Disc("Steel",.288f,1.214f,-.43f,.034f,.225f,0,90);
 Disc("Steel",.397f,1.189f,-.43f,.04f,.068f,0);
 Disc("Ink",.35f,.934f,.39f,.378f,.024f,0);Disc("Steel",.35f,1.032f,.39f,.31f,.184f,0);
 Disc("Ink",.35f,1.137f,.39f,.325f,.027f,0);Disc("Ash",.35f,1.172f,.39f,.072f,.05f,0);Save("Kitchen");
 foreach(string c in new[]{"Indigo","Mint"}){
 Part(c,0,.439f,-.246f,1.449f,.126f,1.45f);
 Part("Paper",0,.51f,.369f,1.451f,.031f,.19f);
 for(int i=-3;i<=3;i++)Part("Ash",.19f*i,.504f,-.29f,.013f,.005f,1.35f);
 for(int k=-1;k<=1;k+=2)Part("Paper",.337f*k,.582f,.678f,.728f,.208f,.481f,"Sphere");
 Save("Bed"+c);}
 Disc("Paper",0,.797f,0,.324f,.023f,0);Disc("Mint",0,.83f,0,.247f,.05f,0);
 Disc("Ink",.196f,.864f,.183f,.102f,.153f,0);Disc("Box",.196f,.941f,.183f,.087f,.004f,0);
 for(int j=0;j<2;j++)Disc("Box",-.226f+j*.024f,.795f,0,.009f,.25f);Save("Meal");
 }
 public static void Build(){
 foreach(var folder in new[]{"Meshes","Materials","Prefabs"})if(!AssetDatabase.IsValidFolder(root+folder))AssetDatabase.CreateFolder("Assets/EnvironmentArt",folder);
 foreach(string id in new[]{"Pour","Road","Glaze","Enamel"})foreach(string suffix in new[]{"M","N"}){
 var ti=(TextureImporter)AssetImporter.GetAtPath(root+"Textures/"+id+suffix+".png");
 if(suffix=="N")ti.textureType=TextureImporterType.NormalMap;else ti.sRGBTexture=false;
 ti.SaveAndReimport();}
 var scene=EditorSceneManager.OpenScene("Assets/Scenes/MirimV4.unity");
 EditorSceneManager.SaveScene(scene,root+"Review.unity");
 var model=GameObject.Find("Mirim Apartment V4");
 PrefabUtility.UnpackPrefabInstance(model,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
 foreach(var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))if(l.type==LightType.Point && l.color.r>l.color.b){
 l.color=Color.Lerp(l.color,Color.white,.33f);l.intensity*=.74f;}
 foreach(string id in new[]{"gym","garage","entry","house"})if(!File.Exists(root+"Textures/"+id+".jpg"))File.Copy(id+".jpg",root+"Textures/"+id+".jpg");
 AssetDatabase.Refresh();
 Make();
 int count=0;
 foreach(var r in model.GetComponentsInChildren<MeshRenderer>()){
 if(new[]{"Concrete","Cream","Tar","Jade","Tile","Blue"}.Contains(r.sharedMaterial.name)){r.sharedMaterial=mats[r.sharedMaterial.name];count++;}}
 Debug.Log("Repainted "+count);
 parent=new GameObject("Mirim | Night details").transform;
 At(-6.5f,.8f,-22.5f);Put("Desk",0,0,0);Put("Charm",.644f,1.01f,-.351f,180);
 Put("LightFixture",0,1.966f,1);
 At(0,0,0);
 foreach(float x in new[]{-.3f,1.3f,3.7f,5.3f}){Put("Post",x,0,10.5f);Put(x<2?"Rotor":"Waist",x,0,10.5f);}
 foreach(int x in new[]{-1,1})Put("Swing",x,0,-4);
 foreach(int n in new[]{2,5,8,10,14,20,24,31,33,35,40,49}){
 int i=(n-1)%13;Put("CarTrim",i<4?-23.3f+2.6f*i:-6.3f+2.6f*(i-4),-3.8f,new[]{-12.5f,-1.5f,13.3f,24.3f}[(n-1)/13]);}
 Put("CarKey",2.28f,-3.798f,-13.41f,32);Put("MachineDoor",1,-3.8f,-17.037f,180);
 var doors=model.GetComponentsInChildren<ApartmentDoor>().Where(d=>d.kind==ApartmentDoor.Kind.Unit).ToArray();
 for(int b=0;b<3;b++)for(int f=0;f<6;f++){
 float c=b==0?2.08f:1.656f,core=b==0?4:1.5f,depth=b==0?8:6.344f;
 At(b==0?-16.92f:b==1?0:19,.8f+3*f,b==1?19:-1,(b-1)*90);
 for(int j=0;j<6;j++){
 float w=j<3?15.5f/3:(17-core)/3,l=j<3?-17+w*j:core+w*(j-3),r=l+w,d=l+1.03f;
 var pos=origin+Quaternion.Euler(0,yaw,0)*new Vector3(d-.48f,0,c+.075f);
 var door=doors.OrderBy(a=>Vector3.Distance(a.transform.position,pos)).First();
 if(Vector3.Distance(door.transform.position,pos)>.05f)throw new System.Exception("door "+pos+" vs "+door.transform.position);
 Put("Viewer",d,1.522f,c+.046f,0,door.transform);
 Put("Intercom",d+.68f,1.32f,c-.069f);Put("Pipe",l+.36f,1.34f,c-.063f);
 if((j+f)%3!=0)Put("Mat",d,0,c-.32f);
 if(j%2==0)Put("Parcel",r-.3f,0,c-.19f);
 if((j+f)%3==1)Put("Planter",d+1.06f,0,c-.22f);
 if(j==2||j==3)Put("Bulletin",d+1.138f,1.56f,c-.078f);
 Put("Kitchen",l,0,c+2.44f);Put("Bed"+((j+b+f)%2==0?"Mint":"Indigo"),r-.92f,0,c+depth*.762f-.425f);
 if((f+j)%2==1)Put("Meal",r-.48f,0,c+2.52f);
 }}
 AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);Shots();ValidateV4.CheckMap();
 }
 static void Picture(Camera camera,string name){
 var rt=new RenderTexture(1280,720,24);
 camera.targetTexture=rt;camera.Render();camera.Render();
 RenderTexture.active=rt;
 var tex=new Texture2D(1280,720,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1280,720),0,0);tex.Apply();
 File.WriteAllBytes(name+".jpg",tex.EncodeToJPG(94));
 RenderTexture.active=null;camera.targetTexture=null;
 Object.DestroyImmediate(tex);Object.DestroyImmediate(rt);
 }

 public static void Shots(){
 EditorSceneManager.OpenScene(root+"Review.unity");
 var cam=Object.FindAnyObjectByType<Patrol>().GetComponentInChildren<Camera>();
 void Shot(string id,Vector3 p,Vector3 dest){cam.transform.position=p;cam.transform.LookAt(dest);cam.fieldOfView=62;Picture(cam,id);}
 Shot("guard",new(-6.22f,1.54f,-20.78f),new(-6.5f,1.06f,-22.51f));
 Shot("gym",new(1,1.63f,7.09f),new(2,1,10.5f));
 Shot("entry",new(-17.09f,2.39f,-8.48f),new(-19,2.1f,-11.12f));
 Shot("garage",new(4.8f,-2.32f,-17.12f),new(1.46f,-2.89f,-12.64f));
 Shot("house",new(-9.23f,2.32f,21.1f),new(-11.45f,1.94f,23.15f));
 Shot("room",new(-10.2f,2.37f,24.38f),new(-7.6f,1.36f,25.1f));
 }
}
