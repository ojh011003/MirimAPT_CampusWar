using UnityEngine;
using UnityEditor;
using System.IO;
using UnityEngine.Rendering;
public static class Assemble {
 const string D="Assets/ActorArt/InkFace/";
 static T Load<T>(string path) where T: Object => AssetDatabase.LoadAssetAtPath<T>(D+path);
 static Material Make(string name,string map,float gloss){
    var m=Load<Material>(name+".mat");
    if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(m,D+name+".mat");}
    if(map!=null) m.SetTexture("_BaseMap",Load<Texture2D>(map+".png"));
    else m.SetColor("_BaseColor",new Color(.033f,.024f,.05f,1));
    m.SetFloat("_Smoothness",gloss);EditorUtility.SetDirty(m);return m;
 }
 public static void Run(){
    var normal=(TextureImporter)AssetImporter.GetAtPath(D+"MicroNormal.png");
    normal.textureType=TextureImporterType.NormalMap;normal.SaveAndReimport();
    var gloss=(TextureImporter)AssetImporter.GetAtPath(D+"Smoothness.png");
    gloss.sRGBTexture=false;gloss.alphaSource=TextureImporterAlphaSource.FromInput;gloss.SaveAndReimport();
    var skin=Make("Porcelain","Epidermis",1);
    skin.SetTexture("_BumpMap",Load<Texture2D>("MicroNormal.png"));skin.EnableKeyword("_NORMALMAP");
    skin.SetTexture("_MetallicGlossMap",Load<Texture2D>("Smoothness.png"));skin.EnableKeyword("_METALLICSPECGLOSSMAP");
    skin.SetFloat("_Metallic",0);
    var eye=Make("Obsidian",null,.86f);var ear=Make("Helix","Helix",.38f);
    eye.SetFloat("_EnvironmentReflections",0);eye.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
    eye.SetFloat("_Smoothness",.79f);
    var go=Object.Instantiate(Load<GameObject>("InkFace.fbx"));go.name="InkFace";
    var rs=go.GetComponentsInChildren<MeshRenderer>();
    var box=rs[0].bounds;int tris=0;
    foreach(var r in rs){
       r.sharedMaterial=r.name.StartsWith("Obsidian")?eye:r.name.StartsWith("Pinna")?ear:skin;
       box.Encapsulate(r.bounds);tris+=(int)r.GetComponent<MeshFilter>().sharedMesh.GetIndexCount(0)/3;
       Debug.Log("INKQA "+r.name+" "+r.sharedMaterial.name+" "+r.bounds);
    }
    if(rs.Length!=5||box.size.y<.23||box.size.y>.25)throw new System.Exception("Unexpected dimensions "+box);
    AssetDatabase.SaveAssets();
    PrefabUtility.SaveAsPrefabAsset(go,D+"InkFace.prefab");
    Object.DestroyImmediate(go);
    go=Object.Instantiate(Load<GameObject>("InkFace.prefab"));
    QualitySettings.renderPipeline=AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
    Debug.Log("INKQA "+tris+" "+box+" "+QualitySettings.renderPipeline);
    var c=new GameObject().AddComponent<Camera>();c.orthographic=true;c.orthographicSize=.144f;c.nearClipPlane=.01f;
    c.clearFlags=CameraClearFlags.SolidColor;c.backgroundColor=new Color(.16f,.17f,.20f);
    var light=new GameObject().AddComponent<Light>();light.type=LightType.Directional;light.intensity=.56f;
    light.transform.rotation=Quaternion.Euler(28,156,0);
    var fill=new GameObject().AddComponent<Light>();fill.type=LightType.Directional;fill.intensity=.29f;
    fill.transform.rotation=Quaternion.Euler(10,235,0);
    var rt=new RenderTexture(640,640,24);c.targetTexture=rt;
    c.transform.position=box.center+new Vector3(.26f,0,1);c.transform.LookAt(box.center);
    c.Render();RenderTexture.active=rt;
    var pic=new Texture2D(640,640,TextureFormat.RGB24,false);pic.ReadPixels(new Rect(0,0,640,640),0,0);pic.Apply();
    File.WriteAllBytes("Unity.png",pic.EncodeToPNG());
 }
}


