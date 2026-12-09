using UnityEngine;
using UnityEngine.InputSystem;

namespace Teacher.StageFlow.Mechanics
{
    public class ClickInput : MonoBehaviour
    {
        [SerializeField] private ExcavationToolPicker toolSelecter;
        [SerializeField] private LayersSequence layersSequence;

        public void Begin()
        {
            toolSelecter.ClearSelection();
            enabled = true;
        }

        private void Update()
        {
            LayerGridController layer = layersSequence.GetCurrentLayer();
            Mouse mouse = Mouse.current;
            if (layer == null || !layer.isActiveAndEnabled || mouse == null)
                return;

            if (mouse.leftButton.isPressed || mouse.leftButton.wasPressedThisFrame)
            {
                layer.OnClick(mouse.position.ReadValue(), toolSelecter.SelectedTool);
            }
            else
            {
                layer.HideBrush();
            }
        }
    }
}
