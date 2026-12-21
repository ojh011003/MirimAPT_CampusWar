using UnityEngine;
using static UnityEngine.HumanBodyBones;
using static UnityEngine.Object;

// Stage only the art mounts. The player and resident collision capsules stay on the floor.
internal sealed class GuardDodge : System.IDisposable
{
    public const float Contact=1.44f;
    readonly Transform eye, stage, ghost, guard, paper;
    readonly Transform nearArm;
    readonly Light fill;
    readonly Animator rig;
    readonly Texture2D parchment;
    readonly Material talisman;
    readonly Vector3 guardStart;
    readonly Quaternion guardFacing;
    readonly Transform[] bones;
    readonly Quaternion[] rest;

    public GuardDodge(Transform eye,Transform actor,Transform mount,Light fill)
    {
        this.eye=eye;
        stage=actor;
        ghost=mount;
        // Cut to a consistent axis inside the room, even after a sideways approach.
        stage.rotation=actor.parent ? actor.parent.rotation : Quaternion.identity;
        foreach(var bone in ghost.GetComponentsInChildren<Transform>())
            if(bone.name=="RightUpperArm") nearArm=bone;
        this.fill=fill;
        guard=eye.GetComponentInParent<GuardAppearance>().transform.Find("Guard ArtMount");
        guardStart=guard.localPosition;
        guardFacing=guard.localRotation;
        rig=guard.GetComponentInChildren<Animator>();
        if(rig && rig.isHuman)
        {
            bones=rig.GetComponentsInChildren<Transform>();
            rest=System.Array.ConvertAll(bones,b=>b.localRotation);
            rig.enabled=false;
        }
        paper=GameObject.CreatePrimitive(PrimitiveType.Quad).transform;
        paper.name="Paper seal";
        var collider=paper.GetComponent<Collider>();
        collider.enabled=false;
        Destroy(collider);
        paper.localScale=new Vector3(.145f,.345f,1);
        parchment=PaintSeal();
        talisman=new Material(UnityEngine.UI.Graphic.defaultGraphicMaterial){mainTexture=parchment};
        paper.GetComponent<Renderer>().sharedMaterial=talisman;
    }

    static Texture2D PaintSeal()
    {
        var tex=new Texture2D(64,152,TextureFormat.RGBA32,false);
        var rng=new System.Random(138);
        for(int y=0;y<152;y++) for(int x=0;x<64;x++)
        {
            int d=Mathf.Abs(x-32);
            bool ink=(d==27 && y>4 && y<147) || ((y==5 || y==146) && d<=27)
                || (d<2 && y>14 && y<138) || (y>121 && Mathf.Abs(d-(138-y))<3)
                || (y>77 && y<119 && (y+2)%14<4 && d<19)
                || (y>36 && y<85 && Mathf.Abs(d-13*Mathf.Sin((y-36)*.15f))<3)
                || (y>12 && y<37 && (d==12 || y%11<3) && d<=12);
            tex.SetPixel(x,y,(ink ? new Color(.69f,.03f,.015f) : new Color(1,.79f,.27f))
                *Mathf.Lerp(.89f,1,(float)rng.NextDouble()));
        }
        tex.Apply(false,true);
        return tex;
    }

