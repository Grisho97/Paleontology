using TMPro;
using UnityEngine;

namespace Teacher.StageFlow
{
    public class ExcavationStageController : GameState, IHelpable
    {
        [SerializeField] private GameObject excavationScreen;
        [SerializeField] private GameObject puzzleScreen;
        [SerializeField] private Mechanics.ClickInput clickInput;
        [SerializeField] private Mechanics.LayersSequence layersSequence;
        [SerializeField] private TMP_Text instruction;

        private void OnEnable()
        {
            layersSequence.Finished += Finish;
        }

        private void OnDisable()
        {
            layersSequence.Finished -= Finish;
        }

        public override void Enter()
        {
            puzzleScreen.SetActive(true);
            // Сначала включаем экран, чтобы Awake каждого слоя запомнил его ячейки.
            excavationScreen.SetActive(true);
            ResetExcavation();
            instruction.text = "Выберите инструмент и проводите по породе.";
            instruction.gameObject.SetActive(true);
        }

        public void Help()
        {
            layersSequence.CompleteAllLayers();
        }

        public void ResetExcavation()
        {
            layersSequence.ResetLayers();
            clickInput.Begin();
        }

        public override void Exit()
        {
            clickInput.enabled = false;
            excavationScreen.SetActive(false);
        }
    }
}
