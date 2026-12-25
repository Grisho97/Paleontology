using System;
using UnityEngine;

public class PuzzleStageController : GameStage, IHelpable
{
    BonesHolder bonesHolder;
    [SerializeField]
    RectTransform skeletonParent;
    RectTransform currentSkeleton;
    public override void PrepareAnimal(AnimalData data)
    {
        Debug.Log("PrepareAnimal");
        if(currentSkeleton != null)
        {
            bonesHolder.PuzzleStageFinal -= Finish;
            Destroy(currentSkeleton.gameObject);
        }
        currentSkeleton = Instantiate(data.prefab, skeletonParent);
        Debug.Log("{currentSkeleton.name}");
        bonesHolder = currentSkeleton.GetComponent<BonesHolder>();
        bonesHolder.PuzzleStageFinal += Finish;
    }
    void OnEnable()
    {
        
    }

    void OnDisable()
    {
        
    }

    public override void Exit()
    {
        Destroy(currentSkeleton.gameObject);
        bonesHolder.PuzzleStageFinal -= Finish;
        bonesHolder.isFinished = true;
        Debug.Log("Puzzle finished");
    }

    public override void Enter()
    {
       bonesHolder.InitializeFields();
    }

    public void Help()
    {
        bonesHolder.ShowConnectors();
    }
}
