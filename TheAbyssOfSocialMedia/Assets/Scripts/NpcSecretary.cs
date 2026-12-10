using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NpcSecretary : MonoBehaviour
{
    [Header("Traseu si Pozitii")]
    public Transform punctStart; // Dupa usa
    public Transform punctUsa;   // Pragul usii
    public Transform punctTava;  // In fata tavii de predare
    public Transform punctMana;  // Unde tine foile in mana

    [Header("Setari Miscare si Timp")]
    public float intarziereSosire = 1.5f;       // Cat asteapta dupa usa inainte sa intre
    public float viteza = 0.75f;                // Viteza de mers (mai mic = mai lent)
    public float vitezaRotatie = 3.5f;          // Cat de lin se intoarce
    public float pauzaInainteDeRidicare = 1.5f; // Cat sta la tava inainte sa ia foile
    public float pauzaDupaRidicare = 1.0f;      // Cat mai sta cu foile in mana inainte sa plece

    [HideInInspector]
    public bool aRidicatDocumentele = false;

    private Animator animator;
    private bool esteInMiscare = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void PornesteRidicare(List<DocumentPaper> foiDeRidicat)
    {
        if (esteInMiscare || aRidicatDocumentele)
            return;

        StartCoroutine(SecventaRidicare(foiDeRidicat));
    }

    private IEnumerator SecventaRidicare(List<DocumentPaper> foiDeRidicat)
    {
        esteInMiscare = true;

        // 1. Scurta intarziere dupa usa, ca sa nu apara instant
        SeteazaMers(false);
        yield return new WaitForSeconds(intarziereSosire);

        // 2. Intra in birou si vine incet la tava
        SeteazaMers(true);
        yield return StartCoroutine(MergiLaPunct(punctUsa.position));
        yield return StartCoroutine(MergiLaPunct(punctTava.position));

        // 3. Se opreste la tava, asteapta putin, ia foile si mai ramane o secunda
        SeteazaMers(false);
        yield return new WaitForSeconds(pauzaInainteDeRidicare);
        PreiaFoile(foiDeRidicat);
        yield return new WaitForSeconds(pauzaDupaRidicare);

        // 4. Se intoarce lin prin usa inapoi la punctul de start
        SeteazaMers(true);
        yield return StartCoroutine(MergiLaPunct(punctUsa.position));
        yield return StartCoroutine(MergiLaPunct(punctStart.position));

        // 5. Dispare din scena dupa ce a iesit pe usa
        SeteazaMers(false);
        aRidicatDocumentele = true;
        esteInMiscare = false;

        Debug.Log("NPC-ul a ridicat foile printate si a iesit din birou!");
        gameObject.SetActive(false);
    }

    private void SeteazaMers(bool merge)
    {
        if (animator != null)
        {
            animator.SetBool("isWalking", merge);
        }
    }

    private void PreiaFoile(List<DocumentPaper> foi)
    {
        float offsetY = 0f;

        foreach (DocumentPaper foaie in foi)
        {
            if (foaie == null) continue;

            Behaviour grab = foaie.GetComponent("XRGrabInteractable") as Behaviour;
            if (grab != null) grab.enabled = false;

            Rigidbody rb = foaie.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;

            foreach (Collider col in foaie.GetComponentsInChildren<Collider>())
                col.enabled = false;

            foaie.transform.SetParent(punctMana);
            foaie.transform.localPosition = new Vector3(0f, offsetY, 0f);
            foaie.transform.localRotation = Quaternion.identity;

            offsetY += 0.008f;
        }
    }

    private IEnumerator MergiLaPunct(Vector3 tinta)
    {
        tinta.y = transform.position.y;

        while (Vector3.Distance(transform.position, tinta) > 0.05f)
        {
            Vector3 directie = (tinta - transform.position).normalized;
            if (directie != Vector3.zero)
            {
                Quaternion rotatieTinta = Quaternion.LookRotation(directie);
                transform.rotation = Quaternion.Slerp(transform.rotation, rotatieTinta, vitezaRotatie * Time.deltaTime);
            }

            transform.position = Vector3.MoveTowards(transform.position, tinta, viteza * Time.deltaTime);
            yield return null;
        }

        transform.position = tinta;
    }
}