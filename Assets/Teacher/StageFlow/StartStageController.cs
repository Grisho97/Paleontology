using System;
using UnityEngine;

namespace Teacher.StageFlow
{
    public class StartStageController : MonoBehaviour, IGameState
    {
        [SerializeField] private GameObject startScreen;

        public event Action Finished;

        public void Enter()
        {
            startScreen.SetActive(true);
        }

        // Этот метод вызывается кнопкой через On Click в Inspector.
        public void RequestStart()
        {
            Finished?.Invoke();
        }

        public void Exit()
        {
            startScreen.SetActive(false);
        }
    }
}
