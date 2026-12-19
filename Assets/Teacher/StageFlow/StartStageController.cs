using UnityEngine;

namespace Teacher.StageFlow
{
    public class StartStageController : GameState
    {
        [SerializeField] private GameObject startScreen;
        [SerializeField] private GameObject puzzleScreen;
        [SerializeField] private GameObject instruction;

        public override void Enter()
        {
            puzzleScreen.SetActive(false);
            instruction.SetActive(false);
            startScreen.SetActive(true);
        }

        // Этот метод вызывается кнопкой через On Click в Inspector.
        public void RequestStart()
        {
            Finish();
        }

        public override void Exit()
        {
            startScreen.SetActive(false);
        }
    }
}
