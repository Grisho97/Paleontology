using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Paleontology.Tracker
{
    // One transparent surface above the three layers handles mouse and touch alike.
    public class ClickInput : MonoBehaviour, IPointerDownHandler, IPointerUpHandler,
        IInitializePotentialDragHandler, IDragHandler
    {
        public ToolSelecter toolSelecter;
        public LayersSequence layersSequence;

        private readonly Dictionary<int, Vector2> previous = new();
        private readonly Dictionary<int, RectTransform> brushes = new();
        private readonly Stack<RectTransform> available = new();
        private RectTransform area;
        private LayerGridController current;

        private void Awake()
        {
            area = (RectTransform)transform;
            gameObject.AddComponent<Image>().color = Color.clear;
        }

        public void OnInitializePotentialDrag(PointerEventData data) => data.useDragThreshold = false;

        public void OnPointerDown(PointerEventData data)
        {
            if (data.button == PointerEventData.InputButton.Left)
                Dig(data);
        }

        public void OnDrag(PointerEventData data)
        {
            if (data.button == PointerEventData.InputButton.Left)
                Dig(data);
        }

        public void OnPointerUp(PointerEventData data)
        {
            if (previous.ContainsKey(data.pointerId))
                Dig(data);
            Release(data.pointerId);
        }

        private void Dig(PointerEventData data)
        {
            var layer = layersSequence.GetCurrentLayer();
            if (layer != current)
            {
                Clear();
                current = layer;
            }

            int id = data.pointerId;
            if (layer == null || !layer.Accepts(toolSelecter.GetPikedTool()) ||
                !RectTransformUtility.RectangleContainsScreenPoint(area, data.position, data.pressEventCamera))
            {
                Release(id);
                return;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(area, data.position, data.pressEventCamera, out var point);
            if (!previous.TryGetValue(id, out var from))
                from = point;
            previous[id] = point;

            if (!brushes.TryGetValue(id, out var brush))
            {
                brush = available.Count > 0 ? available.Pop() : Instantiate(layer.BrushPrefab, area);
                foreach (var graphic in brush.GetComponentsInChildren<Graphic>())
                    graphic.raycastTarget = false;
                brushes.Add(id, brush);
                brush.gameObject.SetActive(true);
            }
            brush.localPosition = point;
            layer.Dig(from, point, area);
            if (layer.isFinal)
                Clear();
        }

        private void Release(int id)
        {
            previous.Remove(id);
            if (brushes.TryGetValue(id, out var brush))
            {
                brush.gameObject.SetActive(false);
                brushes.Remove(id);
                available.Push(brush);
            }
        }

        public void Clear()
        {
            foreach (var brush in brushes.Values)
            {
                brush.gameObject.SetActive(false);
                available.Push(brush);
            }
            brushes.Clear();
            previous.Clear();
        }

        private void OnDisable() => Clear();
        private void OnApplicationFocus(bool focused)
        {
            if (!focused)
                Clear();
        }
    }
}
