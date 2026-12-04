using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStagesController : MonoBehaviour
{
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
        puzzleStageController.InitializeSkeletonPrefab();
        excavationStageController.Begin();
    }
    void OnExcavationStageFinal()
    {
        puzzleStageController.Begin();
    }
    void OnPuzzleStageFinale()
    {
        quizStageController.Begin();
    }
    void OnQuizStageEnded()
    {
        informationStageController.Begin();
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
