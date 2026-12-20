using System.Collections.Generic;
using MirimAPT.World;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
[DisallowMultipleComponent]
public sealed class ShiftEscort : MonoBehaviour
{
    const float TalkRange = 2f;
    const float GuideSpeed = 1.6f * 1.15f;
    enum Motion { Hidden, ApproachingOffice, Greeting, Guiding, AtDelivery, Recycling, Parking, Door, Entering, Inside, Revealed }
    readonly List<Vector3> route = new List<Vector3>();
    readonly List<Vector3> delivery = new List<Vector3>();
    int waypoint, recycling, parking;
    bool enteredRoom, revealPending;
    Bounds roomInterior;
    ShiftClues clues;
    Mirim.World.Patrol patrol;
    Light roomLight;
    Quaternion closedRotation;
    public bool ReadyInside => PlayerInside && (motion==Motion.Inside || motion==Motion.Entering && roomInterior.Contains(actor.position));
    public bool OnCarRoute => mission==Mission.CarKey && waypoint>recycling+1;
    public bool NearGarage => OnCarRoute && actor.position.y<=route[parking].y+.6f;
    public bool ManWalking => motion==Motion.Guiding && !waiting && speed>.1f;
    public bool GuardStopped => Vector3.ProjectOnPlane(player.velocity,Vector3.up).sqrMagnitude<.01f;
    public bool FlashlightOn => patrol && patrol.FlashlightOn;
    public bool CanInspectKey => clues && clues.CanInspectKey;
    public void InspectKey() => clues.InspectKey();
    public bool AimingAtMan(Transform eye) => AimingAt(eye,secondResident.GetComponent<CharacterController>());
    public bool Retreating(Vector3 origin)
    {
        var outward=Vector3.ProjectOnPlane(route[route.Count-1]-inside,Vector3.up).normalized;
        return Vector3.Dot(transform.position-origin,outward)>.3f ||
            (patrol && Vector3.Dot(patrol.MoveIntent,outward)>.35f);
    }
    public void LookAtGuard() => Face(transform.position,360);

    public void CloseRoom()
    {
        if(door) door.rotation=closedRotation;
        clues.PlayLatch();
        if(roomLight) StartCoroutine(FlickerRoom());
    }

    System.Collections.IEnumerator FlickerRoom()
    {
        float initial=roomLight.intensity;
        for(int i=0;i<2;i++)
        {
            roomLight.intensity=initial*.08f;
            yield return new WaitForSecondsRealtime(.12f);
            roomLight.intensity=initial;
            yield return new WaitForSecondsRealtime(.2f);
        }
    }
    public bool InParking => motion == Motion.Parking;
    public bool PlayerInside => roomInterior.Contains(transform.position);
    Transform actor, mount, door;
    GameObject dummy, monsterDummy, model;
    CharacterController player, body;
    Transform secondResident;
    CharacterController grandmotherBody;
    public ResidentRoutine Grandmother { get; private set; }
    public bool AtReception => motion == Motion.Greeting &&
        (mission == Mission.Resident || (mission == Mission.Parcel && Grandmother.AtReception));
    public bool AimingAtReception(Transform eye) => AtReception && AimingAt(eye, body);
    public bool AtSecondResident => mission == Mission.Resident && motion == Motion.Greeting && NearPlayer(TalkRange);

    public bool AimingAtGrandmother(Transform eye)
    {
        if (!Grandmother || !Grandmother.CanTalk) return false;
        return AimingAt(eye,grandmotherBody);
    }

    public bool GuideIsGrandmother => mission == Mission.Parcel;
    public bool AimingAtGuide(Transform eye) =>
        (motion == Motion.Guiding || motion == Motion.AtDelivery || motion == Motion.Recycling ||
         motion == Motion.Door || motion == Motion.Entering) && AimingAt(eye,body);

    public bool AimingAtParkingResident(Transform eye) => InParking && AimingAt(eye,body);

