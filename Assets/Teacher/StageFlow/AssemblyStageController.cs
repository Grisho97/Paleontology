using Teacher.StageFlow.Mechanics;
using TMPro;
using UnityEngine;

namespace Teacher.StageFlow
{
    public class AssemblyStageController : GameState, IHelpable
    {
        [SerializeField] private RectTransform skeletonBoard;
        [SerializeField] private TMP_Text instruction;

        private PuzzleFinishController currentSkeleton;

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

        public override void Prepare(AnimalData animal)
        {
            DestroySkeleton();
            currentSkeleton = Instantiate(animal.SkeletonPrefab, skeletonBoard, false);
            if (isActiveAndEnabled)
                currentSkeleton.Finished += OnPuzzleFinished;
        }

        private void DestroySkeleton()
        {
            if (currentSkeleton == null)
                return;

            currentSkeleton.Finished -= OnPuzzleFinished;
            // Destroy удалит объект в конце кадра, поэтому сразу прячем старые кости.
            currentSkeleton.gameObject.SetActive(false);
            Destroy(currentSkeleton.gameObject);
            currentSkeleton = null;
        }

        public override void Enter()
        {
            currentSkeleton.SetMovementEnabled(true);
            instruction.text = "Перетащите части скелета, чтобы соединить их.";
        }

        public void Help()
        {
            instruction.text = "Специалист собирает скелет…";
            currentSkeleton.AssembleAll();
        }

        public override void Exit()
        {
            currentSkeleton.SetMovementEnabled(false);
        }

        private void OnPuzzleFinished()
        {
            instruction.text = "Скелет собран!";
            Finish();
        }
    }
}
