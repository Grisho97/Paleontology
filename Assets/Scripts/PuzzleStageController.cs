using System;
using UnityEngine;

public class PuzzleStageController : MonoBehaviour
{
    BonesHolder bonesHolder;
    [SerializeField]
    RectTransform skeletonPrefab;
    [SerializeField]
    RectTransform skeletonParent;
    RectTransform currentSkeleton;
    public event Action EndPuzzle;
    public void InitializeSkeletonPrefab()
    {
        if(currentSkeleton != null)
        {
            bonesHolder.PuzzleStageFinal -= End;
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
        bonesHolder.isFinished = true;
        Debug.Log("Puzzle finished");
        EndPuzzle.Invoke();
    }
    void OnEnable()
    {
        
    }

    void OnDisable()
    {
        
    }
}
