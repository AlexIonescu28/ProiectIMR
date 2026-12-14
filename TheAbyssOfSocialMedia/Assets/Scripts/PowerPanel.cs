using UnityEngine;
using UnityEngine.Events;
#if !FISH_XRI_2
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
#else
using UnityEngine.XR.Interaction.Toolkit;
#endif

[DisallowMultipleComponent]
public sealed class PowerPanel : MonoBehaviour
{
    [Header("Angles relative to the imported pose")]
    [Range(-120,120)] public float onAngle = 30f;
    [Range(-120,120)] public float offAngle = -30f;
    [Tooltip("Leave at zero to use the line from Switch_01 to Switch_05. Otherwise use a panel-local direction.")]
    public Vector3 axisOverride;
    [Min(1)] public float rotationSpeed = 220f;
    [Min(.005f)] public float liftDistance = .04f;
    [Header("Power failures in seconds")]
    [Min(1)] public float minDelay = 120f;
    [Min(1)] public float maxDelay = 300f;
    public Light[] roomLights = new Light[0];
    public AudioClip click;
    public AudioClip outageSound;
    public UnityEvent onPowerLost = new UnityEvent();
    public UnityEvent onPowerRestored = new UnityEvent();

    sealed class Lever
    {
        public Transform part, hand;
        public Quaternion original;
        public XRSimpleInteractable input;
        public float value, startHeight, startValue;
        public bool latched;
    }

    readonly Lever[] levers = new Lever[5];
    Light[] savedLights;
    bool[] wasOn;
    AudioSource audioOut;
    AudioClip generatedClick;
    float countdown;
    bool ready, outage, dropping;
    public bool HasPower => ready && !outage;

    void Awake()
    {
        Transform[] parts = GetComponentsInChildren<Transform>(true);
        for (int i=0;i<levers.Length;i++)
        {
            string key = $"Switch_{i+1:00}";
            Transform part = null;
            foreach (Transform item in parts)
            {
                if (item.name != key) continue;
                if (part != null) { Fail("Duplicate object: " + key); return; }
                part = item;
            }
            if (!part || part == transform || !part.gameObject.activeInHierarchy)
            { Fail("Missing or inactive child: " + key); return; }
            if (part.GetComponent<XRGrabInteractable>())
            { Fail("Remove XR Grab Interactable from " + key + ". The lever must stay attached."); return; }
            if (!part.GetComponentInChildren<Collider>() && !part.GetComponentInChildren<MeshFilter>())
            { Fail("Add a Box Collider to " + key); return; }
            levers[i] = new Lever {part=part, original=part.localRotation};
        }
        if (Axis().sqrMagnitude < .5f)
        { Fail("Set Axis Override. The imported pivots overlap."); return; }
        foreach (Lever s in levers)
        {
            if (!s.part.GetComponentInChildren<Collider>())
            {
                foreach (MeshFilter mesh in s.part.GetComponentsInChildren<MeshFilter>())
                {
                    if (!mesh.sharedMesh) continue;
                    BoxCollider box = mesh.gameObject.AddComponent<BoxCollider>();
                    box.center = mesh.sharedMesh.bounds.center;
                    box.size = mesh.sharedMesh.bounds.size;
                }
            }
            s.input = s.part.GetComponent<XRSimpleInteractable>();
            if (!s.input) s.input = s.part.gameObject.AddComponent<XRSimpleInteractable>();
            s.input.enabled = true;
        }
        audioOut = gameObject.AddComponent<AudioSource>();
        audioOut.playOnAwake=false;
        audioOut.spatialBlend=1;
        audioOut.minDistance=1;
        if (!click) generatedClick=MakeClick();
        ready=true;
    }

    void Fail(string message)
    {
        Debug.LogError("PowerPanel: "+message,this);
        enabled=false;
    }

    Vector3 Axis()
    {
        if (axisOverride.sqrMagnitude>.000001f)
            return transform.TransformDirection(axisOverride.normalized);
        return (levers[4].part.position-levers[0].part.position).normalized;
    }

    void Pose(Lever s,Vector3 axis)
    {
        Vector3 local=s.part.parent.InverseTransformDirection(axis);
        s.part.localRotation=Quaternion.AngleAxis(Mathf.Lerp(offAngle,onAngle,s.value),local)*s.original;
    }

