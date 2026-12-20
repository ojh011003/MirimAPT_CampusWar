using MirimAPT.World;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public sealed class ShiftClues : MonoBehaviour
{
    const float StepLength = .68f;
    Transform resident, eye, objects;
    ShiftEscort escort;
    Collider key;
    Mesh keyMesh;
    Material keyMaterial;
    bool keyFocused;
    CharacterController normalBody,ghostBody;
    Bounds dimArea, matArea;
    Renderer[] cast;
    ShadowCastingMode[] originalCasting;
    SpriteRenderer contact;
    Texture2D shadowTexture;
    Sprite shadowSprite;
    AudioSource feet, effects;
    AudioClip footstep, chime, latch;
    Vector3 previous;
    float distance, gaze;
    bool lastDim, lastMat, zoneKnown, locked, searching, seen;

    public void Initialize(DummyDemoLayout layout, Transform normal, Transform ghost)
    {
        resident = normal;
        escort = GetComponent<ShiftEscort>();
        normalBody = normal.GetComponent<CharacterController>();
        ghostBody = ghost.GetComponent<CharacterController>();
        eye = GetComponentInChildren<Camera>().transform;
        previous = resident.position;
        objects = new GameObject("Night shift clues").transform;
        SceneManager.MoveGameObjectToScene(objects.gameObject,gameObject.scene);
        Vector3 keyPosition;
        if (layout)
        {
            var root = layout.transform;
            dimArea = root.Find("Corridor/DimZone").GetComponent<BoxCollider>().bounds;
            matArea = root.Find("Corridor/RubberMat").GetComponent<BoxCollider>().bounds;
            var oldKey = root.Find("Parking/CarKey");
            keyPosition = oldKey.position;
            oldKey.gameObject.SetActive(false);
        }
        else
        {
            // Near the exposed sill of the sedan at (6.70, -3.80, -12.40).
            keyPosition = new Vector3(7.60f,-3.75f,-12.40f);
            matArea = new Bounds(new Vector3(-6.5f,.75f,-15.8f),new Vector3(2.2f,2,1.8f));
            dimArea = new Bounds(new Vector3(-6.5f,.75f,-14.2f),new Vector3(2.6f,2,2.8f));
            var rubber = Cube("Rubber mat",new Vector3(-6.5f,.015f,-15.8f),new Vector3(2.2f,.024f,1.8f),new Color(.14f,.15f,.16f));
            rubber.GetComponent<Collider>().enabled = false;
        }
        key = CreateKey(keyPosition);
        key.gameObject.SetActive(false);
        cast = resident.GetComponentsInChildren<Renderer>(true);
        originalCasting = new ShadowCastingMode[cast.Length];
        for (int i=0;i<cast.Length;i++) originalCasting[i] = cast[i].shadowCastingMode;
        HideGhostShadows(ghost);
        CreateContactShadow();
        feet = resident.gameObject.AddComponent<AudioSource>();
        feet.playOnAwake=false;
        feet.spatialBlend=1;
        feet.minDistance=1.5f;
        feet.maxDistance=12;
        effects=objects.gameObject.AddComponent<AudioSource>();
        effects.playOnAwake=false;
        footstep=Synthesize("Soft shoe",.14f,88,.65f);
        feet.clip=footstep;
        chime=Synthesize("Key glint",.17f,880,.02f);
        latch=Synthesize("Door latch",.21f,190,.5f);
    }

    Collider CreateKey(Vector3 position)
    {
        var gem = new GameObject("Car key",typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));
        gem.transform.SetParent(objects,false);
        gem.transform.position=position;
        // Each face has its own vertices so its edge distances interpolate independently.
        var rim=new[] {Vector3.forward*.09f,Vector3.right*.09f,Vector3.back*.09f,Vector3.left*.09f};
        var vertices=new Vector3[24];
        var edges=new Color[24];
        var triangles=new int[24];
        for(int side=0;side<4;side++)
        {
            int first=side*6;
            var a=rim[side];
            var b=rim[(side+1)%4];
            vertices[first]=Vector3.up*.075f;
            vertices[first+1]=a;
            vertices[first+2]=b;
            vertices[first+3]=Vector3.down*.032f;
            vertices[first+4]=b;
            vertices[first+5]=a;
        }
        for(int i=0;i<vertices.Length;i++)
        {
            triangles[i]=i;
            edges[i]=(i%3) switch {0=>Color.red,1=>Color.green,_=>Color.blue};
        }
        keyMesh=new Mesh {name="Diamond key",vertices=vertices,triangles=triangles,colors=edges};
        keyMesh.RecalculateNormals();
        gem.GetComponent<MeshFilter>().sharedMesh=keyMesh;
        keyMaterial=new Material(Resources.Load<Shader>("CarKeyGlow"));
        gem.GetComponent<MeshRenderer>().sharedMaterial=keyMaterial;
        var collider=gem.GetComponent<MeshCollider>();
        collider.sharedMesh=keyMesh;
        collider.convex=true;
        return collider;
    }

    void FocusKey(bool focused)
    {
        if(keyFocused==focused) return;
        keyFocused=focused;
        keyMaterial.SetFloat("_Focused",focused?1f:0f);
    }

    GameObject Cube(string label,Vector3 position,Vector3 size,Color color)
    {
        var block=GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name=label;
        block.transform.SetParent(objects,false);
        block.transform.position=position;
        block.transform.localScale=size;
        var properties=new MaterialPropertyBlock();
        properties.SetColor("_BaseColor",color);
        properties.SetColor("_Color",color);
        block.GetComponent<Renderer>().SetPropertyBlock(properties);
        return block;
    }

    public void HideGhostShadows(Transform ghost)
    {
        foreach(var renderer in ghost.GetComponentsInChildren<Renderer>(true))
            renderer.shadowCastingMode=ShadowCastingMode.Off;
    }

    void CreateContactShadow()
    {
        const int size=32;
        shadowTexture=new Texture2D(size,size,TextureFormat.RGBA32,false);
        shadowTexture.wrapMode=TextureWrapMode.Clamp;
        var pixels=new Color[size*size];
        for(int y=0;y<size;y++)
            for(int x=0;x<size;x++)
            {
                float radius=new Vector2((x+.5f)/size*2-1,(y+.5f)/size*2-1).sqrMagnitude;
                pixels[y*size+x]=new Color(0,0,0,Mathf.Clamp01(1-radius));
            }
        shadowTexture.SetPixels(pixels);
        shadowTexture.Apply(false,true);
        shadowSprite=Sprite.Create(shadowTexture,new Rect(0,0,size,size),Vector2.one*.5f,size);
        contact=new GameObject("Resident contact shadow").AddComponent<SpriteRenderer>();
        contact.transform.SetParent(objects,false);
        contact.sprite=shadowSprite;
        contact.transform.localScale=new Vector3(.65f,.95f,1);
        contact.shadowCastingMode=ShadowCastingMode.Off;
    }

    // Short envelopes avoid clicks. A fixed seed keeps scene reloads reproducible.
    static AudioClip Synthesize(string label,float duration,float frequency,float noise)
    {
        const int rate=22050;
        var samples=new float[Mathf.CeilToInt(rate*duration)];
        var random=new System.Random(71);
        float filtered=0;
        for(int i=0;i<samples.Length;i++)
        {
            float t=(float)i/rate;
            float envelope=Mathf.Min(1,t/.008f)*Mathf.Pow(1-t/duration,3);
            filtered=Mathf.Lerp(filtered,(float)random.NextDouble()*2-1,.23f);
            samples[i]=envelope*((1-noise)*Mathf.Sin(2*Mathf.PI*frequency*t)+noise*filtered);
        }
        var clip=AudioClip.Create(label,samples.Length,1,rate,false);
        clip.SetData(samples,0);
        return clip;
    }

    void OnEnable()
    {
        GameSignals.OnCue+=CueChanged;
        GameSignals.OnInputLock+=Lock;
        GameSignals.OnZone+=Zone;
    }
    void OnDisable()
    {
        GameSignals.OnCue-=CueChanged;
        GameSignals.OnInputLock-=Lock;
        GameSignals.OnZone-=Zone;
        FocusKey(false);
        gaze=0;
    }
    void OnDestroy()
    {
        if(objects) Destroy(objects.gameObject);
        Destroy(keyMesh);
        Destroy(keyMaterial);
        if(feet) Destroy(feet);
        Destroy(shadowSprite);
        Destroy(shadowTexture);
        Destroy(footstep);
        Destroy(chime);
        Destroy(latch);
    }
    void Lock(bool value) { locked=value; gaze=0; FocusKey(false); }
    public void PlayLatch() => effects.PlayOneShot(latch,.45f);
    void CueChanged(Cue cue,Mission mission)
    {
        if(mission!=Mission.CarKey || !key) return;
        if(cue==Cue.Follow && !searching && !seen) { searching=true; key.gameObject.SetActive(true); }
        if(cue==Cue.OpenDoor) effects.PlayOneShot(latch,.45f);
        if(cue==Cue.OpenDoor) { searching=false; gaze=0; }
        if(cue==Cue.Stop || cue==Cue.Exorcised || cue==Cue.Death)
        {
            searching=false;
            gaze=0;
            key.gameObject.SetActive(false);
        }
    }

    void Zone(bool inDim,bool onMat)
    {
        if(!contact) return;
        for(int i=0;i<cast.Length;i++)
            if(cast[i]) cast[i].shadowCastingMode=inDim?ShadowCastingMode.Off:originalCasting[i];
        contact.color=new Color(1,1,1,inDim?.18f:.65f);
        feet.volume=onMat?.18f:.72f;
    }

    void LateUpdate()
    {
        if(!resident) return;
        var position=resident.position;
        if(!escort.isActiveAndEnabled) { FocusKey(false); gaze=0; distance=0; previous=position; return; }
        var probe=position+Vector3.up*.45f;
        bool inDim=dimArea.Contains(probe), onMat=matArea.Contains(probe);
        if(!zoneKnown || inDim!=lastDim || onMat!=lastMat)
        {
            zoneKnown=true;
            lastDim=inDim;
            lastMat=onMat;
            GameSignals.SetZone(inDim,onMat);
        }
        bool grounded=Physics.Raycast(position+Vector3.up*.18f,Vector3.down,out var floor,.62f,
            Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        contact.enabled=grounded && resident.gameObject.activeInHierarchy;
        if(contact.enabled)
            contact.transform.SetPositionAndRotation(floor.point+floor.normal*.018f,Quaternion.FromToRotation(Vector3.back,floor.normal));
        var step=Vector3.ProjectOnPlane(position-previous,Vector3.up).magnitude;
        previous=position;
        if(!grounded || step>1 || step<.0001f) distance=0;
        else if((distance+=step)>=StepLength)
        {
            distance-=StepLength;
            feet.Play();
        }
        if(!searching || locked) { FocusKey(false); return; }
        var ray=new Ray(eye.position,eye.forward);
        if(!Physics.Raycast(ray,out var hit,3,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) || hit.collider!=key ||
            normalBody.Raycast(ray,out _,hit.distance) || ghostBody.Raycast(ray,out _,hit.distance))
        { FocusKey(false); gaze=0; return; }
        FocusKey(true);
        gaze+=Time.deltaTime;
    }

    public bool CanInspectKey => searching && !locked && !seen && keyFocused && gaze>=1;

    public void InspectKey()
    {
        if(!CanInspectKey) return;
        var ray=new Ray(eye.position,eye.forward);
        if(!Physics.Raycast(ray,out var hit,3,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) || hit.collider!=key ||
            normalBody.Raycast(ray,out _,hit.distance) || ghostBody.Raycast(ray,out _,hit.distance)) return;
        seen=true;
        effects.PlayOneShot(chime,.35f);
        GameSignals.Send(ActionId.KeySeen);
    }
}
