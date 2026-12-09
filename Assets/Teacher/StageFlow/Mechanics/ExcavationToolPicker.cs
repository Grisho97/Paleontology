using UnityEngine;
using UnityEngine.UI;

namespace Teacher.StageFlow.Mechanics
{
    public enum ExcavationTool
    {
        Empty,
        Brush,
        Shovel,
        Pickaxe
    }

    public class ExcavationToolPicker : MonoBehaviour
    {
        [SerializeField] private Button brushButton;
        [SerializeField] private Button shovelButton;
        [SerializeField] private Button pickaxeButton;

        public ExcavationTool SelectedTool { get; private set; } = ExcavationTool.Empty;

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
            SelectedTool = ExcavationTool.Empty;
        }

        private void SelectBrush()
        {
            SelectedTool = ExcavationTool.Brush;
        }

        private void SelectShovel()
        {
            SelectedTool = ExcavationTool.Shovel;
        }

        private void SelectPickaxe()
        {
            SelectedTool = ExcavationTool.Pickaxe;
        }
    }
}
