using UnityEngine;
using UnityEngine.UI;       
using UnityEngine.Events;   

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

        
        
        
        if (TaskManager.Instance != null)
        {
            TaskManager.Instance.RegisterTaskCompletion(this);
        }
        else
        {
            Debug.LogWarning("Nu am gasit Task Manager-ul!");
        }
    }
}