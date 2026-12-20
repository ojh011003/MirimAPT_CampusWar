using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using Unity.Collections;
using System.Linq;
using System.Collections.Generic;
using Mirim.World;
var sc=SceneManager.GetActiveScene();
if(sc.path!="Assets/Scenes/MirimV4.unity"||Application.isPlaying||sc.isDirty)throw new System.Exception("Check scene");
string path="Assets/World/Sort01/";
var colors=new Dictionary<string,string>{{"Chalk","dddeda"},{"Pearl","a9c4ce"},{"Smoke","647884"},{"Milk","ece5d6"},{"Ocean","196982"},{"Stamp","30798c"},{"Dark","1b2529"},{"Alu","c4c9cc"},{"Jade","30857a"},{"Amber","8d5324"},{"Jute","b38750"},{"Seam","c5b492"},{"Pet","75bbcd"},{"Green","6a9649"},{"Lime","a3b649"},{"Coral","da5240"},{"Pear","beccbc"},{"Sky","4177ac"},{"Citrus","e0a437"},{"Pine","348b80"},{"Olive","759245"},{"Slate","4e626f"},{"Box","b8804a"},{"Grass","567642"},{"Aqua","74acb4"},{"Gold","f4b237"},{"Blue","346b9a"},{"Ivory","e2d9c8"},{"Rubber","212229"},{"Steel","718185"},{"Iron","354047"},{"Black","14181a"},{"Paper","e4dcc9"}};
Material Mat(string k){
 var mat=AssetDatabase.LoadAssetAtPath<Material>(path+k+".mat");
 if(mat)return mat;
 mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
 ColorUtility.TryParseHtmlString("#"+colors[k],out var color);
 mat.color=color;mat.enableInstancing=true;
 bool film=new[]{"Chalk","Pearl","Smoke","Milk","Pear","Stamp"}.Contains(k);
 bool metal=k=="Alu"||k=="Steel";
 mat.SetFloat("_Smoothness",film?.54f:metal?.66f:k=="Jade"||k=="Amber"||k=="Pet"?.82f:.36f);
 mat.SetFloat("_Metallic",metal?.51f:.025f);
 if(film||k=="Paper"||k=="Box"||k=="Jute"||k=="Sky"||k=="Pine"||k=="Slate"||k=="Olive"||k=="Citrus")
 mat.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/World/Interiors01/Patina.png");
 AssetDatabase.CreateAsset(mat,path+k+".mat");return mat;
}
var group=new GameObject("Recycling");
void Model(Transform parent,string name,string paint=null){
 var model=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path+name+".fbx"));
 model.name=name;model.transform.SetParent(parent,false);
 model.transform.localRotation=Quaternion.Euler(0,180,0)*model.transform.localRotation;
 foreach(var mr in model.GetComponentsInChildren<MeshRenderer>()){
 var k=mr.name.Split('_').Last().Split('.')[0];
 mr.sharedMaterial=Mat(k=="Blue"&&paint!=null?paint:k);
 }
}
for(int i=0;i<5;i++){
 var obj=new GameObject("Bin "+(i+1));
 obj.transform.SetParent(group.transform,false);
 obj.transform.localPosition=new Vector3(4.73f+i*1.08f,0,-21.71f);
 var paint=new[]{"Sky","Olive","Citrus","Pine","Slate"}[i];
 Model(obj.transform,"Tub",paint);Model(obj.transform,"Load"+i);
 var box=obj.AddComponent<BoxCollider>();
 box.center=new Vector3(0,.55f,0);box.size=new Vector3(.942f,1.1f,1.107f);
 var hinge=new GameObject("Hinge");
 hinge.transform.SetParent(obj.transform,false);
 hinge.transform.localPosition=new Vector3(0,1.136f,-.522f);
 Model(hinge.transform,"Cover",paint);
 var cover=hinge.AddComponent<BoxCollider>();
 cover.center=new Vector3(0,.041f,.523f);cover.size=new Vector3(.967f,.086f,1.14f);
 var bin=obj.AddComponent<RecyclingBin>();bin.lid=hinge.transform;bin.category=i;
}
var bag=new GameObject("Tied bags");
bag.transform.SetParent(group.transform,false);
bag.transform.localPosition=new Vector3(8.17f,0,-20.71f);
Model(bag.transform,"Sacks");
foreach(var v in new[]{new Vector3(0,.29f,0),new Vector3(.48f,.21f,-.061f),new Vector3(.967f,.31f,.014f),new Vector3(.512f,.16f,.29f)}){
 var col=bag.AddComponent<CapsuleCollider>();col.center=v;col.height=v.y*2;col.radius=v.y*.71f;
}
var result=PrefabUtility.SaveAsPrefabAsset(group,path+"Recycling.prefab");
Object.DestroyImmediate(group);AssetDatabase.SaveAssets();
return result.GetComponentsInChildren<Renderer>().Length;
