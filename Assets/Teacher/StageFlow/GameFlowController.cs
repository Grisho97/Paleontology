using System;
using UnityEngine;

namespace Teacher
{
    [Serializable]
    public class AnimalRoundData
    {
        public PuzzleFinishController SkeletonPrefab;
        public Texture2D Illustration;
        public string AnimalName;
        public string ScientificName;
        [TextArea] public string Description;
        [TextArea] public string Habitat;
        [TextArea] public string Diet;
        [TextArea] public string DistinctiveFeature;
    }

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
        [SerializeField] private AnimalRoundData animal;

        private Stage currentStage = Stage.Start;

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

            currentStage = Stage.Excavation;
            startStage.End();
            animalInfoPanel.End();
            assemblyStage.PrepareSkeleton(animal.SkeletonPrefab);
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
            animalInfoPanel.Begin(animal);
        }
    }
}
