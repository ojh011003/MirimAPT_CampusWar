using UnityEngine;
using V = UnityEngine.Vector3;

namespace MirimAPT.World.Editor
{
    internal sealed partial class DummyDemoBuilder
    {
        private void BuildLayout()
        {
            var root = layout.transform;
            var office = Node(root, "GuardOffice", V.zero);
            Block(office, "Floor", new V(0,-.1f,-2), new V(4.8f,.2f,4), "Wood");
            Block(office, "Ceiling", new V(0,3.1f,-2), new V(4.8f,.2f,4), "Plaster");
            Block(office, "Back", new V(0,1.5f,-4.1f), new V(5,3,.2f), "Plaster");
            foreach (int side in new[] { -1, 1 })
            {
                Block(office, "Side" + side, new V(side*2.5f,1.5f,-2), new V(.2f,3,4), "Plaster");
                Block(office, "Jamb" + side, new V(side*1.5f,1.5f,0), new V(1.8f,3,.16f), "Plaster");
            }

            var hall = Node(root, "Corridor", V.zero);
            Block(hall, "Floor", new V(0,-.1f,4), new V(2.4f,.2f,8), "Concrete");
            Block(hall, "Ceiling", new V(0,3.1f,4), new V(2.4f,.2f,8), "Plaster");
            foreach (int side in new[] { -1, 1 })
                Block(hall, "Wall" + side, new V(side*1.3f,1.5f,4), new V(.2f,3,8), "Plaster");

            var stairs = Node(root, "Stairwell", V.zero);
            Block(stairs, "Ceiling", new V(1.3f,3.1f,11.25f), new V(5,.2f,6.5f), "Concrete");
            Flight(stairs, "UpperFlight", 0, 0, 8, 1);
            Block(stairs, "HalfLanding", new V(1.3f,-1.6f,13.25f), new V(5,.2f,2.5f), "Concrete");
            Flight(stairs, "LowerFlight", 2.6f, -1.5f, 12, -1);
            Block(stairs, "OuterWall", new V(-1.3f,.1f,11.25f), new V(.2f,5.8f,6.5f), "Plaster");
            Block(stairs, "EndWall", new V(1.3f,.1f,14.6f), new V(5.4f,5.8f,.2f), "Plaster");
            Block(stairs, "ReturnWall", new V(3.9f,-.4f,11.25f), new V(.2f,5.2f,6.5f), "Plaster");
            Block(stairs, "Divider", new V(1.3f,-.9f,10), new V(.2f,4.2f,4), "Steel");

            var garage = Node(root, "Parking", new V(0,-3,0));
            Block(garage, "Floor", new V(6.7f,-.1f,2.5f), new V(10.6f,.2f,11), "Concrete");
            Block(garage, "Ceiling", new V(6.7f,2.87f,2.5f), new V(10.6f,.2f,11), "Concrete");
            Block(garage, "WestWall", new V(1.3f,1.5f,2.5f), new V(.2f,3,11), "Concrete");
            Block(garage, "NorthWall", new V(7.9f,1.5f,8.1f), new V(8.2f,3,.2f), "Concrete");
            Block(garage, "SouthWall", new V(6.7f,1.5f,-3.1f), new V(10.6f,3,.2f), "Concrete");
            Block(garage, "EastSouth", new V(12.1f,1.5f,-.8f), new V(.2f,3,4.4f), "Concrete");
            Block(garage, "EastNorth", new V(12.1f,1.5f,5.3f), new V(.2f,3,5.4f), "Concrete");

            var machine = Node(root, "MachineRoom", new V(12,-3,0));
            Block(machine, "Floor", new V(2,-.1f,2), new V(4,.2f,4), "Concrete");
            Block(machine, "Ceiling", new V(2,3.1f,2), new V(4,.2f,4), "Concrete");
            Block(machine, "BackWall", new V(4.1f,1.5f,2), new V(.2f,3,4), "Steel");
            Block(machine, "SouthWall", new V(2,1.5f,-.1f), new V(4,3,.2f), "Steel");
            Block(machine, "NorthWall", new V(2,1.5f,4.1f), new V(4,3,.2f), "Steel");
            var door = Item(machine, "MachineDoor", new V(.1f,0,1.4f));
            Shape(door,"Leaf",new V(0,1.05f,.6f),new V(.1f,2.1f,1.2f),"Steel");
            Shape(door,"Handle",new V(-.08f,1,1.04f),new V(.08f,.06f,.16f),"Amber");
            Box(door,new V(0,1.05f,.6f),new V(.1f,2.1f,1.2f));

            Props(office, hall, garage);
            ActorsAndRoute(root);
            var spawn = entries["/Markers/PlayerSpawn"].node;
            var player = Node(root, "Player", root.InverseTransformPoint(spawn.position));
            var controller = Component<CharacterController>(player);
            controller.height = 1.8f;
            controller.center = V.up * .9f;
            controller.radius = .28f;
            controller.skinWidth = .03f;
            controller.stepOffset = .25f;
            controller.minMoveDistance = 0;
            // Keep the original camera's serialized identity across regeneration.
            var camera = Node(root, "PreviewCamera", V.zero);
            camera.SetParent(player, false);
            camera.localPosition = V.up * 1.6f;
            Component<Camera>(camera).nearClipPlane = .05f;
            Component<Camera>(camera).fieldOfView = 70;
            camera.tag = "MainCamera";
            Component<AudioListener>(camera);
            Component<FirstPersonGuard>(player);
            var sun = Node(root, "NightFill", V.zero);
            sun.localRotation = Quaternion.Euler(60,-35,0);
            var fill = Component<Light>(sun);
            fill.type = LightType.Directional;
            fill.intensity = .45f;
            fill.color = new Color(.76f,.83f,1);
            Lamp(office, "DeskLight", new V(-1,2.65f,-1.8f), new Color(1,.8f,.55f));
            Lamp(hall, "HallLight", new V(0,2.75f,2), new Color(.76f,1,.82f));
            Lamp(stairs, "LandingLight", new V(1.3f,1,13), new Color(.82f,.92f,1));
            Lamp(garage, "ParkingLight", new V(7,2.8f,2), new Color(.86f,.93f,1));
            Lamp(machine, "ServiceLight", new V(2,2.6f,2), new Color(1,.72f,.52f));
        }

