using System;
using UnityEngine;
using UnityEngine.UI;

public class AnswerHolder : MonoBehaviour
{
    [SerializeField]
    Button showTrueAnswer;
    [SerializeField]
    Button[] buttons;
    [SerializeField]
    Button trueAnswer;
    public event Action CorrectAnswer;
    void CheckAnswer(Button button)
    {
        if(button == trueAnswer)
        {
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
        showTrueAnswer.onClick.AddListener(()=>CheckAnswer(trueAnswer));
    }

    void Update()
    {
        
    }
}
