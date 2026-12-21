using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameStagesController : MonoBehaviour
{
    [SerializeField]
    List<AnimalData> animalDatas = new();
    List<AnimalData> currentAnimalDatas = new();
    AnimalData animalData;
    [SerializeField]
    List<GameStage> gameStages;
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
    GameStage currentStage;
    void InitializeAnimal()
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
        foreach(GameStage el in gameStages)
        {
            el.PrepareAnimal(animalData);
        }
        puzzleStageController.InitializeSkeletonPrefab(animalData.prefab);
        ChangeStage(excavationStageController);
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
        startScreenContntroller.Enter();
    }
    void Restart()
    {
        
    }
    void NextStage()
    {
        int nextIndex = gameStages.IndexOf(currentStage) + 1;
        if(nextIndex >= gameStages.Count())
        {
            InitializeAnimal();
        }
        else
        {
            ChangeStage(gameStages[nextIndex]);
        }
    }
    void ChangeStage(GameStage next)
    {
        currentStage.Finished -= NextStage;
        next.Finished += NextStage;
        currentStage.Exit();
        currentStage = next;
        next.Enter();
    }
    void Update()
    {
        if(Keyboard.current.escapeKey.wasPressedThisFrame == true)
        {
            Restart();
        }
    }
    void Start()
    {
        currentStage = gameStages[0];
        gameStages[0].Enter();
    }
    void OnEnable()
    {
        startScreenContntroller.Finished += InitializeAnimal;
        excavationStageController.Finished += OnExcavationStageFinal;
        puzzleStageController.EndPuzzle += OnPuzzleStageFinale;
        quizStageController.QuizStageEnded += OnQuizStageEnded;
        informationStageController.InformationStageEnded += () => ChangeStage(startScreenContntroller);
    }

    void OnDisable()
    {
        startScreenContntroller.Finished -= InitializeAnimal;
        excavationStageController.Finished -= OnExcavationStageFinal;
        puzzleStageController.EndPuzzle -= OnPuzzleStageFinale;
        quizStageController.QuizStageEnded -= OnQuizStageEnded;
        informationStageController.InformationStageEnded -= OnInformationStageEnded;
    }
}