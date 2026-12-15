using System;
using UnityEngine;
using UnityEngine.UI;

namespace Paleontology.Tracker
{
    public class LayerGridController : MonoBehaviour
    {
        [SerializeField] private int radius;
        [SerializeField, Range(1f, 100f)] private float autoClearPercent;
        [SerializeField] private RectTransform brushPrefab;
        [SerializeField] private PikedTool pikedTool1;

        private RawImage[] cells;
        private int removed;
        public bool isFinal { get; private set; }
        public RectTransform BrushPrefab => brushPrefab;
        public event Action LayerFinished;

        private void Awake() => cells = GetComponentsInChildren<RawImage>(true);

        public bool Accepts(PikedTool tool) => !isFinal && tool == pikedTool1;

        public void ResetLayer()
        {
            isFinal = false;
            removed = 0;
            foreach (var cell in cells)
                cell.gameObject.SetActive(true);
        }

        public void Dig(Vector2 from, Vector2 to, RectTransform area)
        {
            // Measure distance to the whole stroke so fast movement leaves no gaps.
            Vector2 stroke = to - from;
            float lengthSquared = stroke.sqrMagnitude;
            foreach (var cell in cells)
            {
                if (!cell.gameObject.activeSelf)
                    continue;
                Vector2 center = area.InverseTransformPoint(cell.rectTransform.position);
                float t = lengthSquared == 0 ? 0 : Mathf.Clamp01(Vector2.Dot(center - from, stroke) / lengthSquared);
                Vector2 nearest = from + t * stroke;
                if ((center - nearest).sqrMagnitude <= radius * radius)
                {
                    cell.gameObject.SetActive(false);
                    removed++;
                }
            }

            if (cells.Length == 0 || removed * 100f < cells.Length * autoClearPercent)
                return;
            isFinal = true;
            foreach (var cell in cells)
                cell.gameObject.SetActive(false);
            LayerFinished?.Invoke();
        }
    }
}
