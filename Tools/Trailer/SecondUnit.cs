#if UNITY_EDITOR
// Install in Assets only in the disposable Studio project. No scene is saved.
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

namespace Mirim.World
{
    [DefaultExecutionOrder(9500)]
    public sealed class SecondUnit : MonoBehaviour
    {
        public static void Run()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/MirimV4.unity");
            SessionState.SetBool("SecondUnit",true);
            EditorApplication.EnterPlaymode();
        }
        [RuntimeInitializeOnLoadMethod]
        static void Boot()
        {
            if(SessionState.GetBool("SecondUnit",false)) new GameObject("Second unit").AddComponent<SecondUnit>();
        }
        NightShift shift;
        ShiftEscort guide;
        Transform player,gran,man;
        Camera cam;
        Light torch;
        RenderTexture rt;
        Texture2D pic;
        ApartmentDoor lobby;
        readonly Queue<Vector3> trail = new();
        int frame=-10;
        Vector3 smooth;
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        static float Ease(float u)=>Mathf.SmoothStep(0,1,u);
        void Start()
        {
            var patrol=FindAnyObjectByType<Patrol>();
            patrol.enabled=false;
            player=patrol.transform;
            shift=player.GetComponent<NightShift>();
            cam=player.GetComponentInChildren<Camera>();
            torch=cam.transform.Find("Patrol flashlight").GetComponent<Light>();
            player.Find("Guard ArtMount").gameObject.SetActive(false);
            player.GetComponent<CharacterController>().enabled=false;
            foreach(var d in FindObjectsByType<ApartmentDoor>(FindObjectsSortMode.None))
                if(d.name=="Lobby 102")lobby=d;
            Time.captureFramerate=24;
            Directory.CreateDirectory("../frames");
            rt=new RenderTexture(1280,720,24);
            pic=new Texture2D(1280,720,TextureFormat.RGB24,false);
            cam.targetTexture=rt;
            Debug.Log("UNIT ready");
        }
        void Aim(Vector3 pos,Vector3 target,float fov=60,float walk=0)
        {
            player.position=pos-Vector3.up*1.6f;
            float t=frame/24f;
            cam.transform.position=pos+V(.018f*walk*Mathf.Sin(t*6),.009f*Mathf.Sin(t*1.9f)+walk*.022f*Mathf.Sin(t*12),0);
            cam.transform.LookAt(target);
            cam.transform.Rotate(.21f*Mathf.Sin(t*2.4f),.24f*Mathf.Sin(t*1.4f),.38f*walk*Mathf.Cos(t*6));
            cam.fieldOfView=fov;
        }
        void Follow(Transform actor,Vector3 from,float height=1.22f)
        {
            if(trail.Count==0){
                for(int i=0;i<34;i++)trail.Enqueue(Vector3.Lerp(from,actor.position,i/34f));
                smooth=from;
            }
            trail.Enqueue(actor.position);
            smooth=Vector3.Lerp(smooth,trail.Dequeue(),.32f);
            Aim(smooth+Vector3.up*1.61f,actor.position+Vector3.up*height,62,1);
        }
        void Stage(int f)
        {
            float t=f/24f;
            if(f==0){
                shift.enabled=false;
                guide=player.GetComponent<ShiftEscort>();
                gran=guide.Grandmother.transform;
                man=GameObject.Find("Car key resident").transform;
                shift.State.Apply(ActionId.Intercom);
                GameSignals.Play(Cue.Spawn,Mission.Parcel);
            }
            if(f<144){
                float u=Ease(t/3.5f);
                Aim(V(-6.52f+u*.89f,1.58f-u*.18f,-21.29f-u*.27f),
                    V(-6.48f+u*1.11f,1.26f-u*.36f,-22.4f),63-12*u);
            }else if(f<288){
                float u=Ease((t-6)/3.6f);
                Aim(V(-6.56f,1.62f,-21.92f+u*1.39f),gran.position+Vector3.up*1.32f,65-9*u,u<1?1:0);
            }else if(f<384){
                float u=Ease((t-12)/2.8f);
                Aim(V(-6.75f-u*.62f,1.6f-u*.1f,-21.26f),V(-6.85f-.84f*u,1.07f-.09f*u,-22.36f),62-8*u);
            }else if(f<1116){
                if(f==384){
                    shift.State.Apply(ActionId.PickupParcel);
                    GameSignals.Play(Cue.Follow,Mission.Parcel);
                }
                if(lobby && !lobby.IsOpen && gran.position.z>15.4f)lobby.Toggle();
                if(!guide.AtDelivery)Follow(gran,V(-6.5f,.02f,-21.28f));
                else Aim(smooth+Vector3.up*1.61f,gran.position+Vector3.up*1.27f,62-7*Ease((t-45)/1.5f));
            }else if(f<1224){
                float u=Ease((t-46.5f)/4.5f);
                Aim(gran.position+V(2.06f-u*.49f,1.61f,-.13f),gran.position+Vector3.up*1.33f,49-u*6);
            }else if(f<1344){
                if(f==1224){
                    shift.State.Apply(ActionId.Deliver);
                    GameSignals.Play(Cue.Dismiss,Mission.Parcel);
                }
                float u=Ease((t-51)/3);
                Aim(V(-6.58f+.58f*u,1.48f-.12f*u,-21.33f-.27f*u),V(-6.39f+.56f*u,.94f,-22.32f),58-12*u);
            }else if(f<1536){
                if(f==1344){
                    shift.State.Apply(ActionId.DeskPurchase);
                    GameSignals.Play(Cue.Spawn,Mission.Resident);
                    trail.Clear();
                }
                float u=Ease((t-56)/3.4f);
                Aim(V(-6.5f,1.62f,-21.45f+.96f*u),man.position+Vector3.up*1.48f,61-13*u);
            }else if(f<1704){
                if(f==1536)GameSignals.Play(Cue.Follow,Mission.Resident);
                Follow(man,V(-6.5f,0,-20.75f),1.37f);
            }else if(f<1896){
                if(f==1704){
                    shift.State.Apply(ActionId.CheckDoor);
                    GameSignals.Play(Cue.Spawn,Mission.CarKey);
                }
                float u=Ease((t-71)/5);
                Aim(V(2.88f+.6f*u,1.6f,-18.64f-.43f*u),man.position+Vector3.up*1.5f,59-13*u);
            }else if(f<2040){
                if(f==1896){
                    torch.enabled=true;
                    var cc=man.GetComponent<CharacterController>();
                    cc.enabled=false;
                    man.position=V(12.35f,-3.77f,-15.6f);
                    cc.enabled=true;
                    // Skip the stair route already shown in the blackout sequence.
                    var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
                    var stop=typeof(ShiftEscort).GetField("parking",flags).GetValue(guide);
                    typeof(ShiftEscort).GetField("waypoint",flags).SetValue(guide,stop);
                    GameSignals.Play(Cue.Follow,Mission.CarKey);
                }
                float u=Ease((t-79)/4.4f);
                Aim(V(13.52f-3.30f*u,-2.19f,-14.59f-.95f*u),man.position+Vector3.up*1.24f,67-11*u,u<1?1:0);
            }else if(f<2184){
                float u=Ease((t-85)/3.6f),v=Ease((t-88)/2.8f);
                Aim(Vector3.Lerp(V(10.2f,-2.2f,-14.7f),V(8.95f,-2.2f,-13.05f),u)+V(-.86f,-1.04f,.47f)*v,
                    Vector3.Lerp(V(7,-2.71f,-13.4f),V(7.60f,-3.78f,-12.4f),u),61-22*v);
            }else if(f<2328){
                float u=Ease((t-91)/2.1f);
                Aim(V(9.23f,-2.19f,-13.42f-.85f*u),man.position+Vector3.up*(1.2f+.31f*u),63-15*u);
            }else if(f<2424){
                if(f==2328){GameSignals.Play(Cue.LeadToDoor,Mission.CarKey);trail.Clear();}
                Follow(man,V(9.33f,-3.78f,-14.08f),1.37f);
            }else if(f<2544){
                float u=Ease((t-101)/5);
                Aim(V(3.42f-u*.73f,-2.2f,-15.24f+.49f*u),V(1,-2.52f,-16.02f-.52f*u),64-8*u);
            }else if(f<2688){
                if(f==2544)GameSignals.Play(Cue.OpenDoor,Mission.CarKey);
                float u=Ease((t-106)/4.7f);
                Aim(V(2.68f-1.66f*Ease((t-106)/2.1f),-2.2f,-14.74f-3.23f*u),man.position+Vector3.up*1.36f,63-6*u,u<1?1:0);
            }else if(f==2688){
                shift.enabled=true;
                torch.enabled=false;
                GameSignals.Play(Cue.Reveal,Mission.CarKey);
            }
        }
        void LateUpdate()
        {
            try{
                if(frame<0){frame++;return;}
                if(frame==0 && File.Exists("../parking-only")){
                    Stage(0);
                    shift.State.Apply(ActionId.PickupParcel);
                    shift.State.Apply(ActionId.Deliver);
                    shift.State.Apply(ActionId.DeskPurchase);
                    GameSignals.Play(Cue.Spawn,Mission.Resident);
                    shift.State.Apply(ActionId.CheckDoor);
                    GameSignals.Play(Cue.Spawn,Mission.CarKey);
                    frame=1896;
                }
                Stage(frame);
                if(frame%24==0)Debug.Log($"UNIT {frame} {gran.position} {man.position} {guide.AtDelivery} {guide.InParking} {guide.AtDoor} {shift.InScare}");
                var old=RenderTexture.active;
                cam.Render();
                RenderTexture.active=rt;
                pic.ReadPixels(new Rect(0,0,1280,720),0,0,false);
                RenderTexture.active=old;
                File.WriteAllBytes("../frames/"+frame.ToString("D4")+".jpg",pic.EncodeToJPG(89));
                if(++frame>=2760 || File.Exists("../stop"))EditorApplication.Exit(0);
            }catch(System.Exception e){Debug.LogException(e);EditorApplication.Exit(2);}
        }
    }
}
#endif
