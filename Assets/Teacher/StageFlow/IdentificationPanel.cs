using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Teacher
{
    [RequireComponent(typeof(CanvasGroup))]
    public class IdentificationPanel : MonoBehaviour
    {
        private const float FadeDuration = 0.3f;
        private const float CorrectAnswerFeedbackDuration = 0.45f;

        [SerializeField] private TMP_Text hint;
        [SerializeField] private List<Button> answerButtons = new();
        [SerializeField] private Button correctAnswerButton;
        [SerializeField] private Button revealAnswerButton;
        [SerializeField] private Color wrongAnswerColor = new Color32(156, 48, 41, 255);
        [SerializeField] private Color correctAnswerColor = new Color32(38, 108, 67, 255);

        private Button highlightedButton;
        private Color originalButtonColor;
        private bool answerAccepted;

        public event Action Finished;

        // Кнопки принадлежат панели. Подписываемся один раз при её создании.
        private void Awake()
        {
            foreach (Button answerButton in answerButtons)
            {
                answerButton.onClick.AddListener(() => ChooseAnswer(answerButton));
            }

            revealAnswerButton.onClick.AddListener(RevealAnswer);
        }

        public void Begin()
        {
            StopAllCoroutines();
            ClearHighlight();
            answerAccepted = false;
            hint.gameObject.SetActive(false);

            // Сбрасываем прозрачность до включения, чтобы панель не мелькнула.
            CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            gameObject.SetActive(true);
            StartCoroutine(FadeIn(canvasGroup));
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
            Finished?.Invoke();
        }

        public void End()
        {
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
