using UnityEngine;

namespace Mirim.World
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class ApartmentDoor : MonoBehaviour
    {
        public enum Kind { Unit, Bedroom, Bathroom, Lobby }
        public Kind kind;
        public string label;
        public Vector3 slide;
        public ApartmentDoor partner;
        public bool IsOpen { get; private set; }
        public bool Blocked { get; private set; }
        public float Progress { get; private set; }

        Vector3 closed;
        Quaternion rotation;
        BoxCollider leaf;
        readonly Collider[] hits = new Collider[8];
        const float Travel = .46f;
        AudioSource hinge;
        bool moving;

        void PlayDoor(bool atStop)
        {
            if (!hinge)
            {
                var emitter = new GameObject("Unit door audio");
                emitter.transform.SetParent(transform, false);
                emitter.transform.localPosition = leaf.center;
                hinge = emitter.AddComponent<AudioSource>();
                hinge.playOnAwake = false;
                hinge.spatialBlend = 1;
                hinge.dopplerLevel = 0;
                hinge.volume = .43f;
                hinge.rolloffMode = AudioRolloffMode.Linear;
                hinge.maxDistance = 14;
            }
            string action = IsOpen ? "Open" : "Close";
            hinge.clip = Resources.Load<AudioClip>("UnitDoor/" + action + (atStop ? "Stop" : "Move"));
            if (!hinge.clip) return;
            hinge.time = atStop ? 0 : Mathf.Min(Travel - .001f, Travel * (IsOpen ? Progress : 1 - Progress));
            hinge.Play();
        }

        void Awake()
        {
            closed = transform.position;
            rotation = transform.rotation;
            leaf = GetComponent<BoxCollider>();
            enabled = false;
        }

        public void Toggle()
        {
            SetTarget(!IsOpen);
            if (partner) partner.SetTarget(IsOpen);
        }

        void SetTarget(bool open)
        {
            if (hinge) hinge.Stop();
            moving = false;
            IsOpen = open;
            Blocked = false;
            enabled = true;
        }

        void Pose(float p, out Vector3 pos, out Quaternion rot)
        {
            float t = Mathf.SmoothStep(0, 1, p);
            pos = closed + t * slide;
            rot = kind == Kind.Unit ? Quaternion.AngleAxis(-90 * t, Vector3.up) * rotation : rotation;
        }

        bool Occupied(float p)
        {
            Pose(p, out var pos, out var rot);
            var scale = transform.lossyScale;
            var center = pos + rot * Vector3.Scale(leaf.center, scale);
            Vector3 size = Vector3.Scale(leaf.size, scale);
            var extents = new Vector3(Mathf.Abs(size.x), Mathf.Abs(size.y), Mathf.Abs(size.z)) * .5f;
            // A CharacterController overlap query can under-report the capsule near a panel edge.
            // Keep escape room along the travel axis while closing, without widening the doorway collider.
            if (kind == Kind.Bedroom && !IsOpen)
            {
                var axis = Quaternion.Inverse(rot) * slide.normalized;
                extents += new Vector3(Mathf.Abs(axis.x), Mathf.Abs(axis.y), Mathf.Abs(axis.z)) * .105f;
            }
            int count = Physics.OverlapBoxNonAlloc(center, extents + Vector3.one * .015f,
                hits, rot, 1 << 2, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (hits[i] is CharacterController) return true;
            return false;
        }

        void Update()
        {
            float target = IsOpen ? 1 : 0;
            float next = Mathf.MoveTowards(Progress, target, Mathf.Min(.05f, Time.deltaTime) / Travel);
            Blocked = Occupied(next) || (partner && partner.Occupied(next));
            if (Blocked)
            {
                if (moving && hinge) hinge.Stop();
                moving = false;
                return;
            }
            if (kind == Kind.Unit && !moving && next != Progress)
            {
                PlayDoor(false);
                moving = true;
            }
            Progress = next;
            Pose(Progress, out var pos, out var rot);
            transform.SetPositionAndRotation(pos, rot);
            if (Progress == target)
            {
                if (moving) PlayDoor(true);
                moving = false;
                enabled = false;
            }
        }
    }
}
