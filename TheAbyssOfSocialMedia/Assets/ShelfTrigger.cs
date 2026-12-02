using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables; // Necesar pentru a verifica dacă obiectul mai e în mână

public class ShelfTrigger : MonoBehaviour
{
    [Header("Setări Coliziune")]
    [Tooltip("Tag-ul pe care l-ai pus pe obiectul Cartea din scenă.")]
    public string requiredTag = "Book";

    [Header("Legătura cu Task-ul")]
    [Tooltip("Trage aici obiectul care conține scriptul GameTask pentru acest raft.")]
    public GameTask bookTask;

    private void OnTriggerStay(Collider other)
    {
        // Dacă nu am setat task-ul în Inspector sau dacă este deja gata, ne oprim
        if (bookTask == null || bookTask.isCompleted) return;

        // Verificăm dacă obiectul intrat în trigger este cartea
        if (other.CompareTag(requiredTag))
        {
            // Căutăm componenta de Grab pe carte ca să vedem starea ei
            XRGrabInteractable grab = other.GetComponentInParent<XRGrabInteractable>();

            // Verificăm ca jucătorul să îi fi dat drumul din mână (!grab.isSelected)
            if (grab != null && !grab.isSelected)
            {
                // Spunem task-ului să se bifeze
                bookTask.CompleteTask();
            }
        }
    }
}