    bool AimingAt(Transform eye, CharacterController target)
    {
        if(!target || !target.enabled || !target.gameObject.activeInHierarchy) return false;
        var bounds=target.bounds;
        // Allow aiming at the visible head or shoulders beyond the narrow movement capsule.
        bounds.Expand(new Vector3(.4f,.45f,.4f));
        var ray=new Ray(eye.position,eye.forward);
        if(!bounds.IntersectRay(ray,out float distance) || distance>2.8f) return false;
        var point=target.bounds.ClosestPoint(ray.GetPoint(distance+.08f));
        return !Physics.Linecast(eye.position,point,out var hit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
            || hit.collider.transform.IsChildOf(target.transform) || hit.collider==player;
    }
    Animator animator;
    EscortModels models;
    Vector3 inside;
    Mission mission;
    Motion motion;
    bool waiting, locked, ownsActor;
    float vertical, speed;
    public bool WaitingForPlayer => waiting;
    public bool AtDelivery => motion == Motion.AtDelivery && mission == Mission.Parcel;
    public bool AtDoor => motion == Motion.Door;
    public bool PlayerAtDoor => AtDoor && NearPlayer(3.2f);
    public bool ResidentNearby => motion == Motion.Recycling && NearPlayer(3.1f);

    void Awake()
    {
        player = GetComponent<CharacterController>();
        patrol = GetComponent<Mirim.World.Patrol>();
        var layout = GetComponentInParent<DummyDemoLayout>();
        Vector3 start;
        if (layout)
        {
            var root = layout.transform;
            actor = root.Find("Resident");
            actor.GetComponent<CapsuleCollider>().enabled = false;
            start = root.TransformPoint(new Vector3(0,0,4.6f));
            var marks = root.Find("Markers/RoundTrip");
            delivery.Add(marks.GetChild(0).position);
            delivery.Add(marks.GetChild(1).position);
            delivery.Add(root.TransformPoint(new Vector3(.3f,0,2.7f)));
            for (int i=0; i<=6; i++) route.Add(marks.GetChild(i).position);
            route.Add(root.TransformPoint(new Vector3(2.6f,-3,3.8f)));
            route.Add(root.TransformPoint(new Vector3(4.6f,-3,3.8f)));
            route.Add(root.TransformPoint(new Vector3(4.6f,-3,-1.65f)));
            recycling = route.Count-1;
            route.Add(root.TransformPoint(new Vector3(5,-3,2)));
            route.Add(root.TransformPoint(new Vector3(6,-3,2.4f)));
            parking = route.Count-1;
            for (int i=7; i<=9; i++) route.Add(marks.GetChild(i).position);
            door = root.Find("MachineRoom/MachineDoor");
            inside = root.Find("Markers/MachineRoomInside").position;
            roomInterior = new Bounds(inside,new Vector3(3.2f,1.5f,3.5f));
            monsterDummy = Instantiate(root.Find("GhostRevealed/DummyVisual").gameObject, actor, false);
            monsterDummy.SetActive(false);
        }
        else
        {
            actor = new GameObject("Shift resident").transform;
            SceneManager.MoveGameObjectToScene(actor.gameObject, gameObject.scene);
            ownsActor = true;
            var capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            capsule.name = "DummyVisual";
            capsule.transform.SetParent(actor,false);
            capsule.transform.localPosition = Vector3.up*.85f;
            capsule.transform.localScale = new Vector3(.44f,.85f,.44f);
            capsule.GetComponent<Collider>().enabled = false;
            Destroy(capsule.GetComponent<Collider>());
            new GameObject("ArtMount").transform.SetParent(actor,false);
            // Between the streetlamp and the guard office entrance.
            start = new Vector3(-6.95f,0,-16.65f);
            delivery.AddRange(new[] {
                new Vector3(-6.5f,0,-18.8f), new Vector3(-6.5f,0,14.5f),
                new Vector3(0,0,14.5f), new Vector3(0,0,16),
                new Vector3(0,.8f,18.5f), new Vector3(0,.8f,19.85f),
                new Vector3(-10.8f,.8f,19.85f)
            });
            route.Add(new Vector3(-6.5f,0,-18.8f));
            route.Add(new Vector3(4.7f,0,-18.8f));
            route.Add(new Vector3(4.7f,0,-20.25f));
            recycling = route.Count-1;
            route.AddRange(new[] {
                new Vector3(4.7f,0,-18.8f), new Vector3(7.5f,0,-18.8f), new Vector3(7.5f,0,-14),
                new Vector3(11.96f,0,-14), new Vector3(11.96f,-1.9f,-21.05f),
                new Vector3(13.64f,-1.9f,-21.05f), new Vector3(13.64f,-3.8f,-14.5f),
                new Vector3(12.4f,-3.8f,-14.5f), new Vector3(12.4f,-3.8f,-15.6f),
                new Vector3(8.2f,-3.8f,-15.6f), new Vector3(1,-3.8f,-15.85f)
            });
            parking = route.Count-2;
            inside = new Vector3(1,-3.8f,-19.95f);
            roomInterior = new Bounds(inside,new Vector3(6,1.5f,5.1f));
            door = GameObject.Find("B1-Garage_Leaf기계실_Blue")?.transform;
        }
        if(door) closedRotation=door.rotation;
        float nearest=float.PositiveInfinity;
        foreach(var lamp in FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            float gap=(lamp.transform.position-inside).sqrMagnitude;
            if(lamp.type!=LightType.Point || lamp.gameObject.scene!=gameObject.scene || gap>=nearest) continue;
            roomLight=lamp;
            nearest=gap;
        }
        mount = actor.Find("ArtMount");
        dummy = actor.Find("DummyVisual").gameObject;
        actor.position = start;
        actor.gameObject.SetActive(true);
        actor.gameObject.layer = 2;
        body = actor.gameObject.AddComponent<CharacterController>();
        body.height = 1.7f;
        body.radius = .27f;
        body.center = Vector3.up*.85f;
        body.skinWidth = .022f;
        body.stepOffset = .24f;
        if (!layout) body.stepOffset = .33f;
        body.minMoveDistance = 0;
        Physics.IgnoreCollision(player,body);
        models = Resources.Load<EscortModels>("ShiftEscortModels");
        secondResident = Instantiate(actor, actor.parent);
        secondResident.name = "Car key resident";
        secondResident.position = layout ? layout.transform.TransformPoint(new Vector3(0,0,7)) : new Vector3(-1.5f,0,-18.8f);
        var secondBody = secondResident.GetComponent<CharacterController>();
        Physics.IgnoreCollision(player,secondBody);
        Physics.IgnoreCollision(body,secondBody);
        if (models && models.disguised)
        {
            Instantiate(models.disguised,secondResident.Find("ArtMount"),false);
            secondResident.Find("DummyVisual").gameObject.SetActive(false);
        }
        mission = Mission.Parcel;
        motion = Motion.Greeting;
        SetVisual(false);
        Face(transform.position,360f);
        grandmotherBody = body;
        Grandmother = actor.gameObject.AddComponent<ResidentRoutine>();
        Grandmother.Initialize(Resources.Load<ResidentRoutineSettings>(layout ? "GrandmotherDummy" : "GrandmotherV4"),
            transform,route[0],layout ? layout.transform.rotation : Quaternion.identity);
        clues = gameObject.AddComponent<ShiftClues>();
        clues.Initialize(layout,Grandmother.transform,secondResident,models ? models.carKey : null);
    }

    void SetVisual(bool revealed)
    {
        if (model) { model.SetActive(false); Destroy(model); }
        var prefab = models ? models.Get(mission,revealed) : null;
        model = prefab ? Instantiate(prefab,mount,false) : null;
        animator = model ? model.GetComponentInChildren<Animator>() : null;
        if (animator) animator.applyRootMotion = false;
        dummy.SetActive(!model && (!revealed || !monsterDummy));
        if (monsterDummy) monsterDummy.SetActive(!model && revealed);
        else if (!model && revealed) dummy.transform.localScale = new Vector3(.6f,1.12f,.45f);
    }

    void OnEnable()
    {
        GameSignals.OnCue += OnCue;
        GameSignals.OnInputLock += Lock;
    }
    void OnDisable()
    {
        GameSignals.OnCue -= OnCue;
        GameSignals.OnInputLock -= Lock;
    }
    void OnDestroy()
    {
        if (ownsActor && grandmotherBody) Destroy(grandmotherBody.gameObject);
        if (secondResident) Destroy(secondResident.gameObject);
    }
    void Lock(bool value) => locked = value;

    void OnCue(Cue cue, Mission target)
    {
        if (target == Mission.Parcel)
        {
            if (cue == Cue.Spawn) Grandmother.AcceptRequest();
            if (cue == Cue.Follow && mission == target && motion == Motion.Greeting && Grandmother.AtReception)
            {
                waypoint = 0;
                motion = Motion.Guiding;
            }
            if (cue == Cue.Dismiss && AtDelivery)
            {
                motion = Motion.Greeting;
                Grandmother.ReturnHome(delivery);
            }
            return;
        }
        if (cue == Cue.Spawn && mission != target)
        {
            actor = secondResident;
            body = actor.GetComponent<CharacterController>();
            Physics.IgnoreCollision(player,body);
            Physics.IgnoreCollision(grandmotherBody,body);
            mount = actor.Find("ArtMount");
            dummy = actor.Find("DummyVisual").gameObject;
            monsterDummy = actor.Find("DummyVisual(Clone)")?.gameObject;
            model = mount.childCount>0 ? mount.GetChild(0).gameObject : null;
            animator = model ? model.GetComponentInChildren<Animator>() : null;
            mission = target;
            waypoint = target == Mission.CarKey ? recycling+1 : 0;
            waiting = false;
            vertical = speed = 0;
            motion = target == Mission.Resident ? Motion.ApproachingOffice : Motion.Greeting;
        }
        if (mission != target) return;
        switch (cue)
        {
            case Cue.Follow:
            case Cue.LeadToDoor:
                if (motion == Motion.Greeting || motion == Motion.Parking) motion = Motion.Guiding;
                break;
            case Cue.OpenDoor:
                if (motion != Motion.Door) break;
                if (door) door.rotation = Quaternion.AngleAxis(90,Vector3.up)*door.rotation;
                motion = Motion.Entering;
                break;
            case Cue.Reveal:
                if (motion == Motion.Entering && ReadyInside) motion=Motion.Inside;
                if (motion == Motion.Entering) { revealPending = true; break; }
                if (motion != Motion.Inside) break;
                motion = Motion.Revealed;
                Face(transform.position,360);
                GetComponent<NightShift>().BeginScare(actor,mount,RevealMonster);
                break;
            case Cue.Exorcised:
            case Cue.Dismiss:
            case Cue.Death:
            case Cue.Stop:
                waiting = false;
                speed = 0;
                motion = Motion.Hidden;
                actor.gameObject.SetActive(false);
                break;
        }
    }

    Animator RevealMonster()
    {
        SetVisual(true);
        clues.HideGhostShadows(actor);
        return animator;
    }

    bool NearPlayer(float radius)
    {
        if (Vector3.Distance(transform.position,actor.position)>radius) return false;
        return !Physics.Linecast(actor.position+Vector3.up,transform.position+Vector3.up,
            out var hit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) || hit.collider == player;
    }

    void LateUpdate()
    {
        if (motion == Motion.Hidden) return;
        if (mission == Mission.Parcel && !Grandmother.AtReception) return;
        float dt = Time.deltaTime;
        if (!enteredRoom && !locked && (motion == Motion.Entering || motion == Motion.Inside) && PlayerInside)
        {
            enteredRoom = true;
            GameSignals.Send(ActionId.EnterMachineRoom);
        }
        if (motion == Motion.Inside && revealPending && PlayerInside && !locked)
        {
            revealPending = false;
            OnCue(Cue.Reveal,Mission.CarKey);
        }
        if (motion == Motion.Revealed) return;
        bool escorting = motion == Motion.Guiding || motion == Motion.Entering;
        bool moving = escorting || motion == Motion.ApproachingOffice;
        if (escorting && !locked)
        {
            float gap = Vector3.Distance(actor.position,transform.position);
            waiting = waiting ? !NearPlayer(3.1f) : gap >= 5f;
        }
        if (!moving || locked || waiting)
        {
            speed = 0;
            Face(transform.position,250f*dt);
        }
        else
        {
            var path = mission == Mission.Parcel ? delivery : route;
            Vector3 goal = motion == Motion.Entering ? inside : path[waypoint];
            var delta = Vector3.ProjectOnPlane(goal-actor.position,Vector3.up);
            speed = Mathf.MoveTowards(speed,GuideSpeed,4f*dt);
            Face(goal,260f*dt);
            var step = Vector3.ClampMagnitude(delta,speed*dt);
            vertical = (body.isGrounded ? -2f : vertical) + Physics.gravity.y*dt;
            body.Move(step+Vector3.up*(vertical*dt));
            if (delta.sqrMagnitude<.12f*.12f && Mathf.Abs(goal.y-actor.position.y)<.55f)
            {
                if (motion == Motion.ApproachingOffice) motion = Motion.Greeting;
                else if (motion == Motion.Entering) motion = Motion.Inside;
                else if (++waypoint == path.Count)
                {
                    motion = mission == Mission.Parcel ? Motion.AtDelivery : Motion.Door;
                    if (motion == Motion.Door) GameSignals.Send(ActionId.AtMachineDoor);
                }
                else if (mission == Mission.Resident && waypoint == recycling+1) motion = Motion.Recycling;
                else if (mission == Mission.CarKey && waypoint == parking+1) motion = Motion.Parking;
            }
        }
        if (animator) animator.SetFloat("Speed",speed>0 ? Mathf.Clamp01(Vector3.ProjectOnPlane(body.velocity,Vector3.up).magnitude/GuideSpeed) : 0,.12f,dt);
    }

    void Face(Vector3 point,float degrees)
    {
        var direction = Vector3.ProjectOnPlane(point-actor.position,Vector3.up);
        if (direction.sqrMagnitude>.0001f)
            actor.rotation = Quaternion.RotateTowards(actor.rotation,Quaternion.LookRotation(direction),degrees);
    }
}
