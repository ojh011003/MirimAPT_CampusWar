using UnityEngine;
using UnityEngine.SceneManagement;

namespace Mirim.World
{
    // The guard desk, apartment door and recycling enclosure are part of the V4 mesh.
    // The phone and charms are modeled in Station.fbx.
    internal sealed class V4ShiftStations
    {
        private readonly GameObject props;
        private readonly Collider intercom;
        private readonly Collider parcel, charms;

        public V4ShiftStations(Scene scene)
        {
            props = new GameObject("Shift desk props");
            SceneManager.MoveGameObjectToScene(props, scene);
            Collider Target(string name, Vector3 center, Vector3 size)
            {
                var target = new GameObject(name);
                target.transform.SetParent(props.transform, false);
                target.transform.position = center;
                var box = target.AddComponent<BoxCollider>();
                box.size = size;
                return box;
            }
            intercom = Target("Intercom", new Vector3(-5.369f,.895f,-22.396f), new Vector3(.32f,.18f,.31f));
            charms = Target("Charm stand", new Vector3(-5.828f,.926f,-22.327f), new Vector3(.248f,.232f,.172f));
            parcel = DeskProp("Parcel", new Vector3(-7.69f,.98f,-22.365f),
                new Vector3(.346f,.34f,.30f), new Color(.63f,.44f,.24f));
        }

        private Collider DeskProp(string name, Vector3 position, Vector3 size, Color color)
        {
            var prop = GameObject.CreatePrimitive(PrimitiveType.Cube);
            prop.name = name;
            prop.transform.SetParent(props.transform, false);
            prop.transform.position = position;
            prop.transform.localScale = size;
            var properties = new MaterialPropertyBlock();
            properties.SetColor("_BaseColor", color);
            prop.GetComponent<Renderer>().SetPropertyBlock(properties);
            return prop.GetComponent<Collider>();
        }

        public ActionId? Identify(RaycastHit hit, ApartmentDoor door, ShiftStage stage)
        {
            if (hit.collider == intercom) return ActionId.Intercom;
            if (hit.collider == parcel) return ActionId.PickupParcel;
            if (!hit.collider) return null;
            if (hit.collider == charms) return ActionId.Shop;
            if (door && door.label == "102   /   102" && stage == ShiftStage.DeliverParcel)
                return ActionId.Deliver;
            if (hit.collider.name.StartsWith("Ground-Recycling_Solid_", System.StringComparison.Ordinal))
                return ActionId.CheckDoor;
            return null;
        }

        public void Dispose() => Object.Destroy(props);
    }
}
