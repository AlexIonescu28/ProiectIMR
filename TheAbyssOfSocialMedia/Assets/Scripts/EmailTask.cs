using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class EmailData
{
    public string sender;
    public string subject;
    [TextArea(3, 6)]
    public string body;
    
}
public class EmailTask : MonoBehaviour
{
    public GameObject finishPanel;
    public GameObject emailPanel;

    private bool finished = false;

    public float delay = 2.5f;

    public GameTask sortEmailsTask;

    private int currentEmailIndex = 0;

    [Header("Elemente Text din EmailPanel (TextMeshPro)")]
    public TextMeshProUGUI senderText;
    public TextMeshProUGUI subjectText;
    public TextMeshProUGUI bodyText;

    public List<EmailData> emails = new List<EmailData>()
    {
        new EmailData
        {
            sender = "hr@companie.ro",
            subject = "Stanpilare documente",
            body = "Bună! Te rugăm să stampilezi documentele de pe masa.",
            
        },
        new EmailData
        {
            sender = "premii-rapide@win1000.com",
            subject = "AI CÂȘTIGAT UN IPHONE 17!",
            body = "Apasă aici acum și introdu datele cardului pentru a revendica premiul!",
            
        },
        new EmailData
        {
            sender = "it-support@companie.ro",
            subject = "Mentenanță server diseară",
            body = "Între orele 22:00 și 23:00 serverele interne vor fi oprite pentru update.",
            
        },
        new EmailData
        {
            sender = "ceo-urgent@gmail.com",
            subject = "Transfer urgent de bani",
            body = "Sunt într-o ședință, cumpără te rog 5 gift card-uri și trimite-mi codurile.",
            
        }
    };
    private void Update()
    {
        if(finishPanel != null && finishPanel.activeInHierarchy && finished==false)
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
            currentEmailIndex = 0;
            ShowCurrentEmail();
        }
    }

    private void ShowCurrentEmail()
    {
        if (currentEmailIndex < emails.Count)
        {
            EmailData current = emails[currentEmailIndex];

            if (senderText != null) senderText.text = current.sender;
            if (subjectText != null) subjectText.text = current.subject;
            if (bodyText != null) bodyText.text = current.body;
        }
        else
        {
            
            if (senderText != null) senderText.text = "";
            if (subjectText != null) subjectText.text = "Inbox gol";
            if (bodyText != null) bodyText.text = "Ai parcurs toate email-urile!";

            if (sortEmailsTask != null)
            {
                sortEmailsTask.CompleteTask();
            }
        }
    }

    public void NextEmail()
    {
        if (currentEmailIndex >= emails.Count) return;

        currentEmailIndex++;
        ShowCurrentEmail();
    }
}
