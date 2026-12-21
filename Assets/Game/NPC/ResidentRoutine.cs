using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class ResidentRoutine : MonoBehaviour
{
    enum Activity { Idle, Wander, Talk, Reception, Request, Returning }
    [SerializeField] ResidentRoutineSettings settings;
    [SerializeField] Activity activity;
    public bool IsRequestActive => activity == Activity.Reception || activity == Activity.Request;
    public bool AtReception => activity == Activity.Request;
    public bool CanTalk => activity == Activity.Idle || activity == Activity.Wander || activity == Activity.Returning;
    public bool Talking => activity == Activity.Talk;

    CharacterController body;
    Transform player;
    Animator animator;
    Vector3 origin, reception;
    Quaternion basis;
    Activity beforeTalk;
    int reached, target, direction = 1;
    readonly Queue<Vector3> home = new Queue<Vector3>();
    float idleLeft, fall, speed;
    string previousLine;

    public void Initialize(ResidentRoutineSettings data, Transform viewer, Vector3 desk, Quaternion areaRotation)
    {
        settings = data;
        body = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        player = viewer;
        origin = transform.position;
        basis = areaRotation;
        reception = desk;
        if (settings) transform.position = Point(0);
        Pause();
    }

    Vector3 Point(int i) => origin + basis * (i == 0 ? settings.IdlePoint : settings.WanderPoints[i-1]);
    int PointCount => settings && settings.WanderPoints != null ? settings.WanderPoints.Length : 0;
    void Pause()
    {
        activity = Activity.Idle;
        idleLeft = settings ? Random.Range(settings.IdleDurationMin,Mathf.Max(settings.IdleDurationMin,settings.IdleDurationMax)) : 3;
        Rest();
    }

    public string Talk()
    {
        if (!CanTalk || !settings || settings.DailyDialogues == null) return null;
        var candidates = new List<string>();
        string single = null;
        foreach (var line in settings.DailyDialogues)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            single = line;
            if (line != previousLine && !candidates.Contains(line)) candidates.Add(line);
        }
        if (single == null) return null;
        previousLine = candidates.Count == 0 ? single : candidates[Random.Range(0,candidates.Count)];
        beforeTalk = activity;
        activity = Activity.Talk;
        Rest();
        return previousLine;
    }

    public void EndTalk() { if (Talking) activity = beforeTalk; }

    public void AcceptRequest()
    {
        if (IsRequestActive) return;
        activity = Activity.Reception;
        home.Clear();
        if (settings)
            for (int i=Mathf.Min(reached,PointCount); i>=0; i--) home.Enqueue(Point(i));
        home.Enqueue(reception);
    }

    public void ReturnHome(List<Vector3> outbound)
    {
        home.Clear();
        for (int i=outbound.Count-2;i>=0;i--) home.Enqueue(outbound[i]);
        home.Enqueue(settings ? Point(0) : origin);
        activity = Activity.Returning;
    }

    void Update()
    {
        switch (activity)
        {
            case Activity.Idle:
                if (settings && settings.EnableWander && PointCount>0 && (idleLeft-=Time.deltaTime)<=0)
                {
                    reached=Mathf.Clamp(reached,0,PointCount);
                    if (reached==0) direction=1;
                    if (reached==PointCount) direction=-1;
                    target=reached+direction;
                    activity=Activity.Wander;
                }
                break;
            case Activity.Wander:
                if (!settings.EnableWander || target>PointCount) { Pause(); break; }
                if (Walk(Point(target))) { reached=target; Pause(); }
                break;
            case Activity.Talk:
                Turn(player.position-transform.position);
                break;
            case Activity.Reception:
            case Activity.Returning:
                if (!Walk(home.Peek())) break;
                home.Dequeue();
                if (home.Count!=0) break;
                Rest();
                if (activity==Activity.Reception) activity=Activity.Request;
                else { reached=0; Pause(); }
                break;
        }
    }

    void Rest()
    {
        speed=0;
        if (animator) animator.SetFloat("Speed",0);
    }

    void Turn(Vector3 direction)
    {
        direction.y=0;
        if (direction.sqrMagnitude>.0001f)
            transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(direction),220*Time.deltaTime);
    }

    bool Walk(Vector3 goal)
    {
        var delta=Vector3.ProjectOnPlane(goal-transform.position,Vector3.up);
        if (delta.magnitude<.10f && Mathf.Abs(goal.y-transform.position.y)<.55f) return true;
        Turn(delta);
        float targetSpeed = settings ? Mathf.Max(.1f,settings.MoveSpeed) : ResidentRoutineSettings.DefaultMoveSpeed;
        speed=Mathf.MoveTowards(speed,targetSpeed,3*Time.deltaTime);
        fall=(body.isGrounded ? -2f : fall)+Physics.gravity.y*Time.deltaTime;
        body.Move(Vector3.ClampMagnitude(delta,speed*Time.deltaTime)+Vector3.up*fall*Time.deltaTime);
        if (animator) animator.SetFloat("Speed",Mathf.Clamp01(Vector3.ProjectOnPlane(body.velocity,Vector3.up).magnitude),.12f,Time.deltaTime);
        return false;
    }
}
