using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Paleontology.Tracker
{
    public class QuizStageController : MonoBehaviour
    {
        [SerializeField]
        RawImage skeletonImage;
        [SerializeField]
        AnswerHolder answerHolder;
        [SerializeField]
        RectTransform quizScreen;
        [SerializeField]
        float fadeTime = 0.75f;
        CanvasGroup canvasGroup;
        public event Action QuizStageEnded;
        IEnumerator WaitForEnd()
        {
            yield return new WaitForSeconds(4f);
            quizScreen.gameObject.SetActive(false);
            QuizStageEnded.Invoke();
        }
        IEnumerator FadeIn(CanvasGroup canvasGroup)
        {
            float deltaTime = 0f;
            while(deltaTime < fadeTime)
            {
                yield return null;
                deltaTime += Time.deltaTime;
                canvasGroup.alpha = deltaTime / fadeTime;
            }
            canvasGroup.interactable = true;
        }
        public void Begin(AnimalData animalData)
        {
            skeletonImage.texture = animalData.imageQuiz;
            answerHolder.Initialize(animalData.answers, animalData.trueAnswer);
            canvasGroup = quizScreen.GetComponent<CanvasGroup>();
            canvasGroup.alpha = 0;
            canvasGroup.interactable = false;
            quizScreen.gameObject.SetActive(true);
            StartCoroutine(FadeIn(canvasGroup));
        }
        void End()
        {
            if (!canvasGroup.interactable) return;
            canvasGroup.interactable = false;
            StartCoroutine(WaitForEnd());
        }
        void OnEnable()
        {
            answerHolder.CorrectAnswer += End;
        }

        void OnDisable()
        {
            answerHolder.CorrectAnswer -= End;
        }
    }
}
