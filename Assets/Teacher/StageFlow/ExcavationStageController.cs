using System;
using TMPro;
using UnityEngine;

namespace Teacher.StageFlow
{
    public class ExcavationStageController : MonoBehaviour, IGameState
    {
        [SerializeField] private GameObject excavationScreen;
        [SerializeField] private GameObject puzzleScreen;
        [SerializeField] private Mechanics.ClickInput clickInput;
        [SerializeField] private Mechanics.LayersSequence layersSequence;
        [SerializeField] private TMP_Text instruction;

        public event Action Finished;

        private void OnEnable()
        {
            layersSequence.Finished += OnLayersFinished;
        }

        private void OnDisable()
        {
            layersSequence.Finished -= OnLayersFinished;
        }

        public void Enter()
        {
            puzzleScreen.SetActive(true);
            // Сначала включаем экран, чтобы Awake каждого слоя запомнил его ячейки.
            excavationScreen.SetActive(true);
            ResetExcavation();
            instruction.text = "Выберите инструмент и проводите по породе.";
            instruction.gameObject.SetActive(true);
        }

        public void ResetExcavation()
        {
            layersSequence.ResetLayers();
            clickInput.Begin();
        }

        public void Exit()
        {
            clickInput.enabled = false;
            excavationScreen.SetActive(false);
        }

        private void OnLayersFinished()
        {
            Finished?.Invoke();
        }
    }
}
