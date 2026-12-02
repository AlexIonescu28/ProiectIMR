using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TaskManager : MonoBehaviour
{
    
    public static TaskManager Instance;

    [Header("Lista Task-urilor")]
    public List<GameTask> allTasks = new List<GameTask>();

    [Header("Evenimente (ex: Victorie)")]
    public UnityEvent onAllTasksCompleted;

    private void Awake()
    {
       
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public void RegisterTaskCompletion(GameTask completedTask)
    {
        Debug.Log("Task bifat: " + completedTask.gameObject.name);

        if (AreAllTasksDone())
        {
            Debug.Log("TOATE TASK-URILE SUNT COMPLETE!");
            onAllTasksCompleted?.Invoke();
        }
    }

    private bool AreAllTasksDone()
    {
       
        if (allTasks.Count == 0) return false;

        foreach (var task in allTasks)
        {
            
            if (task != null && !task.isCompleted)
            {
                return false;
            }
        }

        return true;
    }
}