    void Schedule()
    {
        float low=Mathf.Max(1f,Mathf.Min(minDelay,maxDelay));
        countdown=Random.Range(low,Mathf.Max(low,Mathf.Max(minDelay,maxDelay)));
    }

    void OnEnable()
    {
        if (!ready) return;
        Vector3 axis=Axis();
        foreach (Lever s in levers)
        {
            s.value=1;
            s.latched=true;
            s.hand=null;
            Pose(s,axis);
        }
        Schedule();
    }

    [ContextMenu("Test power failure")]
    public void Trip()
    {
        if (!Application.isPlaying || !ready || !isActiveAndEnabled || outage) return;
        outage=dropping=true;
        savedLights=roomLights==null ? new Light[0] : (Light[])roomLights.Clone();
        wasOn=new bool[savedLights.Length];
        for (int i=0;i<savedLights.Length;i++)
            if (savedLights[i]) wasOn[i]=savedLights[i].enabled;
        foreach (Light lamp in savedLights) if (lamp) lamp.enabled=false;
        foreach (Lever s in levers) { s.latched=false; s.hand=null; }
        Sound(outageSound ? outageSound : (click ? click : generatedClick));
        onPowerLost.Invoke();
    }

    void Restore()
    {
        if (!outage) return;
        outage=dropping=false;
        for (int i=0;i<savedLights.Length;i++)
            if (savedLights[i]) savedLights[i].enabled=wasOn[i];
        Schedule();
        onPowerRestored.Invoke();
    }

    void Update()
    {
        if (!ready || Time.deltaTime<=0) return;
        Vector3 axis=Axis();
        if (!outage)
        {
            foreach (Lever s in levers) Pose(s,axis);
            countdown-=Time.deltaTime;
            if (countdown<=0) Trip();
            return;
        }
        float step=Mathf.Max(1f,rotationSpeed)*Time.deltaTime/Mathf.Max(1f,Mathf.Abs(onAngle-offAngle));
        bool allDown=true, allUp=true;
        foreach (Lever s in levers)
        {
            if (dropping) s.value=Mathf.MoveTowards(s.value,0,step);
            else if (!s.latched) ReadHand(s,step);
            else s.value=Mathf.MoveTowards(s.value,1,step);
            Pose(s,axis);
            allDown &= s.value<=0f;
            allUp &= s.latched && s.value>=1f;
        }
        if (allDown) dropping=false;
        if (allUp) Restore();
    }

    void ReadHand(Lever s,float step)
    {
        Transform hand=null;
        foreach (var interactor in s.input.interactorsSelecting)
        {
            if (interactor is XRSocketInteractor) continue;
            hand=interactor.transform;
            break;
        }
        if (!hand)
        {
            s.hand=null;
            s.value=Mathf.MoveTowards(s.value,0,step);
            return;
        }
        if (s.hand!=hand)
        {
            s.hand=hand;
            s.startHeight=hand.position.y;
            s.startValue=s.value;
        }
        s.value=Mathf.Clamp01(s.startValue+(hand.position.y-s.startHeight)/Mathf.Max(.005f,liftDistance));
        if (s.value>=.9f)
        {
            s.latched=true;
            s.hand=null;
            Sound(click ? click : generatedClick);
        }
    }

    void Sound(AudioClip sound)
    {
        if (audioOut && sound) audioOut.PlayOneShot(sound,.7f);
    }

    static AudioClip MakeClick()
    {
        const int rate=44100;
        float[] samples=new float[rate/12];
        var random=new System.Random(11);
        for (int i=0;i<samples.Length;i++)
        {
            float t=(float)i/rate;
            float pulse=Mathf.Exp(-150*t)+(t>.015f ? .6f*Mathf.Exp(-100*(t-.015f)) : 0f);
            samples[i]=pulse*(.48f*((float)random.NextDouble()*2-1)+.34f*Mathf.Sin(5300*t));
        }
        AudioClip clip=AudioClip.Create("Breaker click",samples.Length,1,rate,false);
        clip.SetData(samples,0);
        return clip;
    }

    void OnDisable()
    {
        if (!ready) return;
        Restore();
    }

    void OnDestroy()
    {
        if (generatedClick) Destroy(generatedClick);
        if (audioOut) Destroy(audioOut);
    }
}
