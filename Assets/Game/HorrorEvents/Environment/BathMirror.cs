using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Mirim.World
{
    [RequireComponent(typeof(Camera)), DisallowMultipleComponent]
    public sealed class BathMirror : MonoBehaviour
    {
        public Renderer[] panels;
        Camera eye, view;
        Light lamp;
        RenderTexture image;
        Renderer active;
        readonly Plane[] planes = new Plane[6];
        MaterialPropertyBlock block;
        static readonly int Map = Shader.PropertyToID("_RoomReflection");
        static readonly int On = Shader.PropertyToID("_Reflecting");

        void OnEnable()
        {
            eye = GetComponent<Camera>();
            block = new MaterialPropertyBlock();
            view = new GameObject("Washroom reflection"){hideFlags=HideFlags.HideAndDontSave}.AddComponent<Camera>();
            view.enabled=false;
            var data=view.GetUniversalAdditionalCameraData();
            data.renderShadows=false;
            data.renderPostProcessing=false;
            lamp=new GameObject("Washroom practical"){hideFlags=HideFlags.HideAndDontSave}.AddComponent<Light>();
            lamp.type=LightType.Point;
            lamp.range=2.58f; lamp.intensity=2.1f;
            lamp.color=new Color(.94f,1,.96f);
            lamp.enabled=false;
        }

        void LateUpdate()
        {
            var pos=eye.transform.position;
            Renderer closest=null;
            float best=4.6f*4.6f;
            if (panels!=null && eye.isActiveAndEnabled)
            foreach(var panel in panels)
            {
                if (!panel || !panel.enabled) continue;
                Vector3 delta=pos-panel.bounds.center;
                float dist=delta.sqrMagnitude;
                if (dist>=best || Mathf.Abs(delta.y)>1.64f) continue;
                var right=panel.transform.parent.parent.right;
                if (Vector3.Dot(delta,-right)<.045f) continue;
                closest=panel; best=dist;
            }
            lamp.enabled=closest && best<10f;
            if (closest)
            {
                var basis=closest.transform.parent.parent;
                lamp.transform.position=closest.bounds.center-basis.right*.58f+Vector3.up*.74f+basis.forward*.23f;
                GeometryUtility.CalculateFrustumPlanes(eye,planes);
                if(!GeometryUtility.TestPlanesAABB(planes,closest.bounds))closest=null;
            }
            if (active!=closest)
            {
                if(active)active.SetPropertyBlock(null);
                active=closest;
            }
            if(!active)return;
            var normal=-active.transform.parent.parent.right;
            var point=active.bounds.center+normal*.0055f;
            var width=Mathf.Clamp(eye.pixelWidth/2,384,1152);
            int height=Mathf.Max(1,Mathf.RoundToInt(width/eye.aspect));
            if(!image || image.width!=width || image.height!=height)
            {
                Release();
                image=new RenderTexture(width,height,24,RenderTextureFormat.DefaultHDR){name="Bath mirror",hideFlags=HideFlags.HideAndDontSave};
            }
            view.CopyFrom(eye);
            view.enabled=false;
            view.useOcclusionCulling=false;
            view.farClipPlane=Mathf.Min(38,eye.farClipPlane);
            view.transform.SetPositionAndRotation(pos-2*Vector3.Dot(pos-point,normal)*normal,
                Quaternion.LookRotation(Vector3.Reflect(transform.forward,normal),Vector3.Reflect(transform.up,normal)));
            view.ResetWorldToCameraMatrix();
            view.ResetProjectionMatrix();
            Vector4 plane=new Vector4(normal.x,normal.y,normal.z,-Vector3.Dot(normal,point)-.007f);
            view.projectionMatrix=view.CalculateObliqueMatrix(view.cameraToWorldMatrix.transpose*plane);
            RenderPipeline.SubmitRenderRequest(view,new UniversalRenderPipeline.SingleCameraRequest{destination=image});
            block.SetTexture(Map,image);block.SetFloat(On,1);
            active.SetPropertyBlock(block);
        }

        void Release(){if(image){image.Release();Destroy(image);}}
        void OnDisable()
        {
            if(active) active.SetPropertyBlock(null);
            active=null;
            if(view)Destroy(view.gameObject);
            if(lamp)Destroy(lamp.gameObject);
            Release();
        }
    }
}
