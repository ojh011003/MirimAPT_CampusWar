using UnityEngine;
using UnityEditor;
using System.Linq;
using Mirim.World;
string path="Assets/World/Patrol01/";
if(Application.isPlaying||UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!="Assets/Scenes/MirimV4.unity")return "hold";
var root=PrefabUtility.LoadPrefabContents(path+"Station.prefab");
try{
 if(root.transform.Find("Site security")||Mathf.Abs(root.GetComponents<BoxCollider>()[1].center.x)>.01f)return "check station";
 var model=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path+"Watch.fbx"));
 model.name="Site security";
 model.transform.SetParent(root.transform,false);
 model.transform.rotation=Quaternion.Euler(0,180,0)*model.transform.rotation;
 model.transform.localPosition=new Vector3(6.5f,0,22.5f);
 foreach(var mr in model.GetComponentsInChildren<MeshRenderer>()){
 var k=mr.name.Split('_').Last().Split('.')[0];mr.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(path+k+".mat");
 if(!mr.sharedMaterial)throw new System.Exception(k);
 }
 var field=System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic;
 var mounts=(Vector3[])typeof(PatrolFeeds).GetField("mounts",field).GetValue(null);
 var angles=(Vector2[])typeof(PatrolFeeds).GetField("angles",field).GetValue(null);
 for(int i=3;i<6;i++){
 var pos=mounts[i]-Quaternion.Euler(0,angles[i].y,0)*Vector3.forward*.86f;
 var pole=new GameObject("Pole "+(i+1));
 pole.transform.SetParent(root.transform,false);
 pole.transform.localPosition=pos+new Vector3(6.5f,0,22.5f);
 var c=pole.AddComponent<CapsuleCollider>();c.height=pos.y+.2f;c.radius=.153f;c.center=Vector3.down*(pos.y-.2f)*.5f;
 }
 PrefabUtility.SaveAsPrefabAsset(root,path+"Station.prefab");
 return model.GetComponentsInChildren<Renderer>().Length+" meshes";
}finally{PrefabUtility.UnloadPrefabContents(root);}