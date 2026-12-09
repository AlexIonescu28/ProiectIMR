using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables; 
public class TreeOrnamentTask : MonoBehaviour
{
    [Header("Task")]
    public GameTask bradTask;            
    public int ornamentsNeeded = 5;
    public string ornamentTag = "Ornament";

    [Header("Optional")]
    public TMP_Text progressText;        
    private readonly HashSet<XRGrabInteractable> placed = new HashSet<XRGrabInteractable>();
    private bool done;
    private void Start()
    {
        UpdateProgress();
    }
    private void OnTriggerStay(Collider other)
    {
        if (done || !other.CompareTag(ornamentTag)) return;
        var grab = other.GetComponentInParent<XRGrabInteractable>();
        if (grab == null || placed.Contains(grab)) return;
        if (grab.isSelected) return;
        placed.Add(grab);
        var rb = grab.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
        grab.enabled = false;
        UpdateProgress();
        if (placed.Count >= ornamentsNeeded)
        {
            done = true;
            if (bradTask != null) bradTask.CompleteTask();
            else Debug.LogWarning("TreeOrnamentTask: lipseste referinta catre GameTask (bradTask).");
        }
    }
    private void UpdateProgress()
    {
        if (progressText != null)
            progressText.text = $"{placed.Count}/{ornamentsNeeded}";
    }
}
