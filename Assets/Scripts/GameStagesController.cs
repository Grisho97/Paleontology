using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStagesController : MonoBehaviour
{
    [SerializeField]
    List<AnimalData> animalDatas = new();
    List<AnimalData> currentAnimalDatas = new();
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
        if(currentAnimalDatas.Count == 0)
        {
            foreach(AnimalData el in animalDatas)
            {
                currentAnimalDatas.Add(el);
            }
            FisherYates.Shuffle(currentAnimalDatas);
        }
        animalData = currentAnimalDatas[0];
        currentAnimalDatas.RemoveAt(0);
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