#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using System.IO;

namespace Mirim.World
{
    // Copy into Assets only in a disposable working copy. No scene saves.
    [DefaultExecutionOrder(-9000)]
    public class FilmRun : MonoBehaviour
    {
        public static void Run()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/MirimV4.unity");
            SessionState.SetBool("MirimFilm", true);
            EditorApplication.EnterPlaymode();
        }
        [RuntimeInitializeOnLoadMethod]
        static void Boot()
        {
            if (SessionState.GetBool("MirimFilm",false))
                new GameObject("Recording").AddComponent<FilmRun>();
        }
        const int W=1280,H=720;
        Patrol player;
        Camera cam;
        Keyboard keyboard;
        RenderTexture rt;
        Texture2D pic;
        int frame=-8;
        Key key;
        void Start()
        {
            player=FindAnyObjectByType<Patrol>();
            cam=player.GetComponentInChildren<Camera>();
            Time.captureFramerate=24;
            InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
            keyboard=InputSystem.AddDevice<Keyboard>();
            InputSystem.AddDevice<Mouse>();
            Directory.CreateDirectory("../reel");
            rt=new RenderTexture(W,H,24);
            pic=new Texture2D(W,H,TextureFormat.RGB24,false);
            File.WriteAllText("../take.tsv","");
            Debug.Log("FILM start "+cam);
        }
        void Update()
        {
            try {
                key=player.Direct(frame);
                InputSystem.QueueStateEvent(keyboard,key==Key.None?new KeyboardState():new KeyboardState(key));
                InputSystem.Update();
                keyboard.MakeCurrent();
            } catch(System.Exception ex){Debug.LogException(ex);EditorApplication.Exit(2);}
        }
        void LateUpdate()
        {
            try {
                if(frame<0){frame++;return;}
                var info=player.RecordInfo();
                if(frame%24==0)Debug.Log("FILM "+frame+" "+info);
                File.AppendAllText("../take.tsv",frame+"\t"+info+"\t"+key+"\n");
                var old=RenderTexture.active;
                var pos=cam.transform.position;
                var rot=cam.transform.rotation;
                if(player.Extras){
                    float t=(player.outtake%120)/120f;
                    if(player.outtake<120){
                        cam.transform.position=new Vector3(-3.9f+t*1.8f,.85f+.35f*t,-8.4f);
                        cam.transform.LookAt(new Vector3(.3f,3+4*t,1));
                    }else{
                        cam.transform.position=new Vector3(-7+2*t,2.4f,19.85f);
                        cam.transform.LookAt(new Vector3(10,2.32f,19.9f));
                    }
                    player.outtake++;
                }
                cam.targetTexture=rt;
                cam.Render();
                RenderTexture.active=rt;
                pic.ReadPixels(new Rect(0,0,W,H),0,0,false);
                RenderTexture.active=old;
                cam.targetTexture=null;
                cam.transform.SetPositionAndRotation(pos,rot);
                File.WriteAllBytes("../reel/"+frame.ToString("D5")+".jpg",pic.EncodeToJPG(93));
                frame++;
                if(player.Finished || frame>2100 || File.Exists("../stop")){
                    Debug.Log("FILM finished "+frame);
                    EditorApplication.Exit(player.Finished?0:2);
                }
            } catch(System.Exception ex){Debug.LogException(ex);EditorApplication.Exit(2);}
        }
    }

    public sealed partial class Patrol
    {
        int corner,turnFrame,wait;
        float yaw0,pitch0;
        readonly Vector3[] stops={
            new(-6.5f,0,-13.8f),new(11.96f,0,-13.8f),new(11.96f,0,-21.05f),
            new(13.64f,0,-21.05f),new(13.64f,0,-14.49f),new(10.4f,0,-14.49f),
            new(10.4f,0,-15.75f),new(4.1f,0,-15.75f)};
        public string RecordInfo()=>beat+"\t"+elapsed.ToString("F3")+"\t"+corner+"\t"+transform.position.ToString("F2")+"\t"+work.ToString("F3");
        public int outtake;
        public bool Extras=>beat==Beat.Wake && elapsed>7.6f;
        public bool Finished=>outtake>=240;
        void FrameLook(float yaw,float tilt)
        {
            transform.rotation=Quaternion.Euler(0,yaw,0);
            pitch=tilt;
            eye.localRotation=Quaternion.Euler(tilt,0,0);
        }
        void Pan(Vector3 point,float progress)
        {
            var end=Quaternion.LookRotation(point-eye.position).eulerAngles;
            if(progress<=0){yaw0=transform.eulerAngles.y;pitch0=pitch;}
            float u=Mathf.SmoothStep(0,1,progress);
            FrameLook(Mathf.LerpAngle(yaw0,end.y,u),Mathf.LerpAngle(pitch0,end.x,u));
        }
        public Key Direct(int f)
        {
            released=false;
            if(f<0)return Key.None;
            if(Extras)return Key.None;
            if(opening==null)return Key.Digit1;
            if(beat==Beat.Visit)FrameLook(.44f*Mathf.Sin(elapsed*.8f),4+Mathf.Sin(elapsed*.56f));
            if(beat==Beat.Pickup){
                Pan(opening.torch.position,(elapsed-.65f)/1.58f);
                if(elapsed>3.25f)return Key.E;
            }
            if(beat==Beat.Walk || beat==Beat.Search){
                if(corner<stops.Length){
                    Vector3 d=stops[corner]-transform.position;d.y=0;
                    if(d.magnitude<.085f){
                        corner++;turnFrame=0;return Key.None;
                    }
                    int span=corner==0?37:corner==1||corner==2?19:14;
                    float tilt=corner==2||corner==4?26:corner==3?17:corner>4?13:8;
                    var point=eye.position+d.normalized*3-Vector3.up*(3*Mathf.Tan(tilt*Mathf.Deg2Rad));
                    if(corner==0 && elapsed<.56f)return Key.None;
                    Pan(point,turnFrame++/(float)span);
                    if(turnFrame>span){
                        FrameLook(transform.eulerAngles.y,tilt+.72f*Mathf.Sin(f*.56f));
                        return Key.W;
                    }
                }else Pan(opening.WitnessPoint,(wait++-8)/26f);
            }
            if(beat==Beat.Repair || beat==Beat.ResetBreaker){
                float pause=beat==Beat.Repair?2.63f:1.95f;
                Pan(opening.panel.position,(elapsed-pause)/1.41f);
                if(elapsed>pause+2.12f)return Key.E;
            }
            if(beat==Beat.Check)Pan(opening.WitnessPoint,(elapsed-.91f)/1.25f);
            if(beat==Beat.Reveal)Pan(opening.FacePoint,(elapsed-1.83f)/1.93f);
            if(beat==Beat.Stare)Pan(opening.FacePoint,1);
            return Key.None;
        }
    }
}
#endif
