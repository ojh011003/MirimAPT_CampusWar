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
    MeshRenderer keyRenderer;
    MaterialPropertyBlock keyHighlight;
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

    public void Initialize(DummyDemoLayout layout, Transform normal, Transform ghost, GameObject keyPrefab)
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
            keyPosition = oldKey.position - Vector3.up*.035f;
            oldKey.gameObject.SetActive(false);
        }
        else
        {
            // Near the exposed sill of the sedan at (6.70, -3.80, -12.40).
            keyPosition = new Vector3(7.60f,-3.80f,-12.40f);
            matArea = new Bounds(new Vector3(-6.5f,.75f,-15.8f),new Vector3(2.2f,2,1.8f));
            dimArea = new Bounds(new Vector3(-6.5f,.75f,-14.2f),new Vector3(2.6f,2,2.8f));
            var rubber = Cube("Rubber mat",new Vector3(-6.5f,.015f,-15.8f),new Vector3(2.2f,.024f,1.8f),new Color(.14f,.15f,.16f));
            rubber.GetComponent<Collider>().enabled = false;
        }
        if (keyPrefab) CreateKey(keyPrefab,keyPosition);
        else Debug.LogError("Missing car key in ShiftEscortModels",this);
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

    void CreateKey(GameObject prefab, Vector3 floor)
    {
        var anchor = new GameObject("Car key").transform;
        anchor.SetParent(objects,false);
        anchor.position = floor;
        // Preserve the FBX rotation and align the off-centre remote pivot to the floor.
        var model = Instantiate(prefab,anchor,false);
        keyRenderer = model.GetComponentInChildren<MeshRenderer>();
        var bounds = keyRenderer.bounds;
        model.transform.position += floor - new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
        anchor.rotation = Quaternion.Euler(0,65,0);

        // Keep the thin blade and the gap in the ring easy to aim at.
        var target = anchor.gameObject.AddComponent<BoxCollider>();
        target.size = new Vector3(bounds.size.x,.045f,.10f);
        target.center = Vector3.up*(target.size.y*.5f);
        key = target;
        keyHighlight = new MaterialPropertyBlock();
        keyHighlight.SetColor("_EmissionColor",new Color(1.65f,1.25f,.58f));
        anchor.gameObject.SetActive(false);
    }

    void FocusKey(bool focused)
    {
        if(keyFocused==focused) return;
        keyFocused=focused;
        if(keyRenderer) keyRenderer.SetPropertyBlock(focused ? keyHighlight : null);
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