        private void Flight(Transform parent, string name, float x, float top, float z, int direction)
        {
            const float run = 4, drop = 1.5f;
            var root = Item(parent, name, new V(x,top,z));
            const int steps = 10;
            for (int i = 0; i < steps; i++)
            {
                float midpoint = (i+.5f)/steps;
                Shape(root,"Tread"+i,new V(0,-drop*midpoint-.1f,direction*run*midpoint),
                    new V(2.4f,.2f,run/steps),"Concrete");
            }
            // Rotate the collision parent, keeping stair meshes horizontal.
            var slope = Quaternion.Euler(direction*Mathf.Atan2(drop,run)*Mathf.Rad2Deg,0,0);
            root.localRotation = slope;
            Visual(root).localRotation = Quaternion.Inverse(slope);
            V middle = Quaternion.Inverse(slope)*new V(0,-drop/2,direction*run/2);
            Box(root, middle + V.down*.1f, new V(2.4f,.2f,Mathf.Sqrt(run*run+drop*drop)));
            entries[keys[root]+"/ArtMount"].node.localRotation = Quaternion.Inverse(slope);
        }

        private void Lamp(Transform parent, string name, V pos, Color color)
        {
            var light = Component<Light>(Node(parent,name,pos));
            light.type = LightType.Point;
            light.intensity = 3;
            light.range = 8;
            light.color = color;
        }

