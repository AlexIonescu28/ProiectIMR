using UnityEngine;

public class StampilaController : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        DocumentPaper foaie = other.GetComponentInParent<DocumentPaper>();

        if (foaie != null)
        {
            foaie.AplicaStampila();
        }
    }
}