using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InformationStageController : MonoBehaviour
{
    [SerializeField]
    Button nextGameButton;
    [SerializeField]
    RectTransform informationStageScreen;
    [SerializeField]
    float fadeTime = 0.75f;
    CanvasGroup canvasGroup;
    public event Action InformationStageEnded;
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
        canvasGroup = informationStageScreen.GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        informationStageScreen.gameObject.SetActive(true);
        StartCoroutine(FadeIn(canvasGroup));
    }
    void End()
    {
        informationStageScreen.gameObject.SetActive(false);
        InformationStageEnded.Invoke();
    }
    void OnEnable()
    {
        nextGameButton.onClick.AddListener(End);
    }

    void OnDisable()
    {
        
    }
}
