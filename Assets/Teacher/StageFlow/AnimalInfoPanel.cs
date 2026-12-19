using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Teacher.StageFlow
{
    public class AnimalInfoPanel : GameState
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

        private void OnEnable()
        {
            continueButton.onClick.AddListener(Finish);
        }

        private void OnDisable()
        {
            continueButton.onClick.RemoveListener(Finish);
        }

        public override void Prepare(AnimalData data)
        {
            animal = data;
        }

        public override void Enter()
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

        public override void Exit()
        {
            gameObject.SetActive(false);
        }
    }
}
