using System.Collections;
using UnityEngine;

public class QuizStageController : MonoBehaviour
{
    [SerializeField]
    AnswerHolder answerHolder;
    [SerializeField]
    RectTransform quizScreen;
    [SerializeField]
    float fadeTime = 0.75f;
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
    public void Begin()
    {
        CanvasGroup canvasGroup = quizScreen.GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        quizScreen.gameObject.SetActive(true);
        StartCoroutine(FadeIn(canvasGroup));
    }
    void End()
    {
        //quizScreen.gameObject.SetActive(false);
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
