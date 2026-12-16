using System.Collections.Generic;
using UnityEngine;

namespace Teacher.StageFlow
{
    public class GameFlowController : MonoBehaviour
    {
        [SerializeField] private StartStageController startStage;
        [SerializeField] private ExcavationStageController excavationStage;
        [SerializeField] private AssemblyStageController assemblyStage;
        [SerializeField] private IdentificationPanel identificationPanel;
        [SerializeField] private AnimalInfoPanel animalInfoPanel;
        [SerializeField] private List<AnimalData> animals = new();

        private readonly List<AnimalData> remainingAnimals = new();
        private IGameState currentState;
        private AnimalData currentAnimal;

        private void OnEnable()
        {
            startStage.Finished += StartRound;
            excavationStage.Finished += StartAssembly;
            assemblyStage.Finished += StartIdentification;
            identificationPanel.Finished += ShowAnimalInfo;
            animalInfoPanel.Finished += StartRound;
        }

        private void OnDisable()
        {
            startStage.Finished -= StartRound;
            excavationStage.Finished -= StartAssembly;
            assemblyStage.Finished -= StartIdentification;
            identificationPanel.Finished -= ShowAnimalInfo;
            animalInfoPanel.Finished -= StartRound;
        }

        private void Start()
        {
            // В редакторе панели могут быть открыты для настройки.
            identificationPanel.Exit();
            animalInfoPanel.Exit();
            ChangeState(startStage);
        }

        private bool IsCurrentState(IGameState state)
        {
            return currentState == state;
        }

        private void ChangeState(IGameState nextState)
        {
            if (IsCurrentState(nextState))
                return;

            if (currentState != null)
                currentState.Exit();

            currentState = nextState;
            currentState.Enter();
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

                if (!identificationPanel.CanShow(animal))
                {
                    Debug.LogError("Количество кнопок викторины не совпадает с количеством ответов.", identificationPanel);
                    continue;
                }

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

        private void StartRound()
        {
            // Проверяем этап до выбора животного, чтобы не пропустить его при повторном нажатии.
            if (!IsCurrentState(startStage) && !IsCurrentState(animalInfoPanel))
                return;

            if (remainingAnimals.Count == 0)
                PrepareAnimalQueue();

            if (remainingAnimals.Count == 0)
            {
                Debug.LogError("Добавьте в Animals хотя бы одну заполненную карточку животного.", this);
                return;
            }

            currentAnimal = remainingAnimals[0];
            remainingAnimals.RemoveAt(0);
            assemblyStage.PrepareSkeleton(currentAnimal.SkeletonPrefab);
            ChangeState(excavationStage);
        }

        private void StartAssembly()
        {
            if (!IsCurrentState(excavationStage))
                return;

            ChangeState(assemblyStage);
        }

        private void StartIdentification()
        {
            if (!IsCurrentState(assemblyStage))
                return;

            identificationPanel.SetAnimal(currentAnimal);
            ChangeState(identificationPanel);
        }

        private void ShowAnimalInfo()
        {
            if (!IsCurrentState(identificationPanel))
                return;

            animalInfoPanel.SetAnimal(currentAnimal);
            ChangeState(animalInfoPanel);
        }
    }
}
