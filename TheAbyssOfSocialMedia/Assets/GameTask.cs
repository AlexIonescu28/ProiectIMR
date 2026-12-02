using UnityEngine;
using UnityEngine.UI;       // Necesar pentru componenta Toggle
using UnityEngine.Events;   // Necesar pentru UnityEvent

public class GameTask : MonoBehaviour
{
   
    public Toggle boardToggle;

    
    public bool isCompleted = false;

     private void Start()
    {
        
        if (boardToggle != null)
        {
            boardToggle.isOn = false;

            
            boardToggle.interactable = false;
        }
    }

    
    public void CompleteTask()
    {
        
        if (isCompleted) return;

        isCompleted = true;

       
        if (boardToggle != null)
        {
            boardToggle.isOn = true;
        }

        
        
        // Anunțăm TaskManager-ul că am terminat
        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.RegisterTaskCompletion(this);
        }
        else
        {
            Debug.LogWarning("Nu am găsit TaskManager în scenă! Task-ul s-a bifat pe tablă, dar progresul global nu a fost înregistrat.");
        }
    }
}