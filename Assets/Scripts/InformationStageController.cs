using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InformationStageController : GameStage
{
    [Header("Animal Data")]
    [SerializeField]
    TMP_Text title;
    [SerializeField]
    TMP_Text howToRecognize;
    [SerializeField]
    TMP_Text facts;
    [SerializeField]
    RawImage informationImage;
    [Header("Other")]
    [SerializeField]
    Button nextGameButton;
    [SerializeField]
    RectTransform informationStageScreen;
    [SerializeField]
    float fadeTime = 0.75f;
    CanvasGroup canvasGroup;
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
        nextGameButton.onClick.AddListener(Finish);
    }

    void OnDisable()
    {
        nextGameButton.onClick.RemoveListener(Finish);
    }

    public override void Exit()
    {
        informationStageScreen.gameObject.SetActive(false);
    }
    public override void Enter()
    {
        canvasGroup = informationStageScreen.GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        informationStageScreen.gameObject.SetActive(true);
        StartCoroutine(FadeIn(canvasGroup));
    }
    public override void PrepareAnimal(AnimalData data)
    {
        informationImage.texture = data.informationImage;
        title.text = data.animalName;
        howToRecognize.text = data.howToRecognize;
        facts.text = data.facts;
    }
}