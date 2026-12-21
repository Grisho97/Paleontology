using System;
using UnityEngine;

public abstract class GameStage : MonoBehaviour
{
    public virtual void PrepareAnimal(AnimalData data)
    {
        
    }
    public abstract void Exit();
    public abstract void Enter();
    protected void Finish()
    {
        Finished.Invoke();
    }
    public event Action Finished;
}
