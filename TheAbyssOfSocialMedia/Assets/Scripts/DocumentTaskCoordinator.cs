using UnityEngine;
using UnityEngine.UI;

public class DocumentTaskCoordinator : MonoBehaviour
{
    [Header("Referinta GameTask (Toggle-ul mare)")]
    public GameTask documentTask;

    [Header("Mini Toggle-uri UI (sub-taskuri)")]
    public Toggle toggleRosii;
    public Toggle toggleAlbastre;
    public Toggle toggleVerzi;

    [Header("Obiecte de urmarit")]
    public DocumentPaper[] foiAlbastre;
    public DocumentPaper[] foiRosii;
    public NpcSecretary npcSecretara;

    private bool albastreGata = false;
    private bool rosiiGata = false;
    private bool verziGata = false;
    private bool taskFinalizat = false;

    private void Awake()
    {
        if (documentTask == null)
        {
            documentTask = GetComponent<GameTask>();
        }
    }

    private void Start()
    {
        if (toggleRosii != null) toggleRosii.isOn = false;
        if (toggleAlbastre != null) toggleAlbastre.isOn = false;
        if (toggleVerzi != null) toggleVerzi.isOn = false;
    }

    private void Update()
    {
        if (taskFinalizat)
            return;

        if (!rosiiGata && SuntToateAruncate())
        {
            rosiiGata = true;
            if (toggleRosii != null) toggleRosii.isOn = true;
            Debug.Log("Sub-task complet: Foile rosii au fost aruncate!");
        }

        if (!albastreGata && SuntToateStampilate())
        {
            albastreGata = true;
            if (toggleAlbastre != null) toggleAlbastre.isOn = true;
            Debug.Log("Sub-task complet: Foile albastre au fost stampilate!");
        }

        if (!verziGata && npcSecretara != null && npcSecretara.aRidicatDocumentele)
        {
            verziGata = true;
            if (toggleVerzi != null) toggleVerzi.isOn = true;
            Debug.Log("Sub-task complet: Megan a ridicat foile verzi printate!");
        }

        if (albastreGata && rosiiGata && verziGata)
        {
            taskFinalizat = true;

            if (documentTask != null)
            {
                documentTask.CompleteTask();
                Debug.Log("TASK COMPLETAT: Sort the documents!");
            }
            else
            {
                Debug.LogWarning("Lipseste referinta la GameTask pe DocumentTaskCoordinator!");
            }
        }
    }

    private bool SuntToateStampilate()
    {
        if (foiAlbastre == null || foiAlbastre.Length == 0)
            return false;

        foreach (DocumentPaper foaie in foiAlbastre)
        {
            if (foaie == null || !foaie.esteStampilata)
                return false;
        }
        return true;
    }

    private bool SuntToateAruncate()
    {
        if (foiRosii == null || foiRosii.Length == 0)
            return false;

        foreach (DocumentPaper foaie in foiRosii)
        {
            if (foaie == null || !foaie.esteAruncata)
                return false;
        }
        return true;
    }
}