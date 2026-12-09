using System.Collections.Generic;
using Teacher.StageFlow.Mechanics;
using UnityEngine;

namespace Teacher.StageFlow
{
    [CreateAssetMenu(fileName = "AnimalData", menuName = "Палеонтолог/Карточка животного")]
    public class AnimalData : ScriptableObject
    {
        [Header("Информация о животном")]
        [SerializeField] private string animalName;
        [SerializeField] private string scientificName;
        [SerializeField] private Texture2D illustration;
        [SerializeField, TextArea] private string description;
        [SerializeField, TextArea] private string habitat;
        [SerializeField, TextArea] private string diet;
        [SerializeField, TextArea] private string distinctiveFeature;

        [Header("Викторина")]
        [SerializeField] private string question;
        [SerializeField] private string[] answers = { "", "", "" };
        [SerializeField, Range(0, 2)] private int correctAnswerIndex;
        [SerializeField, TextArea] private string hint;

        [Header("Сборка")]
        [SerializeField] private PuzzleFinishController skeletonPrefab;

        public string AnimalName => animalName;
        public string ScientificName => scientificName;
        public Texture2D Illustration => illustration;
        public string Description => description;
        public string Habitat => habitat;
        public string Diet => diet;
        public string DistinctiveFeature => distinctiveFeature;
        public string Question => question;
        public IReadOnlyList<string> Answers => answers;
        public int CorrectAnswerIndex => correctAnswerIndex;
        public string Hint => hint;
        public PuzzleFinishController SkeletonPrefab => skeletonPrefab;
    }
}
