using System.Collections;
using UnityEngine;

public class PrinterController : MonoBehaviour
{
    [Header("Puncte Imprimanta")]
    public Transform punctInterior;
    public Transform punctIesire;

    [Header("Setari Timp (secunde)")]
    public float timpTragere = 0.6f;
    public float timpPrintare = 1.5f;
    public float timpIesire = 0.8f;

    private bool esteOcupata = false;

    private void OnTriggerEnter(Collider other)
    {
        if (esteOcupata)
            return;

        DocumentPaper foaie = other.GetComponentInParent<DocumentPaper>();

        if (foaie != null && foaie.culoare == CuloareFoaie.Verde && !foaie.estePrintata)
        {
            StartCoroutine(ProceseazaPrintarea(foaie));
        }
    }

    private IEnumerator ProceseazaPrintarea(DocumentPaper foaie)
    {
        esteOcupata = true;
        GameObject foaieObj = foaie.gameObject;

        Behaviour grabInteractable = foaieObj.GetComponent("XRGrabInteractable") as Behaviour;
        if (grabInteractable != null)
            grabInteractable.enabled = false;

        Rigidbody rb = foaieObj.GetComponent<Rigidbody>();
        if (rb != null)
            rb.isKinematic = true;

        Collider[] collidere = foaieObj.GetComponentsInChildren<Collider>();
        foreach (Collider col in collidere)
            col.enabled = false;

        yield return StartCoroutine(MutaFoaie(foaieObj.transform, punctInterior, timpTragere));

        yield return new WaitForSeconds(timpPrintare);
        foaie.MarcheazaPrintata();

        yield return StartCoroutine(MutaFoaie(foaieObj.transform, punctIesire, timpIesire));

        foreach (Collider col in collidere)
            col.enabled = true;

        if (rb != null)
            rb.isKinematic = false;

        if (grabInteractable != null)
            grabInteractable.enabled = true;

        esteOcupata = false;
    }

    private IEnumerator MutaFoaie(Transform obiect, Transform tinta, float durata)
    {
        Vector3 pozitieStart = obiect.position;
        Quaternion rotatieStart = obiect.rotation;
        float timpTrecut = 0f;

        while (timpTrecut < durata)
        {
            timpTrecut += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, timpTrecut / durata);

            obiect.position = Vector3.Lerp(pozitieStart, tinta.position, t);
            obiect.rotation = Quaternion.Lerp(rotatieStart, tinta.rotation, t);

            yield return null;
        }

        obiect.position = tinta.position;
        obiect.rotation = tinta.rotation;
    }
}