    Transform Bone(HumanBodyBones id)=>rig.GetBoneTransform(id);
    static float Ease(float from,float to,float t)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(from,to,t));

    // Turn a joint toward a world-space direction without assuming an FBX bone axis.
    void Aim(HumanBodyBones joint,HumanBodyBones child,Vector3 direction,float weight)
    {
        var bone=Bone(joint);
        var swing=Quaternion.FromToRotation(Bone(child).position-bone.position,direction);
        bone.rotation=Quaternion.Slerp(Quaternion.identity,swing,weight)*bone.rotation;
    }

    void Roll(float t,Vector3 seal)
    {
        for(int i=0;i<bones.Length;i++) bones[i].localRotation=rest[i];
        float travel=Ease(.02f,.95f,t);
        float curl=Ease(0,.22f,t)*(1-Ease(.69f,1.04f,t));
        float turn=Ease(.68f,1.1f,t);
        float strike=Ease(1.09f,Contact,t)*(1-Ease(1.56f,1.96f,t));
        var root=Vector3.Lerp(new Vector3(-.32f,0,1.99f),new Vector3(1.19f,0,.55f),travel);
        root.x+=.45f*curl;
        root.z+=.24f*curl;
        root.x-=.38f*strike;
        guard.SetPositionAndRotation(stage.TransformPoint(root),
            stage.rotation*Quaternion.AngleAxis(-360*Ease(.13f,.88f,t),Vector3.forward)
            *Quaternion.Euler(0,180+90*turn,0));
        Vector3 f=guard.forward,u=guard.up;
        Aim(Spine,Chest,u+f*1.7f,curl);
        Aim(Spine,Chest,u+f*.32f,strike);
        Aim(Neck,Head,f,curl);
        Aim(LeftUpperLeg,LeftLowerLeg,f+.35f*u,curl);
        Aim(RightUpperLeg,RightLowerLeg,f+.6f*u,curl);
        Aim(LeftLowerLeg,LeftFoot,-f-.65f*u,curl);
        Aim(RightLowerLeg,RightFoot,-f-.48f*u,curl);
        Aim(LeftUpperArm,LeftLowerArm,f-u,.9f);
        Aim(LeftLowerArm,LeftHand,f+u*.5f,.85f);
        Aim(RightUpperArm,RightLowerArm,f*.55f-u,1);
        Aim(RightLowerArm,RightHand,f+u*.65f,1);
        // Ground the rotating pose on the lowest joint instead of spinning around the feet.
        float low=float.MaxValue;
        foreach(var bone in bones) low=Mathf.Min(low,bone.position.y);
        guard.position+=Vector3.up*(stage.position.y-low+.035f+.085f*curl);
        Vector3 target=seal+stage.right*.04f+stage.forward*.045f-Vector3.up*.085f;
        Aim(RightUpperArm,RightLowerArm,target-Bone(RightUpperArm).position-Vector3.up*.14f,strike);
        Aim(RightLowerArm,RightHand,target-Bone(RightLowerArm).position,strike);
        Aim(RightHand,RightMiddleProximal,Vector3.up,strike);
        guard.position+=Vector3.ProjectOnPlane(target-Bone(RightHand).position,Vector3.up)*strike;
    }

    public void Pose(float t)
    {
        float push=Ease(.74f,1.39f,t);
        ghost.localPosition=Vector3.forward*(.56f*Ease(0,.61f,t));
        if(nearArm)
            nearArm.rotation=Quaternion.AngleAxis(68*Ease(.58f,1.16f,t),stage.right)*nearArm.rotation;
        var seal=stage.TransformPoint(.19f,1.49f,.75f);
        if(bones!=null) Roll(t,seal);
        var hand=bones!=null ? Bone(RightHand).position+Vector3.up*.085f : stage.TransformPoint(1,1,.8f);
        paper.gameObject.SetActive(t>.93f && t<2.21f);
        paper.position=Vector3.Lerp(hand,seal,Ease(1.32f,Contact,t));
        paper.rotation=stage.rotation*Quaternion.Euler(0,195,-7);
        var camera=Vector3.Lerp(new Vector3(2.52f,1.54f,2.19f),new Vector3(.92f,1.68f,1.96f),push);
        float dip=Ease(.09f,.35f,t)*(1-Ease(.6f,.93f,t));
        var focus=Vector3.Lerp(new Vector3(.32f,1.04f-.55f*dip,1),new Vector3(.48f,1.44f,.6f),push);
        eye.position=stage.TransformPoint(camera);
        eye.LookAt(stage.TransformPoint(focus));
        float flash=t<Contact ? 0 : Mathf.Exp(-7*(t-Contact));
        fill.transform.position=stage.TransformPoint(Vector3.Lerp(new Vector3(1.84f,1.65f,1.89f),new Vector3(.42f,1.68f,1.72f),push));
        fill.color=Color.Lerp(new Color(.68f,.81f,1),new Color(1,.43f,.14f),Ease(1.32f,Contact,t));
        fill.intensity=1.9f+2.5f*dip+8*flash;
    }

    public void Dispose()
    {
        if(guard) guard.SetLocalPositionAndRotation(guardStart,guardFacing);
        if(rig) rig.enabled=true;
        if(paper) Destroy(paper.gameObject);
        Destroy(talisman);
        Destroy(parchment);
    }
}
