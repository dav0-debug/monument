using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizManager : MonoBehaviour
{
    [System.Serializable]
    public class Question
    {
        public string questionText;
        public string[] answers = new string[3];
        public int correctAnswerIndex;
    }

    [Header("Список вопросов")]
    public Question[] questions;

    [Header("UI элементы викторины")]
    public Text questionText;
    public Button[] answerButtons;
    public Text[] answerButtonTexts;

    [Header("Обратная связь")]
    public Color correctColor = Color.green;
    public Color wrongColor = Color.red;
    public Color defaultColor = Color.white;
    public float feedbackDelay = 1f;

    [Header("Завершение викторины")]
    public string endMessage = "Конец викторины!";
    public TMP_Text resultText;
    public ParticleSystem fireworksEffect;
    public GameObject congratsPanel;

    [Tooltip("Сколько секунд длится фейерверк (через сколько скрыть панель и показать ошибки)")]
    public float fireworksDuration = 3.5f;

    private int currentQuestionIndex = 0;
    private bool isAnswering = false;
    private List<string> mistakes = new List<string>();

    private void Start()
    {
        if (questions.Length == 0)
        {
            Debug.LogError("Добавьте вопросы в массив!");
            return;
        }

        if (answerButtonTexts.Length == 0)
        {
            answerButtonTexts = new Text[answerButtons.Length];
            for (int i = 0; i < answerButtons.Length; i++)
                answerButtonTexts[i] = answerButtons[i].GetComponentInChildren<Text>();
        }

        mistakes.Clear();

        if (fireworksEffect != null)
            fireworksEffect.gameObject.SetActive(false);

        if (congratsPanel != null)
            congratsPanel.SetActive(false);

        // Скрываем текст ошибок на старте
        if (resultText != null)
            resultText.gameObject.SetActive(false);

        ShowQuestion(0);
    }

    public void ShowQuestion(int index)
    {
        if (index < 0 || index >= questions.Length)
        {
            EndQuiz();
            return;
        }

        currentQuestionIndex = index;
        Question q = questions[index];
        questionText.text = q.questionText;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtonTexts[i].text = q.answers[i];
            answerButtons[i].GetComponent<Image>().color = defaultColor;
            answerButtons[i].gameObject.SetActive(true);
        }

        isAnswering = true;
    }

    public void OnAnswerSelected(int buttonIndex)
    {
        if (!isAnswering || questions.Length == 0)
            return;

        isAnswering = false;
        Question q = questions[currentQuestionIndex];
        bool isCorrect = (buttonIndex == q.correctAnswerIndex);

        if (!isCorrect)
        {
            string userAnswerText = q.answers[buttonIndex];
            string correctAnswerText = q.answers[q.correctAnswerIndex];

            mistakes.Add($"Вопрос {currentQuestionIndex + 1}: {q.questionText}\n" +
                         $"Ваш ответ: {userAnswerText}\n" +
                         $"Правильный ответ: {correctAnswerText}");
        }

        for (int i = 0; i < answerButtons.Length; i++)
        {
            if (i == q.correctAnswerIndex)
                answerButtons[i].GetComponent<Image>().color = correctColor;
            else if (i == buttonIndex && !isCorrect)
                answerButtons[i].GetComponent<Image>().color = wrongColor;
        }

        Invoke(nameof(NextQuestion), feedbackDelay);
    }

    private void NextQuestion()
    {
        ShowQuestion(currentQuestionIndex + 1);
    }

    private void EndQuiz()
    {
        isAnswering = false;
        questionText.text = endMessage;

        foreach (var btn in answerButtons)
            btn.gameObject.SetActive(false);

        // Показываем панель "Поздравляем" и запускаем фейерверк
        if (congratsPanel != null)
            congratsPanel.SetActive(true);

        if (fireworksEffect != null)
        {
            fireworksEffect.gameObject.SetActive(true);
            fireworksEffect.Play();
        }

        // Запускаем корутину, которая подождет и покажет результаты
        StartCoroutine(ShowResultsAfterDelay());
    }

    private IEnumerator ShowResultsAfterDelay()
    {
        // Ждем, пока отгремит фейерверк
        yield return new WaitForSeconds(fireworksDuration);

        // Прячем панель "Поздравляем"
        if (congratsPanel != null)
            congratsPanel.SetActive(false);

        // Показываем и заполняем текст с ошибками
        if (resultText != null)
        {
            resultText.gameObject.SetActive(true);

            if (mistakes.Count == 0)
            {
                resultText.text = "Идеально! Вы ответили правильно на все вопросы!";
                resultText.color = Color.green;
            }
            else
            {
                resultText.color = Color.white;
                resultText.text = "Допущенные ошибки:\n\n";
                foreach (string mistake in mistakes)
                {
                    resultText.text += mistake + "\n\n";
                }
            }
        }
    }
}