using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Paleontology.Tracker
{
    public class AnswerHolder : MonoBehaviour
    {
        [SerializeField]
        TMP_Text headerText;
        [SerializeField]
        Button showTrueAnswer;
        [SerializeField]
        Button[] buttons;
        Button trueAnswer;
        public event Action CorrectAnswer;
        public void Initialize(string[] answers, string textTrueAnswer)
        {
            List<string> listAnwers = answers.ToList();
            FisherYates.Shuffle(listAnwers);
            for(int i = 0; i < buttons.Length; i++)
            {
                buttons[i].image.color = Color.white;
                buttons[i].GetComponentInChildren<TMP_Text>().text = listAnwers[i];
                if(listAnwers[i] == textTrueAnswer)
                {
                    trueAnswer = buttons[i];
                }
            }
            headerText.text = "Кто это?";
        }
        void CheckAnswer(Button button, string text = "Все правильно!")
        {
            if(button == trueAnswer)
            {
                headerText.text = text;
                button.image.color = Color.green;
                CorrectAnswer.Invoke();
            }
            else
            {
                button.image.color = Color.red;
            }
        }
        void Start()
        {
            foreach(Button button in buttons)
            {
                button.onClick.AddListener(()=>CheckAnswer(button));
            }
            showTrueAnswer.onClick.AddListener(()=>CheckAnswer(trueAnswer, "Правильный ответ - " + trueAnswer.GetComponentInChildren<TMP_Text>().text));
        }
    }
}
