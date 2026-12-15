using System.Collections;
using UnityEngine;

public class TrashCanController : MonoBehaviour
{
    [Header("Referinte")]
    public GameObject ghemotocPrefab;
    public float durataMototolire = 0.2f;

    private void OnTriggerEnter(Collider other)
    {
        DocumentPaper foaie = other.GetComponentInParent<DocumentPaper>();

        if (foaie != null && foaie.culoare == CuloareFoaie.Rosu && !foaie.esteAruncata)
        {
            foaie.esteAruncata = true;
            StartCoroutine(AnimaSiMototoleste(foaie.gameObject));
        }
    }

    private IEnumerator AnimaSiMototoleste(GameObject foaieObj)
    {
        Rigidbody rb = foaieObj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
        }

        foreach (Collider col in foaieObj.GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        Vector3 scalaInitiala = foaieObj.transform.localScale;
        Vector3 scalaTinta = scalaInitiala * 0.25f;
        float timpTrecut = 0f;

        while (timpTrecut < durataMototolire)
        {
            timpTrecut += Time.deltaTime;
            float t = timpTrecut / durataMototolire;

            foaieObj.transform.localScale = Vector3.Lerp(scalaInitiala, scalaTinta, t);
            foaieObj.transform.Rotate(360f * Time.deltaTime, 540f * Time.deltaTime, 270f * Time.deltaTime);

            yield return null;
        }

        if (ghemotocPrefab != null)
        {
            GameObject ghemotoc = Instantiate(ghemotocPrefab, foaieObj.transform.position, Random.rotation);
            Rigidbody rbGhemotoc = ghemotoc.GetComponent<Rigidbody>();
            if (rbGhemotoc != null)
            {
                rbGhemotoc.AddTorque(Random.insideUnitSphere * 2f, ForceMode.Impulse);
            }
        }

        Debug.Log("Foaia rosie a fost mototolita si aruncata la gunoi!");

        foaieObj.SetActive(false);
    }
}