using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BoardPagination : MonoBehaviour
{
    [Header("Paginile cu task-uri de pe tablă")]
    public List<GameObject> pages = new List<GameObject>();

    [Header("Butoanele de navigare")]
    public Button nextButton;
    public Button backButton;

    
    private int currentPageIndex = 0;

    private void Start()
    {
        
        if (nextButton != null)
            nextButton.onClick.AddListener(NextPage);

        if (backButton != null)
            backButton.onClick.AddListener(PreviousPage);

        UpdateBoardDisplay();
    }

    public void NextPage()
    {
        if (currentPageIndex < pages.Count - 1)
        {
            currentPageIndex++;
            UpdateBoardDisplay();
        }
    }

    public void PreviousPage()
    {
        if (currentPageIndex > 0)
        {
            currentPageIndex--;
            UpdateBoardDisplay();
        }
    }

    private void UpdateBoardDisplay()
    {
        
        for (int i = 0; i < pages.Count; i++)
        {
            if (pages[i] != null)
            {
                pages[i].SetActive(i == currentPageIndex);
            }
        }


       
        if (backButton != null)
            backButton.gameObject.SetActive(currentPageIndex > 0);

        if (nextButton != null)
            nextButton.gameObject.SetActive(currentPageIndex < pages.Count - 1);


    }
}