using System;
using UnityEngine;

namespace Paleontology.Tracker
{
    public class BonesHolder : MonoBehaviour
    {
        [SerializeField] private float matchRadius = 60f;
        [SerializeField] private BoneMover[] boneMovers;
        private bool finished;
        public event Action PuzzleStageFinal;

        public void InitializeFields()
        {
            finished = false;
            foreach (var bone in boneMovers)
            {
                bone.SetIsCanMove(true);
                bone.matchRadiusLocal = matchRadius;
            }
        }

        private void OnAnyBoneConnected(int count)
        {
            if (finished || count != boneMovers.Length)
                return;
            finished = true;
            foreach (var bone in boneMovers)
                bone.SetIsCanMove(false);
            PuzzleStageFinal?.Invoke();
        }

        private void OnEnable()
        {
            foreach (var bone in boneMovers)
                bone.AnyBoneConnected += OnAnyBoneConnected;
        }

        private void OnDisable()
        {
            foreach (var bone in boneMovers)
                bone.AnyBoneConnected -= OnAnyBoneConnected;
        }
    }
}
