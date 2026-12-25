using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Teacher.StageFlow
{
    public class GameFlowController : MonoBehaviour
    {
        [SerializeField] private GameState startStage;
        [SerializeField] private List<GameState> roundStates = new();
        [SerializeField] private List<AnimalData> animals = new();
        [SerializeField] private IdleTimer idleTimer;
        [SerializeField] private GameObject helpButton;
        [SerializeField, Min(1f)] private float helpDelay = 40f;

        private float stageTime;
        private bool waitingForHelp;
        private readonly List<AnimalData> remainingAnimals = new();
        private GameState currentState;
        private AnimalData currentAnimal;

        private void OnEnable()
        {
            if (idleTimer == null || helpButton == null)
            {
                Debug.LogError("Назначьте Idle Timer и Help Button в Game Flow Controller.", this);
                enabled = false;
                return;
            }

            idleTimer.IdleTimeout += ReturnToStart;
            idleTimer.enabled = currentState != null && currentState != startStage;

            if (currentState != null)
            {
                currentState.Finished += NextState;
                ResetHelp();
            }
        }

        private void OnDisable()
        {
            if (helpButton != null)
                helpButton.SetActive(false);

            if (idleTimer != null)
            {
                idleTimer.IdleTimeout -= ReturnToStart;
                idleTimer.enabled = false;
            }

            if (currentState != null)
                currentState.Finished -= NextState;
        }

        private void Start()
        {
            if (HasValidStates())
                ChangeState(startStage);
        }

        private bool HasValidStates()
        {
            if (startStage == null || roundStates.Count == 0)
            {
                Debug.LogError("Назначьте Start Stage и добавьте этапы в Round States.", this);
                return false;
            }

            for (int i = 0; i < roundStates.Count; i++)
            {
                GameState state = roundStates[i];
                if (state == null || state == startStage || roundStates.IndexOf(state) != i)
                {
                    Debug.LogError($"Проверьте Round States [{i}]. Нужен этап без повторов и без старта.", this);
                    return false;
                }
            }

            return true;
        }

        private void Update()
        {
#if UNITY_EDITOR
            if (currentState != null && currentState != startStage &&
                Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                ReturnToStart();
                return;
            }
#endif
            if (!waitingForHelp)
                return;

            // Считаем время этапа, даже когда посетитель активно играет.
            stageTime += Time.unscaledDeltaTime;
            if (stageTime >= helpDelay)
            {
                waitingForHelp = false;
                helpButton.SetActive(true);
            }
        }

        private void ResetHelp()
        {
            helpButton.SetActive(false);
            stageTime = 0f;
            waitingForHelp = currentState is IHelpable;
        }

        public void RequestHelp()
        {
            if (!helpButton.activeInHierarchy)
                return;

            if (currentState is IHelpable helpable)
            {
                helpButton.SetActive(false);
                helpable.Help();
            }
        }

        private void ReturnToStart()
        {
            ChangeState(startStage);
        }

        private void ChangeState(GameState nextState)
        {
            if (currentState != null)
            {
                currentState.Finished -= NextState;
                currentState.Exit();
            }

            currentState = nextState;
            ResetHelp();
            idleTimer.enabled = currentState != startStage;
            currentState.Finished += NextState;
            currentState.Enter();
        }

        private void NextState()
        {
            int nextIndex = roundStates.IndexOf(currentState) + 1;
            if (currentState == startStage || nextIndex == roundStates.Count)
            {
                StartRound();
                return;
            }

            ChangeState(roundStates[nextIndex]);
        }

        private void StartRound()
        {
            if (remainingAnimals.Count == 0)
                PrepareAnimalQueue();

            if (remainingAnimals.Count == 0)
            {
                Debug.LogError("Добавьте в Animals хотя бы одну заполненную карточку животного.", this);
                return;
            }

            currentAnimal = remainingAnimals[0];
            remainingAnimals.RemoveAt(0);

            // Скелет должен быть на поле уже под первым слоем породы.
            foreach (GameState state in roundStates)
                state.Prepare(currentAnimal);

            ChangeState(roundStates[0]);
        }

        private void PrepareAnimalQueue()
        {
            // Перемешиваем копию, чтобы сохранить список в Inspector.
            foreach (AnimalData animal in animals)
            {
                if (animal == null)
                {
                    Debug.LogWarning("В списке Animals есть пустой элемент.", this);
                    continue;
                }

                if (!animal.IsValid())
                {
                    Debug.LogWarning($"В карточке «{animal.name}» есть незаполненные поля.", animal);
                    continue;
                }

                if (!CanStartRound(animal))
                    continue;

                if (!remainingAnimals.Contains(animal))
                    remainingAnimals.Add(animal);
            }

            FisherYates.Shuffle(remainingAnimals);

            // На границе двух кругов тоже показываем другую находку, если есть выбор.
            if (remainingAnimals.Count > 1 && remainingAnimals[0] == currentAnimal)
            {
                int index = Random.Range(1, remainingAnimals.Count);
                remainingAnimals[0] = remainingAnimals[index];
                remainingAnimals[index] = currentAnimal;
            }
        }

        private bool CanStartRound(AnimalData animal)
        {
            foreach (GameState state in roundStates)
            {
                if (!state.CanPrepare(animal))
                    return false;
            }

            return true;
        }
    }
}
