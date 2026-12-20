using UnityEngine;
using UnityEngine.SceneManagement;

namespace Mirim.World
{
    // The guard desk, apartment door and recycling enclosure are part of the V4 mesh.
    // Only the two handheld desk props are added when a shift starts.
    internal sealed class V4ShiftStations
    {
        private readonly GameObject props;
        private readonly Collider intercom;
        private readonly Collider parcel;

        public V4ShiftStations(Scene scene)
        {
            props = new GameObject("Shift desk props");
            SceneManager.MoveGameObjectToScene(props, scene);
            intercom = DeskProp("Intercom", new Vector3(-5.72f,.94f,-22.22f),
                new Vector3(.30f,.18f,.20f), Color.gray);
            parcel = DeskProp("Parcel", new Vector3(-7.65f,1f,-22.25f),
                new Vector3(.40f,.40f,.30f), new Color(.63f,.44f,.24f));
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
            if (hit.collider.name == "Ground-Guard_Solid_Wood" && hit.point.z < -22.1f)
                return ActionId.Shop;
            if (door && door.label == "102   /   102" && stage == ShiftStage.DeliverParcel)
                return ActionId.Deliver;
            if (hit.collider.name.StartsWith("Ground-Recycling_Solid_", System.StringComparison.Ordinal))
                return ActionId.CheckDoor;
            return null;
        }

        public void Dispose() => Object.Destroy(props);
    }
}
