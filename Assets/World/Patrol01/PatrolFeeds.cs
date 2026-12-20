using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Mirim.World
{
    public sealed class PatrolFeeds : MonoBehaviour
    {
        public Renderer[] panels;
        readonly RenderTexture[] images = new RenderTexture[2];
        Camera cameraHead;
        float next;
        int index;
        void OnEnable()
        {
            cameraHead = new GameObject("Security video"){hideFlags=HideFlags.HideAndDontSave}.AddComponent<Camera>();
            cameraHead.enabled=false;
            cameraHead.fieldOfView=53;
            cameraHead.aspect=16f/9;
            cameraHead.nearClipPlane=.08f;
            cameraHead.farClipPlane=62;
            var data=cameraHead.GetUniversalAdditionalCameraData();
            data.renderShadows=false;
            data.renderPostProcessing=false;
            var props=new MaterialPropertyBlock();
            for(int i=0;i<2;i++){
                images[i]=new RenderTexture(480,270,24);
                images[i].Create();
                props.SetTexture("_BaseMap",images[i]);
                panels[i].SetPropertyBlock(props);
            }
        }
        void LateUpdate()
        {
            var eye=Camera.main;
            if(!eye || Time.unscaledTime<next || (eye.transform.position-transform.position).sqrMagnitude>36)return;
            next=Time.unscaledTime+.125f;
            cameraHead.transform.SetPositionAndRotation(index==0?new Vector3(10,-.85f,-17.8f):new Vector3(-2,4,14),
                index==0?Quaternion.Euler(16,-34,0):Quaternion.Euler(15,166,0));
            RenderPipeline.SubmitRenderRequest(cameraHead,new UniversalRenderPipeline.SingleCameraRequest{destination=images[index]});
            index=1-index;
        }
        void OnDisable()
        {
            if(cameraHead)Destroy(cameraHead.gameObject);
            for(int i=0;i<2;i++){
                if(panels[i])panels[i].SetPropertyBlock(null);
                if(images[i]){images[i].Release();Destroy(images[i]);}
            }
        }
    }
}