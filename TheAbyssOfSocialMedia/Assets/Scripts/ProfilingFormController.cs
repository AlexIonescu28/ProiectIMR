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
        public int exclusiveOptionIndex;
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
    public Button[] answerButtons;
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
            "How do you most enjoy spending your free time?",
            new[] { "Sports / Fitness", "Movies & TV", "Gaming", "Music", "Reading", "Hanging out", "Creative hobbies", "Travel / Nature" },
            true, QuestionCategory.LikedTags);

        AddQuestion(
            "Which sports do you enjoy watching or playing?",
            new[] { "Football", "Basketball", "Tennis", "F1 / Motorsport", "Combat sports", "Gym / Running", "Cycling / Hiking", "None" },
            true, QuestionCategory.LikedTags, exclusiveIndex: 7);

        AddQuestion(
            "What movie or TV genres do you prefer?",
            new[] { "Comedy", "Horror", "Thriller / Psych", "Action", "Sci-Fi", "Fantasy", "Romance", "Documentaries" },
            true, QuestionCategory.LikedTags);

        AddQuestion(
            "What kind of music do you listen to most?",
            new[] { "Pop", "Rap / Trap", "Rock", "Electronic", "Latin", "R&B / Soul", "Jazz / Classical", "Other" },
            true, QuestionCategory.LikedTags);

        AddQuestion(
            "What type of games do you like to play?",
            new[] { "Shooter / FPS", "RPG / Story", "Sports / Racing", "Strategy", "Horror", "Casual / Mobile", "I don't game" },
            true, QuestionCategory.LikedTags, exclusiveIndex: 6);

        AddQuestion(
            "What topics could you talk about for hours?",
            new[] { "Cars", "Technology", "Animals", "Fashion / Beauty", "History", "Psychology", "Space / Science", "Travel", "Food / Cooking" },
            true, QuestionCategory.LikedTags);

        AddQuestion(
            "What kind of humor makes you laugh?",
            new[] { "Sarcasm", "Everyday life", "Absurd humor", "Parodies", "Wordplay / Puns", "Classic memes" },
            true, QuestionCategory.HumorStyles);

        AddQuestion(
            "Which topics do NOT interest you at all?",
            new[] { "Sports", "Politics / News", "Fashion / Beauty", "Gaming", "Gossip / Horoscope", "Cars", "Technology", "Horror", "Nothing specific" },
            true, QuestionCategory.DislikedTags, exclusiveIndex: 8);

        AddQuestion(
            "When you have a 5-minute break, what do you check first?",
            new[] { "Group chats", "Likes / Reactions", "News / Updates", "New videos", "Deals / Discounts", "Direct messages" },
            true, QuestionCategory.NotificationTriggers);

        AddQuestion(
            "How much time do you spend on your phone daily?",
            new[] { "Under 1 hour", "1–3 hours", "3–5 hours", "Over 5 hours" },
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
            string typeLabel = q.allowMultiple ? "Multiple choice" : "Single choice";
            questionTypeTextUI.text = $"Type: {typeLabel}  ({index + 1}/{questions.Count})";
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
            Debug.LogWarning("UserProfileData is not assigned in the Inspector!");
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
                        userProfile.dailyUsageLevel = ansIdx + 1;
                        break;
                }
            }
        }

        userProfile.isCompleted = true;
        Debug.Log("Profile saved successfully:\n" + JsonUtility.ToJson(userProfile, true));
    }
}