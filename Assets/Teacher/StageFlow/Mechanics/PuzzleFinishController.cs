using System;
using UnityEngine;

namespace Teacher.StageFlow.Mechanics
{
    public class PuzzleFinishController : MonoBehaviour
    {
        private int totalBones;

        public bool CanMove { get; private set; }
        public bool IsFinished { get; private set; }
        public event Action Finished;

        private void Awake()
        {
            totalBones = GetComponentsInChildren<BoneMover>().Length;
        }

        public void SetMovementEnabled(bool allowMovement)
        {
            CanMove = allowMovement && !IsFinished;
        }

        public void CheckCompletion(int connectedBones)
        {
            if (!CanMove || connectedBones != totalBones)
                return;

            IsFinished = true;
            CanMove = false;
            Finished?.Invoke();
        }
    }
}
