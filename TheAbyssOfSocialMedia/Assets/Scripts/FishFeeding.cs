using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
#if !FISH_XRI_2
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
#endif
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[DefaultExecutionOrder(150)]
[DisallowMultipleComponent]
public sealed class FishFeeding : MonoBehaviour
{
    [Header("VR")]
    [Tooltip("Assign the XR Grab Interactable on the parent object. Center its pivot on the bottle.")]
    public XRGrabInteractable grab;
    [Tooltip("Assign the bottle model under the XR Grab Interactable object.")]
    public Transform foodBottle;
    [Tooltip("Optional. Place an empty child object at the center of the bottle cap.")]
    public Transform nozzle;
    [Tooltip("Maximum distance in meters between the center of the bottle and the center of the water surface.")]
    [Min(.05f)] public float feedDistance = .38f;
    [Min(3f)] public float intervalSeconds = 120f;
    [Range(.6f,.95f)] public float floatHeight = .86f;
    [Range(.6f,.9f)] public float eatingHeight = .8f;
    public bool allowKeyboard = true;
    public Camera playerCamera;
    public bool showTimer = true;
    [Range(.1f,1.3f)] public float timerHeight = .47f;
    public Material grainMaterial;

    const float Duration = 2.65f;
    const float First = .53f;
    const float Gap = .096f;
    const float Fall = .8f;
    const int Count = 7;
    readonly Transform[] grains = new Transform[Count];
    readonly Vector3[] source = new Vector3[Count];
    Material ownedMaterial;
    TextMeshPro label;
    FishSwim motor;
    Vector3 originalPos, capLocal, rest, side;
    Quaternion originalRot, restRot;
    float remaining, elapsed = Duration, roll;
    int emitted;
    bool started, dead, served, interrupted;
    string lastText;
    Camera View => playerCamera ? playerCamera : Camera.main;
    float Interval => Mathf.Max(3,intervalSeconds);
    static float Width(Bounds b) => Mathf.Min(b.size.x,b.size.z);
    static Vector3 Rim(Bounds b) => new Vector3(b.center.x,b.max.y,b.center.z);
    static float Ease(float a,float b,float x) => Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,x));

    void Start()
    {
        motor = GetComponent<FishSwim>();
        if (!motor || !motor.water || motor.water.transform.IsChildOf(transform) ||
            !grab || !foodBottle || foodBottle == grab.transform ||
            !foodBottle.IsChildOf(grab.transform) || grab.transform.IsChildOf(transform) ||
            transform.IsChildOf(grab.transform))
        {
            Debug.LogError("Add FishFeeding and FishSwim to the fish. Assign the water renderer, the XR parent to Grab, and the child model to Food Bottle.", this);
            enabled=false;
            return;
        }
        originalPos=foodBottle.localPosition;
        originalRot=foodBottle.localRotation;
        if (nozzle && nozzle.IsChildOf(foodBottle))
            capLocal=foodBottle.InverseTransformPoint(nozzle.position);
        else
        {
            var parts=foodBottle.GetComponentsInChildren<MeshRenderer>();
            if (parts.Length==0)
            {
                Debug.LogError("Bottle model missing. Assign the FBX model to Food Bottle.",this);
                enabled=false;
                return;
            }
            Bounds box=parts[0].bounds;
            foreach(var part in parts) box.Encapsulate(part.bounds);
            capLocal=foodBottle.InverseTransformPoint(new Vector3(box.center.x,box.max.y,box.center.z));
        }
        remaining=Interval;
        CreateGrains();
        started=true;
        Register();
    }

    void Register()
    {
        grab.activated.AddListener(Activated);
        grab.selectExited.AddListener(Released);
    }
    void OnEnable() { if (started && grab) Register(); }
    void Activated(ActivateEventArgs args) { Feed(); }
    void Released(SelectExitEventArgs args)
    {
        if (elapsed < Duration) CancelPour();
    }

    bool Held()
    {
        if (!grab || !grab.isActiveAndEnabled) return false;
        foreach (var hand in grab.interactorsSelecting)
            if (!(hand is XRSocketInteractor)) return true;
        return false;
    }

    bool InRange(Bounds b)
    {
        Vector3 d=grab.transform.position-Rim(b);
        return d.sqrMagnitude<=feedDistance*feedDistance && d.y>=.01f;
    }

    public void Feed()
    {
        if (dead || !started || !isActiveAndEnabled || Time.timeScale<=0 || elapsed<Duration ||
            !motor || !motor.water || !Held()) return;
        Bounds b=motor.water.bounds;
        if (!InRange(b)) return;
        side=Vector3.ProjectOnPlane(grab.transform.position-Rim(b),Vector3.up);
        if (side.sqrMagnitude<.0001f) side=Vector3.right;
        side.Normalize();
        elapsed=0;
        emitted=0;
        served=false;
        interrupted=false;
    }

    void Update()
    {
        if (!motor || !motor.water || (!dead && (!foodBottle || !grab))) { enabled=false; return; }
        if (dead || Time.timeScale<=0) return;
        float dt=Time.deltaTime;
        elapsed=Mathf.Min(Duration,elapsed+dt);
        if (elapsed>=Duration || !served) remaining=Mathf.Max(0,remaining-dt);
        if (remaining<=0)
        {
            dead=true;
            interrupted=true;
            elapsed=Duration;
            served=false;
            emitted=0;
            RestoreBottle();
            foreach (var grain in grains) if (grain) grain.gameObject.SetActive(false);
            rest=transform.position-motor.water.bounds.center;
            restRot=transform.rotation;
            motor.enabled=false;
            return;
        }
#if ENABLE_INPUT_SYSTEM
        if (allowKeyboard && Keyboard.current!=null && Keyboard.current.eKey.wasPressedThisFrame) Feed();
#elif ENABLE_LEGACY_INPUT_MANAGER
        if (allowKeyboard && Input.GetKeyDown(KeyCode.E)) Feed();
#endif
    }

    void RestoreBottle()
    {
        if (!foodBottle) return;
        foodBottle.localPosition=originalPos;
        foodBottle.localRotation=originalRot;
    }
    void CancelPour()
    {
        interrupted=true;
        RestoreBottle();
        if (emitted==0) elapsed=Duration;
    }

    void AnimateJar(Bounds b)
    {
        RestoreBottle();
        if (elapsed>=Duration || interrupted) return;
        if (!Held() || !InRange(b)) { CancelPour(); return; }
        Vector3 pivot=grab.transform.position;
        Vector3 axis=foodBottle.TransformPoint(capLocal)-pivot;
        float amount=Ease(0,.5f,elapsed)*(1-Ease(1.24f,1.78f,elapsed));
        float shake=Mathf.Sin((elapsed-.5f)*24f)*Ease(.48f,.61f,elapsed)*(1-Ease(1.09f,1.23f,elapsed));
        float down=Mathf.Clamp((pivot.y-b.max.y-.008f)/Mathf.Max(.001f,axis.magnitude),0,.76f);
        down*=.87f+.13f*shake;
        Vector3 horizontal=Vector3.ProjectOnPlane(pivot-b.center,Vector3.up);
        Vector3 outwards=horizontal.sqrMagnitude>.0004f ? horizontal.normalized : side;
        Vector3 aim=-outwards*Mathf.Sqrt(1-down*down)-Vector3.up*down;
        if (axis.sqrMagnitude>.000001f && amount>0)
        {
            Quaternion turn=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(axis,aim),amount);
            foodBottle.SetPositionAndRotation(pivot+turn*(foodBottle.position-pivot),turn*foodBottle.rotation);
        }
        while (emitted<Count && elapsed>=First+Gap*emitted)
        {
            source[emitted]=foodBottle.TransformPoint(capLocal);
            emitted++;
        }
    }

    void LateUpdate()
    {
        if (!motor || !motor.water) return;
        if (dead)
        {
            FloatBellyUp(motor.water.bounds);
            DrawTimer(motor.water.bounds);
            return;
        }
        if (!grab || !foodBottle) return;
        Bounds b=motor.water.bounds;
        AnimateJar(b);
        if (emitted>0 && !served && elapsed>=First+.26f)
        {
            served=true;
            remaining=Interval;
        }
        Quaternion offset=Quaternion.Euler(0,motor.yawOffset,0);
        Vector3 nose=Quaternion.Inverse(offset)*Vector3.forward;
        if (served && elapsed<Duration)
        {
            float approach=Ease(.79f,1.37f,elapsed)*(1-Ease(1.84f,Duration,elapsed));
            Vector3 flat=Vector3.ProjectOnPlane(transform.rotation*nose,Vector3.up).normalized;
            if (flat.sqrMagnitude<.001f) flat=Vector3.forward;
            float bite=Mathf.Sin(elapsed*18f);
            Vector3 meal=b.center+Vector3.up*((eatingHeight-.5f+.012f*bite)*b.size.y)-flat*Width(b)*.105f;
            Quaternion look=Quaternion.LookRotation(flat+Vector3.up*(.3f+.08f*bite))*offset;
            transform.SetPositionAndRotation(Vector3.Lerp(transform.position,meal,approach),
                Quaternion.Slerp(transform.rotation,look,approach));
        }
        DrawFood(b,transform.position+transform.rotation*nose*(Width(b)*.105f));
        DrawTimer(b);
    }

    void FloatBellyUp(Bounds b)
    {
        if (motor.enabled) motor.enabled=false;
        roll=Mathf.MoveTowards(roll,1f,Time.deltaTime/1.35f);
        float t=Mathf.SmoothStep(0f,1f,roll);
        Quaternion offset=Quaternion.Euler(0,motor.yawOffset,0);
        Vector3 nose=Quaternion.Inverse(offset)*Vector3.forward;
        Vector3 flat=Vector3.ProjectOnPlane(restRot*nose,Vector3.up);
        if (flat.sqrMagnitude<.0001f) flat=Vector3.forward;
        Quaternion upright=Quaternion.LookRotation(flat)*offset;
        Vector3 top=b.center+Vector3.up*(b.size.y*(floatHeight-.5f));
        transform.SetPositionAndRotation(Vector3.Lerp(b.center+rest,top,t),
            Quaternion.Slerp(restRot,upright,t)*Quaternion.AngleAxis(180*t,nose));
    }

    void CreateGrains()
    {
        if (!grainMaterial)
        {
            Shader shader=Shader.Find("Universal Render Pipeline/Lit");
            if (!shader) shader=Shader.Find("Standard");
            if (shader) ownedMaterial=new Material(shader){color=new Color(1f,.39f,.055f)};
        }
        for(int i=0;i<Count;i++)
        {
            var obj=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            obj.name="Fish food grain";
            Collider col=obj.GetComponent<Collider>();
            if (col) { col.enabled=false; Destroy(col); }
            Renderer r=obj.GetComponent<Renderer>();
            if (grainMaterial || ownedMaterial) r.sharedMaterial=grainMaterial ? grainMaterial : ownedMaterial;
            r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            grains[i]=obj.transform;
            obj.SetActive(false);
        }
    }

    void DrawFood(Bounds b,Vector3 mouth)
    {
        float w=Width(b);
        for(int i=0;i<Count;i++)
        {
            float age=elapsed-First-i*Gap;
            bool live=i<emitted && age>=0 && age<Fall;
            Transform g=grains[i];
            if (g.gameObject.activeSelf!=live) g.gameObject.SetActive(live);
            if (!live) continue;
            float t=Mathf.Clamp01(age/.26f);
            Vector3 hit=Rim(b)+new Vector3(Mathf.Cos(i*2.4f),0,Mathf.Sin(i*2.4f))*(w*.055f);
            Vector3 p=Vector3.Lerp(source[i],hit,t);
            p.y=Mathf.Lerp(source[i].y,hit.y,t*t);
            g.position=Vector3.Lerp(p,mouth,Ease(.26f,Fall,age));
            g.localScale=Vector3.one*w*.018f*(1-Ease(.69f,Fall,age));
        }
    }

    void DrawTimer(Bounds b)
    {
        Camera c=View;
        if (!showTimer || !c || (c.transform.position-b.center).sqrMagnitude>16f)
        {
            if (label) label.gameObject.SetActive(false);
            return;
        }
        if (!label)
        {
            label=new GameObject("Aquarium timer").AddComponent<TextMeshPro>();
            label.alignment=TextAlignmentOptions.Center;
            label.fontSize=5;
            label.rectTransform.sizeDelta=new Vector2(24,3);
            label.outlineWidth=.22f;
            label.outlineColor=Color.black;
        }
        label.gameObject.SetActive(true);
        label.transform.localScale=Vector3.one*(Width(b)*.069f);
        label.transform.SetPositionAndRotation(Rim(b)+Vector3.up*(Width(b)*timerHeight),c.transform.rotation);
        int sec=Mathf.CeilToInt(remaining);
        string hint=dead ? "" : elapsed<Duration ? (served ? "Enjoy your meal!" : "Pouring...") :
            !Held() ? "Pick up the bottle" : !InRange(b) ? "Hold the bottle over the water" : "Press the trigger or E to feed";
        string text=dead ? "The fish has died" : $"{sec/60:00}:{sec%60:00}"+"\n<size=70%>"+hint+"</size>";
        if (text==lastText) return;
        lastText=text;
        label.color=dead || remaining<=10 ? new Color(1,.55f,.19f) : Color.white;
        label.text=text;
    }

    void OnDisable()
    {
        if (!started) return;
        if (grab)
        {
            grab.activated.RemoveListener(Activated);
            grab.selectExited.RemoveListener(Released);
        }
        RestoreBottle();
        elapsed=Duration;
        emitted=0;
        if (label) label.gameObject.SetActive(false);
        foreach (var g in grains) if (g) g.gameObject.SetActive(false);
    }
    void OnDestroy()
    {
        if (label) Destroy(label.gameObject);
        foreach(var g in grains) if (g) Destroy(g.gameObject);
        if (ownedMaterial) Destroy(ownedMaterial);
    }
}
