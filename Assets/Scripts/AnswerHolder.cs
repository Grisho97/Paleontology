using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AnswerHolder : MonoBehaviour
{
    [SerializeField]
    TMP_Text headerText;
    [SerializeField]
    Button showTrueAnswer;
    [SerializeField]
    Button[] buttons;
    [SerializeField]
    Button trueAnswer;
    public event Action CorrectAnswer;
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

    void Update()
    {
        
    }
}
