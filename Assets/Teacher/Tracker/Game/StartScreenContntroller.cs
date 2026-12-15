using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Paleontology.Tracker
{
    public class StartScreenContntroller : MonoBehaviour
    {
        [SerializeField]
        Button startGameButton;
        [SerializeField]
        bool anableWaitMode;
        [SerializeField]
        GameObject startScreen;
        public event Action StartScreenStageEnded;
        IEnumerator DelayedDisapereance()
        {
            yield return new WaitForSeconds(0.75f);
            startScreen.SetActive(false);
        }
        IEnumerator AnableStartScreen()
        {
            yield return new WaitForSeconds(10f);
            startScreen.SetActive(true);
        }
        public void DisableStartScreen()
        {
            if(anableWaitMode)
            StartCoroutine(AnableStartScreen());
        }
        public void Begin()
        {
            startGameButton.interactable = true;
            startScreen.SetActive(true);
            startScreen.GetComponent<Animator>().SetTrigger("On");
        }
        void End()
        {
            if (!startGameButton.interactable) return;
            startGameButton.interactable = false;
            startScreen.GetComponent<Animator>().SetTrigger("Off");
            StartCoroutine(DelayedDisapereance());
            StartScreenStageEnded.Invoke();
        }
        void Awake()
        {
            startGameButton.onClick.AddListener(() => End());
        }
    }
}
