using UnityEngine;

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
    void OnStartScreenStageEnded()
    {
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
    void Start()
    {
        startScreenContntroller.Begin();
    }
    void OnEnable()
    {
        startScreenContntroller.StartScreenStageEnded += OnStartScreenStageEnded;
        excavationStageController.ExcavationStageFinal += OnExcavationStageFinal;
        puzzleStageController.EndPuzzle += OnPuzzleStageFinale;
    }

    void OnDisable()
    {
        startScreenContntroller.StartScreenStageEnded -= OnStartScreenStageEnded;
        excavationStageController.ExcavationStageFinal -= OnExcavationStageFinal;
        puzzleStageController.EndPuzzle -= OnPuzzleStageFinale;
    }
}
