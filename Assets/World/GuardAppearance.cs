using UnityEngine;

[DisallowMultipleComponent]
public sealed class GuardAppearance : MonoBehaviour
{
    static readonly int Speed = Animator.StringToHash("Speed");
    Animator animator;
    Vector3 previousPosition;

    void Awake()
    {
        // Keep the face and cap behind the eye, including when the camera pitches.
        var mount = new GameObject("Guard ArtMount").transform;
        mount.SetParent(transform, false);
        mount.localPosition = Vector3.back * .20f;
        var models = Resources.Load<EscortModels>("ShiftEscortModels");
        if (models && models.guard)
        {
            var guard = Instantiate(models.guard, mount, false);
            animator = guard.GetComponentInChildren<Animator>();
            if (animator) animator.applyRootMotion = false;
        }
        else
        {
            DummyPart(mount, "Torso", new Vector3(0,1.05f,0), new Vector3(.41f,.32f,.26f));
            DummyPart(mount, "Left leg", new Vector3(-.11f,.42f,0), new Vector3(.17f,.42f,.2f));
            DummyPart(mount, "Right leg", new Vector3(.11f,.42f,0), new Vector3(.17f,.42f,.2f));
        }
    }

    static void DummyPart(Transform mount, string name, Vector3 center, Vector3 scale)
    {
        var part = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        part.name = name;
        part.transform.SetParent(mount,false);
        part.transform.localPosition = center;
        part.transform.localScale = scale;
        var collider = part.GetComponent<Collider>();
        collider.enabled = false;
        Destroy(collider);
    }

    void OnEnable() => previousPosition = transform.position;

    void LateUpdate()
    {
        if (!animator || Time.deltaTime <= 0f) return;
        Vector3 step = transform.position - previousPosition;
        previousPosition = transform.position;
        step.y = 0;
        float stride = step.magnitude / Time.deltaTime;
        // An elevator relocation should not start a walking animation.
        animator.SetFloat(Speed, step.sqrMagnitude > 1f ? 0f : Mathf.Clamp01(stride / 2.8f), .1f, Time.deltaTime);
    }
}
