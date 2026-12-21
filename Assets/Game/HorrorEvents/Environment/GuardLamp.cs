using UnityEngine;

namespace Mirim.Atmosphere
{
    // Only the weaker tube sags. OpeningScene owns the power cut (light intensity).
    public sealed class GuardLamp : MonoBehaviour
    {
        Renderer weak;
        Renderer steady;
        Light ballast;
        Light primary;
        Color weakGlow, steadyGlow, weakColor;
        float nominal, elapsed;
        MaterialPropertyBlock block;

        public static void Install(Transform parent)
        {
            var prefab = Resources.Load<GameObject>("BoothLights");
            if (!prefab) return;
            var unit = Instantiate(prefab, parent, false);
            unit.transform.position = new Vector3(-6.5f, 2.84f, -21.78f);
            foreach (var root in parent.gameObject.scene.GetRootGameObjects())
            {
                foreach (var lamp in root.GetComponentsInChildren<Light>())
                {
                    if (lamp.name != "Lamp" || lamp.type != LightType.Point) continue;
                    var p = lamp.transform.position;
                    if (Near(p, 2.49f, -21.45f) || Near(p, 2.30f, -19.72f) || Near(p, 2.22f, -23.16f))
                        lamp.enabled = false;
                }
            }
            unit.AddComponent<GuardLamp>();
        }

        static bool Near(Vector3 p, float y, float z) =>
            (p - new Vector3(-6.5f, y, z)).sqrMagnitude < .0025f;

        Material warm, cool, amber;

        static Material LitCopy(Material original)
        {
            var instance = new Material(original);
            instance.EnableKeyword("_EMISSION");
            return instance;
        }

        void OnDestroy()
        {
            if (warm) Destroy(warm);
            if (cool) Destroy(cool);
            if (amber) Destroy(amber);
        }

        void Awake()
        {
            block = new MaterialPropertyBlock();
            weak = transform.Find("Weak").GetComponent<Renderer>();
            steady = transform.Find("Steady").GetComponent<Renderer>();
            ballast = transform.Find("Ballast").GetComponent<Light>();
            primary = transform.Find("Primary").GetComponent<Light>();
            weak.sharedMaterial = warm = LitCopy(weak.sharedMaterial);
            steady.sharedMaterial = cool = LitCopy(steady.sharedMaterial);
            foreach (string side in new[] { "Porch", "Rear" })
            {
                var housing = transform.Find(side).GetComponent<Renderer>();
                var slots = housing.sharedMaterials;
                for (int i = 0; i < slots.Length; i++)
                {
                    if (slots[i].name != "Amber") continue;
                    if (!amber) amber = LitCopy(slots[i]);
                    slots[i] = amber;
                }
                housing.sharedMaterials = slots;
            }
            nominal = primary.intensity;
            weakGlow = weak.sharedMaterial.GetColor("_EmissionColor");
            steadyGlow = steady.sharedMaterial.GetColor("_EmissionColor");
            weakColor = ballast.color;
        }

        void LateUpdate()
        {
            elapsed = Mathf.Repeat(elapsed + Time.deltaTime, 23.7f);
            float sag = .40f * Dip(5.6f, .24f) + .21f * Dip(13.1f, .47f) + .34f * Dip(19.84f, .28f);
            float gain = .98f + .018f * Mathf.Sin(elapsed * 2.12f) - sag;
            float power = primary.enabled ? Mathf.Clamp01(primary.intensity / nominal) : 0f;
            // Colour modulation leaves the scripted blackout and power restoration intact.
            ballast.color = Color.Lerp(Color.black, weakColor, Mathf.Sqrt(gain));
            block.SetColor("_EmissionColor", weakGlow * (gain * power));
            weak.SetPropertyBlock(block);
            block.SetColor("_EmissionColor", steadyGlow * power);
            steady.SetPropertyBlock(block);
        }

        float Dip(float center, float width) =>
            Mathf.SmoothStep(1f, 0f, Mathf.Abs(elapsed - center) / width);
    }
}
