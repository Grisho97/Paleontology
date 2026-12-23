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

        private readonly List<AnimalData> remainingAnimals = new();
        private GameState currentState;
        private AnimalData currentAnimal;

        private void OnEnable()
        {
            if (idleTimer == null)
            {
                Debug.LogError("Назначьте компонент Idle Timer в Game Flow Controller.", this);
                enabled = false;
                return;
            }

            idleTimer.IdleTimeout += ReturnToStart;
            idleTimer.enabled = currentState != null && currentState != startStage;

            if (currentState != null)
                currentState.Finished += NextState;
        }

        private void OnDisable()
        {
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

#if UNITY_EDITOR
        private void Update()
        {
            if (currentState == null || currentState == startStage)
                return;

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                ReturnToStart();
        }
#endif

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
