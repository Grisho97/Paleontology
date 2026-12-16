using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Teacher.StageFlow
{
    public class AnimalInfoPanel : MonoBehaviour, IGameState
    {
        [SerializeField] private TMP_Text animalName;
        [SerializeField] private TMP_Text scientificName;
        [SerializeField] private RawImage illustration;
        [SerializeField] private TMP_Text description;
        [SerializeField] private TMP_Text habitat;
        [SerializeField] private TMP_Text diet;
        [SerializeField] private TMP_Text distinctiveFeature;
        [SerializeField] private Button continueButton;

        private AnimalData animal;

        public event Action Finished;

        private void OnEnable()
        {
            continueButton.onClick.AddListener(ContinueRound);
        }

        private void OnDisable()
        {
            continueButton.onClick.RemoveListener(ContinueRound);
        }

        public void SetAnimal(AnimalData data)
        {
            animal = data;
        }

        public void Enter()
        {
            animalName.text = animal.AnimalName;
            scientificName.text = animal.ScientificName;
            illustration.texture = animal.Illustration;
            description.text = animal.Description;
            habitat.text = animal.Habitat;
            diet.text = animal.Diet;
            distinctiveFeature.text = animal.DistinctiveFeature;
            gameObject.SetActive(true);
        }

        public void Exit()
        {
            gameObject.SetActive(false);
        }

        private void ContinueRound()
        {
            Finished?.Invoke();
        }
    }
}
