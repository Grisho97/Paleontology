using UnityEngine;

namespace Teacher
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
        [SerializeField] private GameObject animalInfoScreen;

        private Stage currentStage = Stage.Start;

        private void OnEnable()
        {
            startStage.Finished += StartExcavation;
            excavationStage.Finished += StartAssembly;
            assemblyStage.Finished += StartIdentification;
            identificationPanel.Finished += ShowAnimalInfo;
        }

        private void OnDisable()
        {
            startStage.Finished -= StartExcavation;
            excavationStage.Finished -= StartAssembly;
            assemblyStage.Finished -= StartIdentification;
            identificationPanel.Finished -= ShowAnimalInfo;
        }

        private void Start()
        {
            identificationPanel.End();
            animalInfoScreen.SetActive(false);
            startStage.Begin();
        }

        private void StartExcavation()
        {
            if (currentStage != Stage.Start)
                return;

            currentStage = Stage.Excavation;
            startStage.End();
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
            identificationPanel.Begin();
        }

        private void ShowAnimalInfo()
        {
            if (currentStage != Stage.Identification)
                return;

            currentStage = Stage.AnimalInfo;
            identificationPanel.End();
            animalInfoScreen.SetActive(true);
        }
    }
}
