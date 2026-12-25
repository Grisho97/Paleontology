using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameStagesController : MonoBehaviour
{
    [SerializeField]
    List<AnimalData> animalDatas = new();
    List<AnimalData> currentAnimalDatas = new();
    AnimalData animalData;
    [SerializeField]
    List<GameStage> gameStages;
    [SerializeField]
    TimeoutMode timeoutMode;
    GameStage currentStage;
    [SerializeField]
    Button helpButton;
    [SerializeField]
    HelperTime helperTime;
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
    }
    void Restart()
    {
        if(currentStage == gameStages[0])
        return;
        ChangeStage(gameStages[0]);
        InitializeAnimal();
    }
    void NextStage()
    {
        int nextIndex = gameStages.IndexOf(currentStage) + 1;
        if(nextIndex >= gameStages.Count())
        {
            nextIndex = 1;
            InitializeAnimal();
        }
        ChangeStage(gameStages[nextIndex]);
    }
    void ChangeStage(GameStage next)
    {
        next.Finished += NextStage;
        currentStage.Finished -= NextStage;
        currentStage.Exit();
        currentStage = next;
        next.Enter();
        HideHelp();
    }
    void Help()
    {
        if(currentStage is IHelpable helpable)
        {
            helpable.Help();
        }
    }
    void HideHelp()
    {
        helpButton.onClick.RemoveAllListeners();
        helpButton.gameObject.SetActive(false);
        helperTime.ResetHelperTime();
    }
    void ShowHelp()
    {
        if(currentStage is not IHelpable)
        return;
        helpButton.gameObject.SetActive(true);
        helpButton.onClick.AddListener(Help);
    }
    void Start()
    {
        currentStage = gameStages[0];
        gameStages[0].Enter();
        gameStages[0].Finished += NextStage;
        InitializeAnimal();
    }
    void OnEnable()
    {

        timeoutMode.Timeout += Restart;
        helperTime.TimeToHelp += ShowHelp;
    }

    void OnDisable()
    {
        timeoutMode.Timeout -= Restart;
        helperTime.TimeToHelp -= ShowHelp;
    }
}