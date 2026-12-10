using System.Collections.Generic;
using UnityEngine;

public class DropZoneController : MonoBehaviour
{
    [Header("Configurare")]
    public int numarFoiNecesare = 2;
    public NpcSecretary npc;

    private List<DocumentPaper> foiDepuse = new List<DocumentPaper>();
    private bool npcChemat = false;

    private void OnTriggerEnter(Collider other)
    {
        if (npcChemat)
            return;

        DocumentPaper foaie = other.GetComponentInParent<DocumentPaper>();

        if (foaie != null && foaie.culoare == CuloareFoaie.Verde && foaie.estePrintata)
        {
            if (!foiDepuse.Contains(foaie))
            {
                foiDepuse.Add(foaie);
                Debug.Log($"Foaie printata depusa in zona de predare ({foiDepuse.Count}/{numarFoiNecesare})");

                if (foiDepuse.Count >= numarFoiNecesare)
                {
                    npcChemat = true;
                    if (npc != null)
                    {
                        npc.gameObject.SetActive(true);
                        npc.PornesteRidicare(foiDepuse);
                    }
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (npcChemat)
            return;

        DocumentPaper foaie = other.GetComponentInParent<DocumentPaper>();
        if (foaie != null && foiDepuse.Contains(foaie))
        {
            foiDepuse.Remove(foaie);
        }
    }
}