        private void Props(Transform office, Transform hall, Transform garage)
        {
            var desk = Item(office,"Desk",new V(-1.55f,0,-2));
            Shape(desk,"Top",new V(0,.8f,0),new V(1.2f,.12f,1.7f),"Wood");
            foreach (int side in new[] {-1,1})
                Shape(desk,"Leg"+side,new V(0,.4f,side*.68f),new V(1,.8f,.12f),"Steel");
            Box(desk,new V(0,.43f,0),new V(1.2f,.86f,1.7f));
            Component<WorldInteraction>(desk).action = ActionId.Shop;
            var parcel = Block(office,"Parcel",new V(-1.55f,1.035f,-2.35f),new V(.46f,.35f,.38f),"Wood");
            Component<WorldInteraction>(parcel).action = ActionId.PickupParcel;
            var intercom = Block(office,"Intercom",new V(-1.55f,.94f,-1.55f),new V(.32f,.16f,.25f),"Rubber");
            Component<WorldInteraction>(intercom).action = ActionId.Intercom;
            Shape(intercom,"Button",new V(.08f,.087f,0),new V(.06f,.014f,.06f),"Amber");
            var delivery = Item(hall,"DeliveryPoint",new V(1.15f,0,2.7f));
            Shape(delivery,"Panel",new V(0,1.06f,0),new V(.08f,.48f,.36f),"Blue");
            Box(delivery,new V(0,1.06f,0),new V(.08f,.48f,.36f));
            Component<WorldInteraction>(delivery).action = ActionId.Deliver;
            var mat = Item(hall,"RubberMat",new V(0,0,4.5f));
            Shape(mat,"Mat",new V(0,.009f,0),new V(2.15f,.018f,1.3f),"Rubber");
            Box(mat,new V(0,.9f,0),new V(2.2f,1.8f,1.3f),true);
            var dim = Item(hall,"DimZone",new V(0,0,6.5f));
            Shape(dim,"UnlitFixture",new V(0,2.8f,0),new V(.25f,.1f,.8f),"Rubber");
            Box(dim,new V(0,1.4f,0),new V(2.4f,2.8f,2),true);
            var recycling = Block(garage,"RecyclingDoor",new V(4.6f,1.05f,-2.95f),new V(1.2f,2.1f,.1f),"Steel");
            Component<WorldInteraction>(recycling).action = ActionId.CheckDoor;
            Shape(recycling,"Handle",new V(.45f,0,.09f),new V(.15f,.05f,.08f),"Amber");

            var car = Item(garage,"Car",new V(8,0,2));
            Shape(car,"Body",new V(0,.61f,0),new V(1.8f,.58f,4.1f),"Blue");
            Shape(car,"Cabin",new V(0,1.16f,-.15f),new V(1.49f,.53f,2.1f),"Steel");
            Box(car,new V(0,.86f,0),new V(1.8f,1.08f,4.1f));
            foreach (int side in new[] {-1,1})
                foreach (int axle in new[] {-1,1})
                {
                    var wheel = Shape(car,"Wheel"+side+"_"+axle,new V(side*.83f,.31f,axle*1.25f),
                        new V(.62f,.12f,.62f),"Rubber",PrimitiveType.Cylinder);
                    wheel.localRotation = Quaternion.Euler(0,0,90);
                }

            var key = Item(garage,"CarKey",new V(7.17f,.035f,2));
            Shape(key,"Grip",new V(.085f,0,0),new V(.09f,.045f,.064f),"Rubber");
            Shape(key,"Blade",new V(.155f,0,0),new V(.07f,.025f,.035f),"Steel");
            const int segments = 12;
            for (int i = 0; i < segments; i++)
            {
                float angle = 2*Mathf.PI*i/segments;
                var link = Shape(key,"Ring"+i,new V(.057f*Mathf.Cos(angle),0,.057f*Mathf.Sin(angle)),
                    new V(.034f,.015f,.015f),"Amber");
                link.localRotation = Quaternion.Euler(0,90-angle*Mathf.Rad2Deg,0);
            }
            Box(key,new V(.06f,0,0),new V(.27f,.09f,.15f),true);
        }

        private void ActorsAndRoute(Transform root)
        {
            var marks = Node(root,"Markers",V.zero);
            Node(marks,"PlayerSpawn",new V(-.3f,0,-3));
            Node(marks,"ResidentWait",new V(1.5f,0,-1.5f));
            // Read in order for descent, reversed for the trip back.
            var route = Node(marks,"RoundTrip",V.zero);
            V[] points = { new V(0,0,-1),new V(0,0,1),new V(0,0,8),new V(0,-1.5f,13),
                new V(2.6f,-1.5f,13),new V(2.6f,-3,8),new V(2.6f,-3,5.4f),
                new V(6,-3,5.4f),new V(10,-3,5.4f),new V(11.1f,-3,2) };
            for (int i=0;i<points.Length;i++) Node(route,"Waypoint"+i.ToString("00"),points[i]);
            Node(marks,"MachineDoorApproach",points[points.Length-1]);
            Node(marks,"MachineRoomInside",new V(14,-3,2));
            Actor(root,"Resident",new V(1.5f,0,-1.5f),false);
            Actor(root,"GhostRevealed",new V(1.5f,0,-1.5f),true);
        }

        private void Actor(Transform parent, string name, V feet, bool ghost)
        {
            var actor = Item(parent,name,feet);
            var capsule = Component<CapsuleCollider>(actor);
            float height = ghost ? 2.05f : 1.7f;
            capsule.height = height;
            capsule.radius = .24f;
            capsule.center = V.up*height/2;
            string cloth = ghost ? "Maroon" : "Blue";
            string skin = ghost ? "Ash" : "Skin";
            Shape(actor,"Torso",V.up*(ghost?1.32f:.99f),new V(.42f,.31f,.32f),cloth,PrimitiveType.Capsule);
            Shape(actor,"Neck",V.up*(height-.37f),new V(.13f,.1f,.13f),skin,PrimitiveType.Capsule);
            Shape(actor,"Head",new V(0,height-.18f,.025f),new V(.32f,.36f,.32f),skin,PrimitiveType.Sphere);
            Shape(actor,"Nose",new V(0,height-.18f,.18f),new V(.08f,.07f,.09f),skin,PrimitiveType.Sphere);
            foreach (int side in new[] {-1,1})
            {
                Shape(actor,"Leg"+side,new V(side*.11f,ghost?.53f:.36f,0),new V(.17f,ghost?.53f:.36f,.19f),
                    "Rubber",PrimitiveType.Capsule);
                Shape(actor,"Arm"+side,new V(side*.26f,ghost?.99f:.97f,.02f),new V(.13f,ghost?.55f:.29f,.14f),
                    cloth,PrimitiveType.Capsule);
            }
            actor.gameObject.SetActive(!ghost);
        }
    }
}
