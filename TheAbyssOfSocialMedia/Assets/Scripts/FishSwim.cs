using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

[DisallowMultipleComponent]
public sealed class FishSwim : MonoBehaviour
{
    [Tooltip("Assign the water renderer from Sphere.001 under FishTank.")]
    public Renderer water;
    [Tooltip("Assign the swim clip from the FBX and enable Loop Time.")]
    public AnimationClip swim;
    [Tooltip("Approximate time in seconds for one lap.")]
    [Min(1f)] public float lapSeconds = 9f;
    [Tooltip("Fraction of the bowl radius. Reduce it if the fish touches the glass.")]
    [Range(.1f, .85f)] public float radius = .55f;
    [Tooltip("Relative height between the bottom of the bowl and the water surface.")]
    [Range(.3f, .75f)] public float height = .60f;
    [Range(0f, .15f)] public float bob = .08f;
    [Tooltip("Try 180 if the fish swims backward or 90 or -90 if it swims sideways.")]
    public float yawOffset;
    [Range(0f, 360f)] public float startAngle;
    public bool reverse;

    PlayableGraph graph;
    AnimationClipPlayable clip;
    float phase;

    void OnEnable()
    {
        if (!water)
        {
            Debug.LogWarning("Assign the water renderer from Sphere.001 to Water.", this);
            enabled = false;
            return;
        }
        phase = startAngle * Mathf.Deg2Rad;
        Animator animator = GetComponent<Animator>();
        if (swim && !animator) animator = gameObject.AddComponent<Animator>();
        if (animator) animator.applyRootMotion = false;
        if (!swim) return;
        if (swim.legacy)
        {
            Debug.LogWarning("Set the animation type to Generic in the Rig tab of fish.fbx.", this);
            return;
        }
        if (!swim.isLooping)
            Debug.LogWarning("Enable Loop Time for the swim clip in the Animation tab.", this);
        graph = PlayableGraph.Create("FishSwim");
        graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
        clip = AnimationClipPlayable.Create(graph, swim);
        AnimationPlayableOutput.Create(graph, "Swim", animator).SetSourcePlayable(clip);
        graph.Play();
    }

    Vector3 Point(float t, Bounds bounds)
    {
        float r = Mathf.Min(bounds.extents.x, bounds.extents.z) * radius
                  * (.84f + .16f * Mathf.Cos(2.3f * t));
        float y = height + bob * Mathf.Sin(1.7f * t);
        return bounds.center + new Vector3(r * Mathf.Cos(t),
            (y - .5f) * bounds.size.y, r * Mathf.Sin(t));
    }

    void LateUpdate()
    {
        if (!water) { enabled = false; return; }
        float direction = reverse ? -1f : 1f;
        float speed = 1f + .17f * Mathf.Sin(1.4f * phase);
        phase += direction * speed * Time.deltaTime * 2f * Mathf.PI / Mathf.Max(1f, lapSeconds);
        Bounds bounds = water.bounds;
        Vector3 tangent = Point(phase + .005f, bounds) - Point(phase - .005f, bounds);
        if (tangent.sqrMagnitude < 1e-14f) return;
        Quaternion facing = Quaternion.LookRotation(direction * tangent, Vector3.up);
        transform.SetPositionAndRotation(Point(phase, bounds),
            facing * Quaternion.Euler(0f, yawOffset, 0f));
        if (graph.IsValid()) clip.SetSpeed(speed);
    }

    void OnDisable()
    {
        if (graph.IsValid()) graph.Destroy();
    }

    void OnDrawGizmosSelected()
    {
        if (!water) return;
        Bounds bounds = water.bounds;
        Gizmos.color = Color.cyan;
        float t = Application.isPlaying ? phase : startAngle * Mathf.Deg2Rad;
        Vector3 previous = Point(t, bounds);
        for (int i = 1; i <= 96; i++)
        {
            Vector3 next = Point(t + (reverse ? -1f : 1f) * i * Mathf.PI / 48f, bounds);
            Gizmos.DrawLine(previous, next);
            previous = next;
        }
    }
}
