using UnityEngine;

namespace Mirim.World
{
    // Scene references survive GameObject renames. Coordinates are world metres.
    [System.Serializable]
    public sealed class PatrolLayout
    {
        public Transform machineDoor;
        public ApartmentDoor deliveryDoor;
        public ApartmentDoor lobby;
        public Collider desk;
        public Collider[] recycling;
        public Vector3 intercom = new(-5.369f,.895f,-22.396f);
        public Vector3 charms = new(-5.828f,.926f,-22.327f);
        public Vector3 parcel = new(-7.69f,.98f,-22.365f);
        public Vector3 journal = new(-7.246f,.855f,-22.389f);
        public float deskEdge = -22.1f;
        public Vector3[] lifts = {
            new(-18.01f,.8f,1.75f), new(-.64f,.8f,21.356f), new(21.356f,.8f,-.36f)
        };
        public Vector3 booth = new(-6.5f,.04f,-21.08f);
        public Vector3 machineInterior = new(1,-3.8f,-19.95f);
        public Vector3 residentStart = new(-6.95f,0,-16.65f);
        public Vector3[] deliveryRoute = {
            new Vector3(-6.5f,0,-18.8f),
            new Vector3(-6.5f,0,14.5f),
            new Vector3(0,0,14.5f),
            new Vector3(0,0,16),
            new Vector3(0,.8f,18.5f),
            new Vector3(0,.8f,19.85f),
            new Vector3(-10.8f,.8f,19.85f)
        };
        public Vector3[] recyclingRoute = {
            new Vector3(-6.5f,0,-18.8f),
            new Vector3(4.7f,0,-18.8f),
            new Vector3(4.7f,0,-20.25f)
        };
        public Vector3[] garageRoute = {
            new Vector3(4.7f,0,-18.8f),
            new Vector3(7.5f,0,-18.8f),
            new Vector3(7.5f,0,-14),
            new Vector3(11.96f,0,-14),
            new Vector3(11.96f,-1.9f,-21.05f),
            new Vector3(13.64f,-1.9f,-21.05f),
            new Vector3(13.64f,-3.8f,-14.5f),
            new Vector3(12.4f,-3.8f,-14.5f),
            new Vector3(12.4f,-3.8f,-15.6f),
            new Vector3(8.2f,-3.8f,-15.6f),
            new Vector3(1,-3.8f,-15.85f)
        };
        public Vector3[] openingRoute = {
            new(-6.5f,0,-19.2f), new(-6.5f,0,-13.8f), new(11.96f,0,-13.8f),
            new(11.96f,0,-16.8f),new(11.96f,-1.9f,-21.1f),new(13.64f,-1.9f,-21.1f),
            new(13.64f,-3.8f,-16.6f),new(13.64f,-3.8f,-14.49f)
        };

        public bool Valid => machineDoor && deliveryDoor && lobby && desk &&
            recycling != null && recycling.Length > 0 && System.Array.TrueForAll(recycling, c=>c) &&
            lifts?.Length == 3 && deliveryRoute?.Length > 0 && recyclingRoute?.Length > 0 &&
            garageRoute?.Length >= 2 && openingRoute?.Length == 8;
    }
}
