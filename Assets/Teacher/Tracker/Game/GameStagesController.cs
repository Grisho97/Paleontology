using System;
using System.Collections.Generic;
using UnityEngine;

namespace Paleontology.Tracker
{
    public class GameStagesController : MonoBehaviour
    {
        [SerializeField]
        AnimalData animalData;
        [SerializeField]
        StartScreenContntroller startScreenContntroller;
        [SerializeField]
        ExcavationStageController excavationStageController;
        [SerializeField]
        PuzzleStageController puzzleStageController;
        [SerializeField]
        QuizStageController quizStageController;
        [SerializeField]
        InformationStageController informationStageController;
        void OnStartScreenStageEnded()
        {
            puzzleStageController.InitializeSkeletonPrefab(animalData.prefab);
            excavationStageController.Begin();
        }
        void OnExcavationStageFinal()
        {
            puzzleStageController.Begin();
        }
        void OnPuzzleStageFinale()
        {
            quizStageController.Begin(animalData);
        }
        void OnQuizStageEnded()
        {
            informationStageController.Begin(animalData);
        }
        void OnInformationStageEnded()
        {
            startScreenContntroller.Begin();
        }
        void Start()
        {
            startScreenContntroller.Begin();
        }
        void OnEnable()
        {
            startScreenContntroller.StartScreenStageEnded += OnStartScreenStageEnded;
            excavationStageController.ExcavationStageFinal += OnExcavationStageFinal;
            puzzleStageController.EndPuzzle += OnPuzzleStageFinale;
            quizStageController.QuizStageEnded += OnQuizStageEnded;
            informationStageController.InformationStageEnded += OnInformationStageEnded;
        }

        void OnDisable()
        {
            startScreenContntroller.StartScreenStageEnded -= OnStartScreenStageEnded;
            excavationStageController.ExcavationStageFinal -= OnExcavationStageFinal;
            puzzleStageController.EndPuzzle -= OnPuzzleStageFinale;
            quizStageController.QuizStageEnded -= OnQuizStageEnded;
            informationStageController.InformationStageEnded -= OnInformationStageEnded;
        }
    }
    public static class FisherYates
     {
        public static void Shuffle<T>(List<T> items)
        {
            if (items == null)
            throw new ArgumentNullException(nameof(items));
            for (int index = items.Count - 1; index > 0; index--)
            {
                int randomIndex = UnityEngine.Random.Range(0, index + 1);
                T item = items[index];
                items[index] = items[randomIndex];
                items[randomIndex] = item;
            }
        }
    }
}
