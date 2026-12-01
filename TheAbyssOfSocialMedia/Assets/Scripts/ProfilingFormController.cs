using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ProfilingFormController : MonoBehaviour
{
    private enum QuestionCategory
    {
        LikedTags,
        HumorStyles,
        DislikedTags,
        NotificationTriggers,
        DailyUsage
    }

    private struct Question
    {
        public string questionText;
        public string[] answers;
        public bool allowMultiple;
        public QuestionCategory category;
        public int exclusiveOptionIndex; // -1 daca nu exista optiune de tip "Niciunul"
    }

    [Header("Date Profil (ScriptableObject)")]
    public UserProfileData userProfile;

    [Header("Monitor & Panouri")]
    public GameObject powerLED;
    public Collider powerButtonCollider;
    public GameObject screenOffPanel;
    public GameObject formPanel;
    public GameObject finishPanel;

    [Header("Elemente Formular")]
    public TMP_Text questionTextUI;
    public TMP_Text questionTypeTextUI;
    public Button[] answerButtons; // Trage cele 9 butoane (A -> I)
    public Button backButton;
    public Button continueButton;

    [Header("Culori Selectie")]
    public Color normalColor = Color.white;
    public Color selectedColor = new Color(0.6f, 0.85f, 1f);

    private readonly List<Question> questions = new List<Question>();
    private readonly List<List<int>> savedSelections = new List<List<int>>();
    private TMP_Text[] answerButtonTexts;

    private int currentQuestionIndex = 0;
    private bool isMonitorOn = false;

    void Start()
    {
        if (userProfile != null)
            userProfile.ResetProfile();

        BuildQuestions();

        // Gaseste automat componentele TMP_Text din interiorul fiecarui buton
        answerButtonTexts = new TMP_Text[answerButtons.Length];
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i;
            answerButtonTexts[i] = answerButtons[i].GetComponentInChildren<TMP_Text>();
            answerButtons[i].onClick.AddListener(() => OnAnswerClicked(index));
        }

        if (backButton != null)
            backButton.onClick.AddListener(OnBackClicked);

        if (continueButton != null)
            continueButton.onClick.AddListener(OnContinueClicked);

        // Stare initiala: monitor oprit
        if (powerLED != null) powerLED.SetActive(false);
        if (screenOffPanel != null) screenOffPanel.SetActive(true);
        if (formPanel != null) formPanel.SetActive(false);
        if (finishPanel != null) finishPanel.SetActive(false);
    }

    private void BuildQuestions()
    {
        questions.Clear();
        savedSelections.Clear();

        AddQuestion(
            "Cum îți place cel mai mult să-ți petreci timpul liber?",
            new[] { "Sport / Mișcare", "Filme & Seriale", "Gaming", "Muzică", "Citit", "Ieșiri cu prietenii", "Activități creative", "Călătorii / Natură" },
            true, QuestionCategory.LikedTags);

        AddQuestion(
            "Ce sporturi urmărești sau practici cu plăcere?",
            new[] { "Fotbal", "Baschet", "Tenis", "Formula 1 / Auto", "Sporturi de contact", "Sală / Alergare", "Ciclism / Drumeții", "Niciunul" },
            true, QuestionCategory.LikedTags, exclusiveIndex: 7);

        AddQuestion(
            "Ce genuri de filme sau seriale preferi?",
            new[] { "Comedie", "Horror", "Thriller / Psihologic", "Acțiune", "SF", "Fantasy", "Romantice", "Documentare" },
            true, QuestionCategory.LikedTags);

        AddQuestion(
            "Ce fel de muzică asculți cel mai des?",
            new[] { "Pop", "Rap / Trap", "Rock", "Electronică", "Latino", "Manele", "Jazz / Clasică", "Altceva" },
            true, QuestionCategory.LikedTags);

        AddQuestion(
            "Ce tip de jocuri îți place să joci?",
            new[] { "Shooter / FPS", "RPG / Poveste", "Sport / Racing", "Strategie", "Horror", "Casual / Mobil", "Nu mă joc" },
            true, QuestionCategory.LikedTags, exclusiveIndex: 6);

        AddQuestion(
            "Despre ce subiecte ai putea vorbi ore întregi?",
            new[] { "Mașini", "Tehnologie", "Animale", "Modă / Beauty", "Istorie", "Psihologie", "Spațiu / Știință", "Călătorii", "Mâncare / Gătit" },
            true, QuestionCategory.LikedTags);

        AddQuestion(
            "Ce fel de umor te face să râzi?",
            new[] { "Sarcasm", "Viața de zi cu zi", "Umor absurd", "Parodii", "Jocuri de cuvinte", "Meme-uri clasice" },
            true, QuestionCategory.HumorStyles);

        AddQuestion(
            "Ce subiecte NU te atrag deloc?",
            new[] { "Sport", "Politică / Știri", "Modă / Beauty", "Gaming", "Horoscop / Bârfe", "Mașini", "Tehnologie", "Horror", "Nimic anume" },
            true, QuestionCategory.DislikedTags, exclusiveIndex: 8);

        AddQuestion(
            "Când ai o pauză de 5 minute, ce verifici prima dată?",
            new[] { "Grupuri", "Like-uri / Reacții", "Știri / Noutăți", "Clipuri noi", "Reduceri / Oferte", "Mesaje private" },
            true, QuestionCategory.NotificationTriggers);

        AddQuestion(
            "Cât timp petreci zilnic pe telefon?",
            new[] { "Sub 1 oră", "1–3 ore", "3–5 ore", "Peste 5 ore" },
            false, QuestionCategory.DailyUsage);
    }

    private void AddQuestion(string text, string[] answers, bool allowMultiple, QuestionCategory category, int exclusiveIndex = -1)
    {
        questions.Add(new Question
        {
            questionText = text,
            answers = answers,
            allowMultiple = allowMultiple,
            category = category,
            exclusiveOptionIndex = exclusiveIndex
        });
        savedSelections.Add(new List<int>());
    }

    public void TurnOnMonitor()
    {
        if (powerButtonCollider != null) powerButtonCollider.enabled = false;
        if (isMonitorOn) return;

        isMonitorOn = true;
        if (powerLED != null) powerLED.SetActive(true);
        if (screenOffPanel != null) screenOffPanel.SetActive(false);
        if (formPanel != null) formPanel.SetActive(true);

        LoadQuestion(0);
    }

    private void LoadQuestion(int index)
    {
        currentQuestionIndex = index;
        Question q = questions[index];
        List<int> currentSelection = savedSelections[index];

        questionTextUI.text = $"{index + 1}. {q.questionText}";

        if (questionTypeTextUI != null)
        {
            string tip = q.allowMultiple ? "Variante multiple" : "Variantă unică";
            questionTypeTextUI.text = $"Tip: {tip}  ({index + 1}/{questions.Count})";
        }

        for (int i = 0; i < answerButtons.Length; i++)
        {
            if (i < q.answers.Length)
            {
                answerButtons[i].gameObject.SetActive(true);
                if (answerButtonTexts[i] != null)
                    answerButtonTexts[i].text = q.answers[i];

                bool isSelected = currentSelection.Contains(i);
                answerButtons[i].image.color = isSelected ? selectedColor : normalColor;
            }
            else
            {
                answerButtons[i].gameObject.SetActive(false);
            }
        }

        if (backButton != null)
            backButton.interactable = (index > 0);

        if (continueButton != null)
            continueButton.interactable = (currentSelection.Count > 0);
    }

    private void OnAnswerClicked(int answerIndex)
    {
        Question q = questions[currentQuestionIndex];
        List<int> currentSelection = savedSelections[currentQuestionIndex];

        if (q.allowMultiple)
        {
            if (currentSelection.Contains(answerIndex))
            {
                currentSelection.Remove(answerIndex);
            }
            else
            {
                // Daca apasa pe "Niciunul" / "Nu ma joc" / "Nimic anume", deselecteaza restul
                if (answerIndex == q.exclusiveOptionIndex)
                    currentSelection.Clear();
                else if (q.exclusiveOptionIndex != -1)
                    currentSelection.Remove(q.exclusiveOptionIndex);

                currentSelection.Add(answerIndex);
            }
        }
        else
        {
            currentSelection.Clear();
            currentSelection.Add(answerIndex);
        }

        // Actualizeaza culorile butoanelor vizibile
        for (int i = 0; i < q.answers.Length && i < answerButtons.Length; i++)
        {
            answerButtons[i].image.color = currentSelection.Contains(i) ? selectedColor : normalColor;
        }

        if (continueButton != null)
            continueButton.interactable = (currentSelection.Count > 0);
    }

    private void OnBackClicked()
    {
        if (currentQuestionIndex > 0)
            LoadQuestion(currentQuestionIndex - 1);
    }

    private void OnContinueClicked()
    {
        if (savedSelections[currentQuestionIndex].Count == 0) return;

        if (currentQuestionIndex + 1 < questions.Count)
        {
            LoadQuestion(currentQuestionIndex + 1);
        }
        else
        {
            SaveAllToProfile();
            if (formPanel != null) formPanel.SetActive(false);
            if (finishPanel != null) finishPanel.SetActive(true);
        }
    }

    private void SaveAllToProfile()
    {
        if (userProfile == null)
        {
            Debug.LogWarning("UserProfileData nu este asignat in Inspector!");
            return;
        }

        userProfile.ResetProfile();

        for (int qIdx = 0; qIdx < questions.Count; qIdx++)
        {
            Question q = questions[qIdx];
            List<int> selected = savedSelections[qIdx];

            foreach (int ansIdx in selected)
            {
                if (ansIdx == q.exclusiveOptionIndex) continue;

                string answerText = q.answers[ansIdx];

                switch (q.category)
                {
                    case QuestionCategory.LikedTags:
                        userProfile.AddLikedTag(answerText);
                        break;

                    case QuestionCategory.HumorStyles:
                        userProfile.AddHumorStyle(answerText);
                        break;

                    case QuestionCategory.DislikedTags:
                        userProfile.AddDislikedTag(answerText);
                        break;

                    case QuestionCategory.NotificationTriggers:
                        userProfile.AddTrigger((NotificationTrigger)ansIdx);
                        break;

                    case QuestionCategory.DailyUsage:
                        userProfile.dailyUsageLevel = ansIdx + 1; // 1..4
                        break;
                }
            }
        }

        userProfile.isCompleted = true;
        Debug.Log("Profil salvat cu succes:\n" + JsonUtility.ToJson(userProfile, true));
    }
}