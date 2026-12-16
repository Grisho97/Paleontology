using System;
using UnityEngine;

namespace Teacher.StageFlow.Mechanics
{
    public class PuzzleFinishController : MonoBehaviour
    {
        private BoneMover[] bones;

        public bool CanMove { get; private set; }
        public bool IsFinished { get; private set; }
        public event Action Finished;

        private void Awake()
        {
            bones = GetComponentsInChildren<BoneMover>();
        }

        public void SetMovementEnabled(bool allowMovement)
        {
            CanMove = allowMovement && !IsFinished;
            if (CanMove)
                return;

            // Выход со сборки возможен до отпускания кнопки мыши.
            foreach (BoneMover bone in bones)
                bone.CancelDrag();
        }

        public void CheckCompletion(int connectedBones)
        {
            if (!CanMove || connectedBones != bones.Length)
                return;

            IsFinished = true;
            CanMove = false;
            Finished?.Invoke();
        }
    }
}
