using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EmailTask : MonoBehaviour
{
    public GameObject finishPanel;
    public GameObject emailPanel;

    private bool finished = false;

    public float delay = 2.5f;
    private void Update()
    {
        if(finishPanel.activeInHierarchy && finishPanel!=null && finished==false)
        {
            finished = true;
            StartCoroutine(SwitchToEmail());
        }
    }

    private IEnumerator SwitchToEmail()
    {
        yield return new WaitForSeconds(delay);
        if (emailPanel != null)
        {
            emailPanel.SetActive(true);
            finishPanel.SetActive(false);
        }
    }
}
