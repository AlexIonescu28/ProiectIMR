using System.Collections.Generic;
using UnityEngine;

public class PlantWateringTarget : MonoBehaviour
{
    public GameTask plantTask;

    public float timpNecesarUdare = 3f;

    public Color culoareOfilita = new Color(0.55f, 0.45f, 0.15f);
    public float scalaYOfilita = 0.55f;

    private List<Transform> frunze = new List<Transform>();
    private List<Vector3> scaleSanatoase = new List<Vector3>();
    private List<Material> materialeFrunze = new List<Material>();
    private List<Color> culoriSanatoase = new List<Color>();

    private float timpUdat = 0f;    
    [HideInInspector]
    public bool esteCompletata = false;
    private void Awake()
    {
        foreach (MeshRenderer mr in GetComponentsInChildren<MeshRenderer>())
        {
            if (mr.gameObject.name.StartsWith("Plane"))
            {
                frunze.Add(mr.transform);
                scaleSanatoase.Add(mr.transform.localScale);

                Material mat = mr.material;
                materialeFrunze.Add(mat);

                Color culoareInitiala = mat.HasProperty("_BaseColor")
                    ? mat.GetColor("_BaseColor")
                    : mat.color;
                culoriSanatoase.Add(culoareInitiala);
            }
        }
    }

    private void Start()
    {
        AplicaProgresVizual(0f);
    }

    public void PrimesteApa(float deltaTime)
    {
        if (esteCompletata)
            return;

        timpUdat += deltaTime;
        float progres = Mathf.Clamp01(timpUdat / timpNecesarUdare);
        AplicaProgresVizual(progres);

        if (timpUdat >= timpNecesarUdare)
        {
            esteCompletata = true;
            Debug.Log("TASK COMPLETAT: Planta a fost udata!");

            if (plantTask != null)
            {
                plantTask.CompleteTask();
            }
        }
    }

    private void AplicaProgresVizual(float progres)
    {
        for (int i = 0; i < frunze.Count; i++)
        {
            Vector3 scalaOfilita = new Vector3(
                scaleSanatoase[i].x,
                scaleSanatoase[i].y * scalaYOfilita,
                scaleSanatoase[i].z
            );
            frunze[i].localScale = Vector3.Lerp(scalaOfilita, scaleSanatoase[i], progres);

            Color culoareCurenta = Color.Lerp(culoareOfilita, culoriSanatoase[i], progres);
            if (materialeFrunze[i].HasProperty("_BaseColor"))
                materialeFrunze[i].SetColor("_BaseColor", culoareCurenta);
            else
                materialeFrunze[i].color = culoareCurenta;
        }
    }
}