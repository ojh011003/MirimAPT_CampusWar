using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Mirim.World
{
    [RequireComponent(typeof(Camera)), DisallowMultipleComponent]
    public sealed class CourtyardRain : MonoBehaviour
    {
        public MeshRenderer[] paving;
        public Material wet;
        Camera eye, mirror;
        RenderTexture surface;
        Material film;
        Material[][] original;
        bool applied;

        void OnEnable()
        {
            if (!wet || paving == null || paving.Length == 0) return;
            eye = GetComponent<Camera>();
            mirror = new GameObject("Pavement reflection") { hideFlags = HideFlags.HideAndDontSave }.AddComponent<Camera>();
            mirror.enabled = false;
            var data = mirror.GetUniversalAdditionalCameraData();
            data.renderShadows = false;
            data.renderPostProcessing = false;
            film = new Material(wet) { hideFlags = HideFlags.HideAndDontSave };
            original = new Material[paving.Length][];
            for (int i = 0; i < paving.Length; i++) original[i] = paving[i].sharedMaterials;
        }

        void Apply(bool show)
        {
            if (applied == show) return;
            for (int i = 0; i < paving.Length; i++)
            {
                if (!paving[i]) continue;
                var materials = original[i];
                if (show) {
                    System.Array.Resize(ref materials, materials.Length + 1);
                    materials[materials.Length-1] = film;
                }
                paving[i].sharedMaterials = materials;
            }
            applied = show;
        }

        void LateUpdate()
        {
            if (!mirror) return;
            Vector3 pos = eye.transform.position;
            if (pos.y < .08f || pos.y > 20 || !eye.isActiveAndEnabled) { Apply(false); return; }
            int width = Mathf.Clamp(eye.pixelWidth / 2, 320, 960);
            int height = Mathf.Max(1, Mathf.RoundToInt(width / eye.aspect));
            if (!surface || surface.width != width || surface.height != height)
            {
                Release();
                surface = new RenderTexture(width,height,24,RenderTextureFormat.DefaultHDR) {
                    name = "Rain reflection", hideFlags = HideFlags.HideAndDontSave
                };
                film.SetTexture("_RainMirror", surface);
            }
            mirror.CopyFrom(eye);
            mirror.enabled = false;
            mirror.useOcclusionCulling = false;
            mirror.farClipPlane = Mathf.Min(85, eye.farClipPlane);
            pos.y = -pos.y;
            mirror.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(
                Vector3.Reflect(transform.forward, Vector3.up), -Vector3.Reflect(transform.up, Vector3.up)));
            mirror.ResetWorldToCameraMatrix();
            mirror.ResetProjectionMatrix();
            // Render only geometry above the paving, excluding the reflecting face.
            var plane = mirror.cameraToWorldMatrix.transpose * new Vector4(0,1,0,-.018f);
            mirror.projectionMatrix = mirror.CalculateObliqueMatrix(plane);
            var request = new UniversalRenderPipeline.SingleCameraRequest { destination = surface };
            RenderPipeline.SubmitRenderRequest(mirror, request);
            Apply(true);
        }

        void Release()
        {
            if (surface) { surface.Release(); Destroy(surface); }
        }
        void OnDisable()
        {
            Apply(false);
            if (mirror) Destroy(mirror.gameObject);
            if (film) Destroy(film);
            Release();
        }
    }
}