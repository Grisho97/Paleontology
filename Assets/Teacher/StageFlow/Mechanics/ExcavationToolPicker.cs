using UnityEngine;
using UnityEngine.UI;

namespace Teacher
{
    public class ExcavationToolPicker : MonoBehaviour
    {
        [SerializeField] private Button brushButton;
        [SerializeField] private Button shovelButton;
        [SerializeField] private Button pickaxeButton;

        public PikedTool SelectedTool { get; private set; } = PikedTool.Empty;

        private void OnEnable()
        {
            brushButton.onClick.AddListener(SelectBrush);
            shovelButton.onClick.AddListener(SelectShovel);
            pickaxeButton.onClick.AddListener(SelectPickaxe);
        }

        private void OnDisable()
        {
            brushButton.onClick.RemoveListener(SelectBrush);
            shovelButton.onClick.RemoveListener(SelectShovel);
            pickaxeButton.onClick.RemoveListener(SelectPickaxe);
        }

        public void ClearSelection()
        {
            SelectedTool = PikedTool.Empty;
        }

        private void SelectBrush()
        {
            SelectedTool = PikedTool.Brush;
        }

        private void SelectShovel()
        {
            SelectedTool = PikedTool.Shovel;
        }

        private void SelectPickaxe()
        {
            SelectedTool = PikedTool.Pickaxe;
        }
    }
}
