using System.Collections.Generic;
using UnityEngine;

namespace Teacher.StageFlow
{
    public class GameFlowController : MonoBehaviour
    {
        private enum Stage
        {
            Start,
            Excavation,
            Assembly,
            Identification,
            AnimalInfo
        }

        [SerializeField] private StartStageController startStage;
        [SerializeField] private ExcavationStageController excavationStage;
        [SerializeField] private AssemblyStageController assemblyStage;
        [SerializeField] private IdentificationPanel identificationPanel;
        [SerializeField] private AnimalInfoPanel animalInfoPanel;
        [SerializeField] private List<AnimalData> animals = new();

        private readonly List<AnimalData> remainingAnimals = new();
        private Stage currentStage = Stage.Start;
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
            identificationPanel.End();
            animalInfoPanel.End();
            startStage.Begin();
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
            if (currentStage != Stage.Start && currentStage != Stage.AnimalInfo)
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
            currentStage = Stage.Excavation;
            startStage.End();
            animalInfoPanel.End();
            assemblyStage.PrepareSkeleton(currentAnimal.SkeletonPrefab);
            excavationStage.Begin();
        }

        private void StartAssembly()
        {
            if (currentStage != Stage.Excavation)
                return;

            currentStage = Stage.Assembly;
            excavationStage.End();
            assemblyStage.Begin();
        }

        private void StartIdentification()
        {
            if (currentStage != Stage.Assembly)
                return;

            currentStage = Stage.Identification;
            assemblyStage.End();
            identificationPanel.Begin(currentAnimal);
        }

        private void ShowAnimalInfo()
        {
            if (currentStage != Stage.Identification)
                return;

            currentStage = Stage.AnimalInfo;
            identificationPanel.End();
            animalInfoPanel.Begin(currentAnimal);
        }
    }
}
