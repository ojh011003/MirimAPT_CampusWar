using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using System.Linq;
using Mirim.World;
var sc=SceneManager.GetActiveScene();
if(sc.path!="Assets/Scenes/MirimV4.unity"||sc.isDirty||GameObject.Find("Room details"))throw new System.Exception("Check scene");
var doors=UnityEngine.Object.FindObjectsByType<ApartmentDoor>().Where(d=>d.kind==ApartmentDoor.Kind.Bedroom).ToArray();
if(doors.Length!=216)throw new System.Exception("Unexpected count");
var root=new GameObject("Room details");
GameObject Add(string name,Transform parent,Vector3 p,Quaternion q){
 var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/World/Interiors01/"+name+".prefab");
 var o=Application.isPlaying?UnityEngine.Object.Instantiate(prefab,parent):(GameObject)PrefabUtility.InstantiatePrefab(prefab,parent);
 o.transform.SetPositionAndRotation(p,q);
 if(!Application.isPlaying)PrefabUtility.RecordPrefabInstancePropertyModifications(o.transform);
 return o;
}
foreach(var door in doors){
 var wing=door.name.Substring(0,3);
 bool left=door.name.Contains("L_Timber");
 var t=wing=="101"?Vector3.forward:wing=="103"?Vector3.back:Vector3.right;
 var normal=Vector3.Cross(t,Vector3.up);
 var q=Quaternion.LookRotation(normal);
 var old=door.GetComponent<MeshRenderer>();old.enabled=false;
 if(!Application.isPlaying)PrefabUtility.RecordPrefabInstancePropertyModifications(old);
 Add(left?"Left":"Right",door.transform,door.transform.position,q);
 if(!left)continue;
 var center=(door.transform.position+door.partner.transform.position)*.5f;
 var compact=wing=="101" && center.z>0;
 float width=compact?4.333333f:5.166667f;
 var start=center-t*(width*.5f)-normal*((wing=="101"?8:6.344f)*.524f)-Vector3.up*1.08f;
 Add(wing!="101"?"Wide":compact?"Compact":"Deep",root.transform,start,q);
}
if(!Application.isPlaying){
 UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(sc);
 UnityEditor.SceneManagement.EditorSceneManager.SaveScene(sc);
}
return new {root.transform.childCount,Application.isPlaying};