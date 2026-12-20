using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Mirim.World;
using System.Reflection;
using System.IO;

[InitializeOnLoad]
public static class OpeningAudioTest
{
    static OpeningAudioTest(){EditorApplication.update+=Tick;}
    const string KeyName="InkSoundQA";
    public static void Run(){
        var cast=ScriptableObject.CreateInstance<OpeningCast>();
        cast.body=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ActorArt/Prefabs/ResidentAlt.prefab");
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
    static void Look(Vector3 point){
        var r=Quaternion.LookRotation(point-cam.transform.position).eulerAngles;
        float pitch=Mathf.DeltaAngle(0,r.x);
        player.transform.rotation=Quaternion.Euler(0,r.y,0);
        Set("pitch",pitch);cam.transform.localRotation=Quaternion.Euler(pitch,0,0);
    }
    static void Sound(string id,bool active=true){
        var all=player.gameObject.scene.GetRootGameObjects().First(go=>go.name.StartsWith("Opening")&&go.activeSelf).GetComponentsInChildren<AudioSource>(true);
        var a=System.Array.Find(all,src=>src.name==id);
        if(a==null||!a.clip||a.clip.name!=id||a.clip.channels!=1||a.clip.frequency!=48000||a.spatialBlend!=1)throw new System.Exception("Invalid "+id);
        Debug.Log("SOUNDQA "+id+" "+a.clip.length+" playing="+a.isPlaying+" offset="+a.time+" active="+a.gameObject.activeInHierarchy);
        if(active!=a.isPlaying)throw new System.Exception("Unexpected playback "+id);
    }
    static void Expect(string beat){
        if(Get("beat").ToString()!=beat)throw new System.Exception("Expected "+beat+" got "+Get("beat"));
    }
    static readonly Vector3 witness=new(4.14f,-2.35f,-12.1f),panel=new(4.1f,-2.34f,-16.91f);
    static int frame=-1;
    static void CheckDoorAudio(){
        var go=new GameObject("QA Unit");
        go.transform.position=new Vector3(120,1,120);
        var door=go.AddComponent<ApartmentDoor>();
        door.kind=ApartmentDoor.Kind.Unit;
        var update=typeof(ApartmentDoor).GetMethod("Update",BindingFlags.Instance|BindingFlags.NonPublic);
        void Advance(){update.Invoke(door,null);}
        void AssertClip(string id){
            var a=go.GetComponentInChildren<AudioSource>();
            if(!a || !a.clip || a.clip.name!=id || !a.isPlaying)throw new System.Exception("Door audio "+id);
        }
        door.Toggle();Advance();AssertClip("OpenMove");
        for(int i=0;i<2000 && door.enabled;i++)Advance();
        AssertClip("OpenStop");
        var blocker=new GameObject("QA Occupant");
        blocker.layer=2;blocker.transform.position=go.transform.position;
        blocker.AddComponent<CharacterController>();
        Physics.SyncTransforms();
        door.Toggle();Advance();
        if(!door.Blocked || go.GetComponentInChildren<AudioSource>().isPlaying)throw new System.Exception("Blocked door");
        blocker.SetActive(false);Physics.SyncTransforms();
        Advance();AssertClip("CloseMove");
        door.Toggle();Advance();AssertClip("OpenStop");
        door.Toggle();
        for(int i=0;i<2000 && door.enabled;i++)Advance();
        AssertClip("CloseStop");
        Object.Destroy(go);Object.Destroy(blocker);
        Debug.Log("SOUNDQA unit door open, blocked, reverse, close passed");
    }
    static void CheckSteps(){
        var steps=Get("steps");
        var move=steps.GetType().GetMethod("Move");
        var channels=player.transform.Find("Guard footsteps").GetComponents<AudioSource>();
        if(channels.Length!=3 || channels.Any(a=>Mathf.Abs(a.volume-1f/3f)>.0001f))
            throw new System.Exception("Check player footstep gain");
        void Move(float distance,float height,bool grounded,bool sprint){
            move.Invoke(steps,new object[]{Vector3.forward*distance,height,grounded,sprint,sprint?4.4f:2.8f});
        }
        void Check(bool left,bool right,bool room){
            if(channels[0].isPlaying!=left || channels[1].isPlaying!=right || channels[2].isPlaying!=room)
                throw new System.Exception("Incorrect step playback "+left+"/"+right+"/"+room);
            foreach(var a in channels)a.Stop();
        }
        Move(0,0,true,false);Move(.9f,0,false,false);Check(false,false,false);
        Move(.2f,0,true,false);Check(true,false,false);
        Move(.6f,0,true,false);Check(false,false,false);
        Move(.6f,-3.8f,true,false);Check(false,true,true);
        Move(1.25f,-3.8f,true,true);Check(true,false,true);
        Move(1.25f,0,true,true);Check(false,true,false);
        Debug.Log("SOUNDQA ground, air, rest, sprint, garage, return passed");
    }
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
                CheckSteps();CheckDoorAudio();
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
                case 6: Shot("Visitor"); Set("elapsed",11f);break;
                case 7:
                    if(Vector3.Angle(cam.transform.forward,Vector3.forward)>1)throw new System.Exception("Forced turn");
                    Shot("Departure");Press(Key.E);break;
                case 8:
                    if(Get("beat").ToString()!="Pickup")throw new System.Exception("Picked up behind player");
                    Press(Key.None);
                    var desk=Quaternion.LookRotation(GameObject.Find("Opening • blackout/Flashlight").transform.position-cam.transform.position).eulerAngles;
                    player.transform.rotation=Quaternion.Euler(0,desk.y,0);Set("pitch",desk.x);cam.transform.localRotation=Quaternion.Euler(desk.x,0,0);
                    break;
                case 9: Shot("Desk");Press(Key.E);break;
                case 12:
                    if(Get("beat").ToString()=="Pickup"){
                        throw new System.Exception("E did not pick up");
                    }
                    Press(Key.None);
                    Vector3[] pts={new(-6.5f,0,-21),new(-6.5f,0,-13.8f),new(11.96f,0,-13.8f),new(11.96f,0,-17.1f),new(11.96f,-1.9f,-21.1f),new(13.64f,-1.9f,-21.1f),new(13.64f,-3.8f,-16.7f),new(13.64f,-3.8f,-14.49f),new(10.4f,-3.8f,-14.49f),new(10.4f,-3.8f,-15.75f),new(4.1f,-3.8f,-15.75f)};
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
                    if(Vector3.Distance(player.transform.position,pts[10])>.2f)throw new System.Exception("Route incomplete");
                    Look(witness);break;
                case 14:((Light)Get("flashlight")).enabled=false;break;
                case 15:Shot("Dark");((Light)Get("flashlight")).enabled=true;break;
                case 16:Shot("Human");Set("gaze",.41f);break;
                case 17:Expect("Repair");Look(panel);break;
                case 18:Shot("Panel");Press(Key.E);Sound("PanelOpen");
                    Set("work",.51f);Press(Key.E);Sound("Inspect");Sound("Repair",false);
                    Press(Key.None);Sound("Inspect",false);
                    Set("work",.59f);Press(Key.E);Sound("Inspect");
                    Set("work",.99999f);Press(Key.E);Sound("Presence");Sound("Inspect",false);break;
                case 19:Expect("Check");Press(Key.None);Shot("OpenBox");Look(witness);break;
                case 20:Shot("AfterKnock");Set("gaze",.41f);break;
                case 21:Expect("ResetBreaker");Look(panel);Press(Key.E);Sound("Repair");
                    Set("work",.99999f);Press(Key.E);Sound("Breaker");break;
                case 22:Expect("Reveal");Press(Key.None);Shot("Power");Look(witness);break;
                case 23:Shot("Changed");Set("gaze",.08f);break;
                case 24:Expect("Stare");Set("elapsed",.23f);break;
                case 25:Expect("Stare");Shot("Stare");Set("elapsed",.30f);break;
                case 26:Expect("Rush");Sound("Charge");
                    if(GameObject.Find("RushVoice") || Resources.Load<AudioClip>("OpeningAudio/RushVoice"))
                        throw new System.Exception("Unexpected rush voice");
                    Set("elapsed",.72f);break;
                case 27:Expect("Rush");Shot("Rush");Set("elapsed",.83f);break;
                case 28:Expect("Blackout");Set("elapsed",3f);break;
                case 32:Shot("Wake");Set("elapsed",11f);break;
                case 35: if(Get("opening")!=null)throw new System.Exception("Not restored");Debug.Log("OPENQA restored "+(Get("opening")==null));Press(Key.Digit1);break;
                case 36: Debug.Log("OPENQA repeat "+(Get("opening")!=null));Press(Key.Backspace);break;
                case 37: if(Get("opening")!=null)throw new System.Exception("Cancel failed");Debug.Log("OPENQA canceled "+(Get("opening")==null));SessionState.SetBool(KeyName,false);EditorApplication.Exit(0);break;
            }
        }catch(System.Exception e){Debug.LogException(e);SessionState.SetBool(KeyName,false);EditorApplication.Exit(2);}
    }
}
