using UnityEngine;

public class PlantTaskCoordinator : MonoBehaviour
{
    public GameTask plantTask;

    public PlantWateringTarget[] plante;

    private bool taskFinalizat = false;

    private void Awake()
    {
        if (plantTask == null)
        {
            plantTask = GetComponent<GameTask>();
        }
    }

    private void Update()
    {
        if (taskFinalizat || plante == null || plante.Length == 0)
            return;

        foreach (PlantWateringTarget planta in plante)
        {
            if (planta == null || !planta.esteCompletata)
                return;
        }

        taskFinalizat = true;

        if (plantTask != null)
        {
            plantTask.CompleteTask();
            Debug.Log("TASK COMPLETAT: Ambele plante au fost udate!");
        }
    }
}