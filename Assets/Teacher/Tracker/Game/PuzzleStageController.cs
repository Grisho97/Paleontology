using System;
using UnityEngine;

namespace Paleontology.Tracker
{
    public class PuzzleStageController : MonoBehaviour
    {
        BonesHolder bonesHolder;
        [SerializeField]
        RectTransform skeletonParent;
        RectTransform currentSkeleton;
        public event Action EndPuzzle;
        public void InitializeSkeletonPrefab(RectTransform skeletonPrefab)
        {
            if(currentSkeleton != null)
            {
                bonesHolder.PuzzleStageFinal -= End;
                currentSkeleton.gameObject.SetActive(false);
                Destroy(currentSkeleton.gameObject);
            }
            currentSkeleton = Instantiate(skeletonPrefab, skeletonParent);
            bonesHolder = currentSkeleton.GetComponent<BonesHolder>();
            bonesHolder.PuzzleStageFinal += End;
        }
        public void Begin()
        {
            bonesHolder.InitializeFields();
        }
        public void End()
        {
            EndPuzzle.Invoke();
        }
    }
}
