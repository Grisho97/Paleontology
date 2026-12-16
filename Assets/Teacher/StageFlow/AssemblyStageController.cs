using System;
using Teacher.StageFlow.Mechanics;
using TMPro;
using UnityEngine;

namespace Teacher.StageFlow
{
    public class AssemblyStageController : MonoBehaviour, IGameState
    {
        [SerializeField] private RectTransform skeletonBoard;
        [SerializeField] private TMP_Text instruction;

        private PuzzleFinishController currentSkeleton;

        public event Action Finished;

        private void OnEnable()
        {
            if (currentSkeleton != null)
                currentSkeleton.Finished += OnPuzzleFinished;
        }

        private void OnDisable()
        {
            if (currentSkeleton != null)
                currentSkeleton.Finished -= OnPuzzleFinished;
        }

        public void PrepareSkeleton(PuzzleFinishController skeletonPrefab)
        {
            if (currentSkeleton != null)
            {
                currentSkeleton.Finished -= OnPuzzleFinished;
                // Destroy happens at the end of the frame. Hide the old bones immediately.
                currentSkeleton.gameObject.SetActive(false);
                Destroy(currentSkeleton.gameObject);
            }

            currentSkeleton = Instantiate(skeletonPrefab, skeletonBoard, false);
            if (isActiveAndEnabled)
                currentSkeleton.Finished += OnPuzzleFinished;
        }

        public void Enter()
        {
            currentSkeleton.SetMovementEnabled(true);
            instruction.text = "Перетащите части скелета, чтобы соединить их.";
        }

        public void Exit()
        {
            currentSkeleton.SetMovementEnabled(false);
        }

        private void OnPuzzleFinished()
        {
            instruction.text = "Скелет собран!";
            Finished?.Invoke();
        }
    }
}
