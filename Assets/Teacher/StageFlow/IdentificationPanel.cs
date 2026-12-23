using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Teacher.StageFlow
{
    [RequireComponent(typeof(CanvasGroup))]
    public class IdentificationPanel : GameState
    {
        private const float FadeDuration = 0.3f;
        private const float CorrectAnswerFeedbackDuration = 0.45f;

        [SerializeField] private RawImage skeletonImage;
        [SerializeField] private TMP_Text question;
        [SerializeField] private TMP_Text hint;
        [SerializeField] private List<Button> answerButtons = new();
        [SerializeField] private Button revealAnswerButton;
        [SerializeField] private Color wrongAnswerColor = new Color32(156, 48, 41, 255);
        [SerializeField] private Color correctAnswerColor = new Color32(38, 108, 67, 255);

        private AnimalData animal;
        private Button correctAnswerButton;
        private Button highlightedButton;
        private Color originalButtonColor;
        private bool answerAccepted;

        // Кнопки принадлежат панели. Подписываемся один раз при её создании.
        private void Awake()
        {
            foreach (Button answerButton in answerButtons)
            {
                answerButton.onClick.AddListener(() => ChooseAnswer(answerButton));
            }

            revealAnswerButton.onClick.AddListener(RevealAnswer);
        }

        public override bool CanPrepare(AnimalData animal)
        {
            if (animal.Answers.Count == answerButtons.Count)
                return true;

            Debug.LogError("Количество кнопок викторины не совпадает с количеством ответов.", this);
            return false;
        }

        public override void Prepare(AnimalData data)
        {
            animal = data;
        }

        public override void Enter()
        {
            ClearHighlight();
            answerAccepted = false;
            skeletonImage.texture = animal.SkeletonImage;
            skeletonImage.GetComponent<AspectRatioFitter>().aspectRatio =
                (float)animal.SkeletonImage.width / animal.SkeletonImage.height;
            question.text = animal.Question;
            hint.text = animal.Hint;
            hint.gameObject.SetActive(false);

            ShowAnswers();

            // Сбрасываем прозрачность до включения, чтобы панель не мелькнула.
            CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            gameObject.SetActive(true);
            StartCoroutine(FadeIn(canvasGroup));
        }

        private void ShowAnswers()
        {
            int correctAnswerIndex = animal.CorrectAnswerIndex;
            int correctButtonIndex = UnityEngine.Random.Range(0, answerButtons.Count);
            correctAnswerButton = answerButtons[correctButtonIndex];
            correctAnswerButton.GetComponentInChildren<TMP_Text>(true).text = animal.Answers[correctAnswerIndex];

            int nextAnswerIndex = 0;
            foreach (Button button in answerButtons)
            {
                if (button == correctAnswerButton)
                    continue;

                if (nextAnswerIndex == correctAnswerIndex)
                    nextAnswerIndex++;

                button.GetComponentInChildren<TMP_Text>(true).text = animal.Answers[nextAnswerIndex];
                nextAnswerIndex++;
            }
        }

        private IEnumerator FadeIn(CanvasGroup canvasGroup)
        {
            float elapsedTime = 0f;
            while (elapsedTime < FadeDuration)
            {
                yield return null;
                elapsedTime += Time.unscaledDeltaTime;
                canvasGroup.alpha = Mathf.SmoothStep(0f, 1f, elapsedTime / FadeDuration);
            }

            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
        }

        private void ChooseAnswer(Button answerButton)
        {
            if (answerAccepted || !GetComponent<CanvasGroup>().interactable)
                return;

            ClearHighlight();
            highlightedButton = answerButton;
            originalButtonColor = answerButton.image.color;

            bool isCorrect = answerButton == correctAnswerButton;
            answerButton.image.color = isCorrect ? correctAnswerColor : wrongAnswerColor;
            hint.gameObject.SetActive(!isCorrect);

            if (isCorrect)
            {
                answerAccepted = true;
                StartCoroutine(FinishAfterFeedback());
            }
        }

        private void RevealAnswer()
        {
            ChooseAnswer(correctAnswerButton);
        }

        private IEnumerator FinishAfterFeedback()
        {
            yield return new WaitForSecondsRealtime(CorrectAnswerFeedbackDuration);
            Finish();
        }

        public override void Exit()
        {
            // Отменяем и появление панели, и переход после правильного ответа.
            StopAllCoroutines();
            ClearHighlight();
            hint.gameObject.SetActive(false);
            GetComponent<CanvasGroup>().interactable = false;
            gameObject.SetActive(false);
        }

        private void ClearHighlight()
        {
            if (highlightedButton == null)
                return;

            highlightedButton.image.color = originalButtonColor;
            highlightedButton = null;
        }
    }
}
