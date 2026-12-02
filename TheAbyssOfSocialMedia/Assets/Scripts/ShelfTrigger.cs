using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ShelfTrigger : MonoBehaviour
{
    
    public string requiredTag = "Book";

    
    public GameTask bookTask;

    private void OnTriggerStay(Collider other)
    {
       
        if (bookTask == null || bookTask.isCompleted) return;

        
        if (other.CompareTag(requiredTag))
        {
            
            XRGrabInteractable grab = other.GetComponentInParent<XRGrabInteractable>();

           
            if (grab != null && !grab.isSelected)
            {
                
                bookTask.CompleteTask();
            }
        }
    }
}