using UnityEngine;

public class BoneConnector : MonoBehaviour
{
    public BoneConnector matchigPoint;
    public BoneMover parentBone{get; private set;}
    void Start()
    {
        parentBone = gameObject.GetComponentInParent<BoneMover>();
    }

    void Update()
    {
        
    }
}
