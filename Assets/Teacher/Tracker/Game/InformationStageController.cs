using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Paleontology.Tracker
{
    public class InformationStageController : MonoBehaviour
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
        public void Begin(AnimalData animalData)
        {
            informationImage.texture = animalData.informationImage;
            title.text = animalData.animalName;
            howToRecognize.text = animalData.howToRecognize;
            facts.text = animalData.facts;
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
        private void OnDisable() => nextGameButton.onClick.RemoveListener(End);
    }
}
