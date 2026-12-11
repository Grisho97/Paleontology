using UnityEngine;

[CreateAssetMenu(fileName = "AnimalData", menuName = "Scriptable Objects/AnimalData")]
public class AnimalData : ScriptableObject
{
    [Header("Puzzle")]
    public RectTransform prefab;
    [Header("Quiz")]
    public Texture2D imageQuiz;
    public string trueAnswer;
    public string[] answers;
    [Header("Information")]
    public Texture2D informationImage;
    public string animalName;
    public string howToRecognize;
    public string facts;
}
