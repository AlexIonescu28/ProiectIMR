using UnityEngine;

public enum CuloareFoaie
{
    Rosu,
    Verde,
    Albastru
}

public class DocumentPaper : MonoBehaviour
{
    [Header("Configurare Foaie")]
    public CuloareFoaie culoare;
    public GameObject marcaApproved;    
    public GameObject continutPrintat;  

    [Header("Stare (se actualizeaza automat)")]
    public bool esteStampilata = false;
    public bool estePrintata = false;
    public bool esteAruncata = false;

    public void AplicaStampila()
    {
        if (culoare != CuloareFoaie.Albastru || esteStampilata)
            return;

        esteStampilata = true;

        if (marcaApproved != null)
        {
            marcaApproved.SetActive(true);
        }

        Debug.Log("Foaia albastra a fost stampilata!");
    }

    public void MarcheazaPrintata()
    {
        if (culoare != CuloareFoaie.Verde || estePrintata)
            return;

        estePrintata = true;

        if (continutPrintat != null)
        {
            continutPrintat.SetActive(true);
        }

        Debug.Log("Foaia verde a fost printata!");
    }
}