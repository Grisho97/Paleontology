using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class QuizStageController : GameStage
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
    IEnumerator WaitForEnd()
    {
        yield return new WaitForSeconds(4f);
        Finish();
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
    void OnEnable()
    {
        answerHolder.CorrectAnswer += () => StartCoroutine(WaitForEnd());
    }

    void OnDisable()
    {
        StopAllCoroutines();
        answerHolder.CorrectAnswer -= () => StartCoroutine(WaitForEnd());
    }

    public override void Exit()
    {
        canvasGroup.interactable = false;
        quizScreen.gameObject.SetActive(false);
    }

    public override void Enter()
    {
        canvasGroup = quizScreen.GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        quizScreen.gameObject.SetActive(true);
        StartCoroutine(FadeIn(canvasGroup));
    }
    public override void PrepareAnimal(AnimalData data)
    {
        skeletonImage.texture = data.imageQuiz;
        answerHolder.Initialize(data.answers, data.trueAnswer);
    }
}
