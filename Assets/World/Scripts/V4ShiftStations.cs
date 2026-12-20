using UnityEngine;
using UnityEngine.SceneManagement;

namespace Mirim.World
{
    // The guard desk, apartment door and recycling enclosure are part of the V4 mesh.
    // The desk equipment is authored separately from the interaction volumes.
    // Runtime props and equipment collision volumes are owned by the loaded shift.
    internal sealed class V4ShiftStations
    {
        private readonly GameObject props;
        private readonly Collider intercom;
        private readonly Collider parcel, charms;

        public Transform Intercom => intercom.transform;

        public V4ShiftStations(Scene scene)
        {
            props = new GameObject("Shift world objects");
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
            // Bounds in V4 world metres. Keep the passage between the two exercise
            // stations clear. Their bars and pedals are spread across art meshes.
            Equipment("Exercise bars", new Vector3(.50f,1.05f,10.50f), new Vector3(2.66f,2.10f,.16f));
            Equipment("Exercise pedals", new Vector3(4.50f,.80f,10.09f), new Vector3(2.62f,1.60f,.99f));
            Equipment("Left swing seat and chains", new Vector3(-.95f,1.30f,-4), new Vector3(.83f,2.60f,.38f));
            Equipment("Right swing seat and chains", new Vector3(.95f,1.30f,-4), new Vector3(.83f,2.60f,.38f));
            Equipment("Seesaw", new Vector3(0,.37f,0), new Vector3(3.30f,.74f,.52f));
        }

        private void Equipment(string name, Vector3 center, Vector3 size)
        {
            var equipment = new GameObject(name);
            equipment.transform.SetParent(props.transform, false);
            equipment.transform.position = center;
            equipment.AddComponent<BoxCollider>().size = size;
        }

        private Collider DeskProp(string name, Vector3 position, Vector3 size, Color color)
        {
            var model = Resources.Load<GameObject>("DeskParcel");
            if (model)
            {
                var package = Object.Instantiate(model, props.transform, false);
                package.name = name;
                package.transform.position = position;
                var bounds = package.AddComponent<BoxCollider>();
                bounds.size = size;
                return bounds;
            }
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
            if (hit.collider.name == "Ground-Guard_Solid_Wood" && hit.point.z < -22.1f)
                return ActionId.DeskPurchase;
            if (door && door.label == "102   /   102" && stage == ShiftStage.DeliverParcel)
                return ActionId.Deliver;
            if (hit.collider.name.StartsWith("Ground-Recycling_Solid_", System.StringComparison.Ordinal))
                return ActionId.CheckDoor;
            return null;
        }

        public void Dispose() => Object.Destroy(props);
    }
}
