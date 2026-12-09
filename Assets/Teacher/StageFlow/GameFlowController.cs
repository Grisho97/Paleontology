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
        [SerializeField] private AnimalData animal;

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

        private void StartRound()
        {
            if (currentStage != Stage.Start && currentStage != Stage.AnimalInfo)
                return;

            if (animal == null || animal.SkeletonPrefab == null)
            {
                Debug.LogError("Назначьте карточку животного с префабом скелета.", this);
                return;
            }

            if (!identificationPanel.CanShow(animal))
            {
                Debug.LogError("Проверьте варианты ответа в карточке и номер правильного ответа.", animal);
                return;
            }

            currentAnimal = animal;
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
