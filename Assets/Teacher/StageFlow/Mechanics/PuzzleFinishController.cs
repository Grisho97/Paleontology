using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Teacher.StageFlow.Mechanics
{
    public class PuzzleFinishController : MonoBehaviour
    {
        private const float AssemblyDuration = 0.7f;
        private const float PreviewDuration = 1f;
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
            StopAllCoroutines();
            foreach (BoneMover bone in bones)
                bone.CancelDrag();
        }

        public void CheckCompletion(int connectedBones)
        {
            if (!CanMove || connectedBones != bones.Length)
                return;

            FinishPuzzle();
        }

        public void AssembleAll()
        {
            if (!CanMove)
                return;

            SetMovementEnabled(false);
            var allBones = new List<BoneMover>(bones);
            foreach (BoneMover bone in bones)
                bone.BeginAssembly(allBones);

            StartCoroutine(AnimateAssembly());
        }

        private IEnumerator AnimateAssembly()
        {
            float elapsed = 0f;
            while (elapsed < AssemblyDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.SmoothStep(0f, 1f, elapsed / AssemblyDuration);
                // Каждую кость двигаем один раз, даже если игрок уже собрал группу.
                foreach (BoneMover bone in bones)
                    bone.MoveToAssemblyPosition(progress);
                yield return null;
            }

            yield return new WaitForSecondsRealtime(PreviewDuration);
            FinishPuzzle();
        }

        private void FinishPuzzle()
        {
            if (IsFinished)
                return;

            IsFinished = true;
            CanMove = false;
            Finished?.Invoke();
        }
    }
}
