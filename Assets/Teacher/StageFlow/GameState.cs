using System;
using UnityEngine;

namespace Teacher.StageFlow
{
    public abstract class GameState : MonoBehaviour
    {
        public event Action Finished;

        public virtual bool CanPrepare(AnimalData animal)
        {
            return true;
        }

        // Этапы, которым нужны данные животного, готовятся до начала раскопки.
        public virtual void Prepare(AnimalData animal) { }

        public abstract void Enter();
        public abstract void Exit();

        // Выход возможен и без успеха, поэтому Exit не вызывает Finish.
        protected void Finish()
        {
            Finished?.Invoke();
        }
    }
}
