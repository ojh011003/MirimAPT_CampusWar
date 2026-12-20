using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Mirim.World;
using System.Reflection;
using System.IO;

[InitializeOnLoad]
public static class OpeningTest
{
    static OpeningTest(){EditorApplication.update+=Tick;}
    const string KeyName="InkQA";
    public static void Run(){
        var cast=ScriptableObject.CreateInstance<OpeningCast>();
        cast.face=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ActorArt/InkFace/InkFace.prefab");
        cast.resident=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ActorArt/Prefabs/Resident.prefab");
        if(!Resources.Load<OpeningCast>("OpeningCast"))AssetDatabase.CreateAsset(cast,"Assets/World/Opening/Resources/OpeningCast.asset");
        EditorSceneManager.OpenScene("Assets/Scenes/MirimV4.unity");
        SessionState.SetBool(KeyName,true);
        EditorApplication.EnterPlaymode();
    }
    static int tick;
    static Patrol player;
    static Camera cam;
    static Keyboard keyboard;
    static object Get(string key)=>typeof(Patrol).GetField(key,BindingFlags.NonPublic|BindingFlags.Instance).GetValue(player);
    static void Set(string key,object v)=>typeof(Patrol).GetField(key,BindingFlags.NonPublic|BindingFlags.Instance).SetValue(player,v);
    static void Press(Key k){
        Set("released",false);
        InputSystem.QueueStateEvent(keyboard,new KeyboardState(k));
        InputSystem.Update();
        keyboard.MakeCurrent();
        if(k!=Key.None && !keyboard[k].isPressed) InputState.Change(keyboard[k],1f);
        Debug.Log("OPENQA key "+k+" "+keyboard.digit1Key.wasPressedThisFrame+" "+keyboard.eKey.wasPressedThisFrame);
        typeof(Patrol).GetMethod("Update",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(player,null);
    }
    static void Shot(string name){
        var rt=RenderTexture.GetTemporary(840,480,24);
        cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
        var pic=new Texture2D(840,480,TextureFormat.RGB24,false);
        pic.ReadPixels(new Rect(0,0,840,480),0,0);pic.Apply();File.WriteAllBytes(name+".png",pic.EncodeToPNG());
        RenderTexture.active=null;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);
    }
    static int frame=-1;
    static void Tick(){
        if(!SessionState.GetBool(KeyName,false)||!Application.isPlaying||Time.frameCount<3||frame==Time.frameCount)return;
        frame=Time.frameCount;
        try {
            if(!player){
                player=Object.FindAnyObjectByType<Patrol>();cam=player.GetComponentInChildren<Camera>();
                InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;keyboard=InputSystem.AddDevice<Keyboard>();
                Debug.Log("OPENQA start "+player.transform.position+" "+Get("opening"));
                Set("released",false);Press(Key.Digit1);
            }
            Set("released",false);
            if(tick==2 && Get("opening")==null){
                throw new System.Exception("Digit 1 did not start");
            }
            tick++;
            if(tick>2) Debug.Log("OPENQA "+tick+" "+Get("beat")+" "+Get("elapsed")+" gaze "+Get("gaze")+" "+player.transform.position);
            switch(tick){
                case 3: Press(Key.None);Set("elapsed",4f);break;
                case 6: Shot("Visitor"); Set("elapsed",13f);break;
                case 9: Shot("Desk");Press(Key.E);break;
                case 12:
                    if(Get("beat").ToString()=="Pickup"){
                        throw new System.Exception("E did not pick up");
                    }
                    Press(Key.None);
                    Vector3[] pts={new(-6.5f,0,-21),new(-6.5f,0,-13.8f),new(11.96f,0,-13.8f),new(11.96f,0,-17.1f),new(11.96f,-1.9f,-21.1f),new(13.64f,-1.9f,-21.1f),new(13.64f,-3.8f,-16.7f),new(13.64f,-3.8f,-14.49f),new(10.58f,-3.8f,-14.49f)};
                    var cc=player.GetComponent<CharacterController>();cc.enabled=false;
                    for(int i=1;i<pts.Length;i++){
                        for(int j=0;j<40;j++){
                            Vector3 p=Vector3.Lerp(pts[i-1],pts[i],j/40f);
                            foreach(var hit in Physics.OverlapCapsule(p+Vector3.up*.58f,p+Vector3.up*1.49f,.25f))
                                if(!hit.isTrigger)Debug.Log("BLOCK "+i+" "+p+" "+hit.name);
                        }
                    }
                    player.transform.position=pts[0]+Vector3.up*.06f;cc.enabled=true;
                    for(int i=1;i<pts.Length;i++){
                        for(int j=0;j<550;j++){
                            var step=pts[i]-player.transform.position;step.y=0;
                            if(step.magnitude<.04f)break;
                            cc.Move(Vector3.ClampMagnitude(step,.05f)+Vector3.down*.052f);
                        }
                        Debug.Log("ROUTE "+i+" "+player.transform.position+" expected "+pts[i]);
                    }
                    if(Vector3.Distance(player.transform.position,pts[8])>.2f)throw new System.Exception("Route incomplete");
                    var dir=GameObject.Find("B1 11/InkFace(Clone)").transform.position+Vector3.up*.079f-cam.transform.position;
                    var rot=Quaternion.LookRotation(dir).eulerAngles;
                    player.transform.rotation=Quaternion.Euler(0,rot.y,0);Set("pitch",rot.x);cam.transform.localRotation=Quaternion.Euler(rot.x,0,0);
                    break;
                case 16:Shot("Car");Set("gaze",2.9999f);break;
                case 19:Set("elapsed",1.4f);break;
                case 22:Shot("Stare");Set("elapsed",3.2f);break;
                case 24:Set("elapsed",.46f);break;
                case 25:Shot("Rush");break;
                case 28:Set("elapsed",3f);break;
                case 32:Shot("Wake");Set("elapsed",11f);break;
                case 35: Debug.Log("OPENQA restored "+(Get("opening")==null));Press(Key.Digit1);break;
                case 36: Debug.Log("OPENQA repeat "+(Get("opening")!=null));Press(Key.Backspace);break;
                case 37: Debug.Log("OPENQA canceled "+(Get("opening")==null));SessionState.SetBool(KeyName,false);EditorApplication.Exit(0);break;
            }
        }catch(System.Exception e){Debug.LogException(e);SessionState.SetBool(KeyName,false);EditorApplication.Exit(2);}
    }
}
