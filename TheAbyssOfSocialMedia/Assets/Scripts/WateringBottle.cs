using UnityEngine;

public class WateringBottle : MonoBehaviour
{
    [Header("Referinte")]
    public Transform guraSticla;
    public ParticleSystem particuleApa;

    [Header("Setari Turnare")]
    public float unghiMinimInclinare = 65f; 
    public float distantaMaximaApa = 1.5f;  
    public float razaJet = 0.12f;

    private bool toarna = false;

    private void Update()
    {
        float unghi = Vector3.Angle(transform.up, Vector3.up);
        bool trebuieSaToarne = unghi >= unghiMinimInclinare;

        if (trebuieSaToarne && !toarna)
        {
            toarna = true;
            if (particuleApa != null) particuleApa.Play();
        }
        else if (!trebuieSaToarne && toarna)
        {
            toarna = false;
            if (particuleApa != null) particuleApa.Stop();
        }

        if (toarna && guraSticla != null)
        {
            if (Physics.SphereCast(guraSticla.position, razaJet, Vector3.down, out RaycastHit hit, distantaMaximaApa))
            {
                PlantWateringTarget planta = hit.collider.GetComponentInParent<PlantWateringTarget>();
                if (planta != null)
                {
                    planta.PrimesteApa(Time.deltaTime);
                }
            }
        }
    }
}