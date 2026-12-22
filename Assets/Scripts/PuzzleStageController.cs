using System;
using UnityEngine;

public class PuzzleStageController : GameStage
{
    BonesHolder bonesHolder;
    [SerializeField]
    RectTransform skeletonParent;
    RectTransform currentSkeleton;
    public void InitializeSkeletonPrefab(RectTransform skeletonPrefab)
    {
        if(currentSkeleton != null)
        {
            bonesHolder.PuzzleStageFinal -= Exit;
            Destroy(currentSkeleton.gameObject);
        }
        currentSkeleton = Instantiate(skeletonPrefab, skeletonParent);
        bonesHolder = currentSkeleton.GetComponent<BonesHolder>();
        bonesHolder.PuzzleStageFinal += Exit;
    }
    void OnEnable()
    {
        
    }

    void OnDisable()
    {
        
    }

    public override void Exit()
    {
        bonesHolder.isFinished = true;
        Debug.Log("Puzzle finished");
    }

    public override void Enter()
    {
       bonesHolder.InitializeFields();
    }
}
