using System;
using UnityEngine;
using UnityEngine.UI;

namespace Teacher.StageFlow.Mechanics
{
    public class LayerGridController : MonoBehaviour
    {
        [SerializeField] private int radius;
        [SerializeField, Range(1f, 100f)] private float autoClearPercent;
        [SerializeField] private RectTransform brushPrefab;
        [SerializeField] private RectTransform rawsParent;
        [SerializeField] private ExcavationTool pikedTool1;

        private RectTransform brush;
        private RawImage[] tiles;
        private int clearedTiles;

        public bool IsFinished { get; private set; }
        public event Action Finished;

        private void Awake()
        {
            tiles = GetComponentsInChildren<RawImage>(true);
            brush = Instantiate(brushPrefab, rawsParent);
            HideBrush();
        }

        public void ResetLayer()
        {
            clearedTiles = 0;
            IsFinished = false;
            foreach (RawImage tile in tiles)
            {
                tile.gameObject.SetActive(true);
            }

            HideBrush();
        }

        public void HideBrush()
        {
            brush.gameObject.SetActive(false);
        }

        public void OnClick(Vector2 position, ExcavationTool tool)
        {
            if (IsFinished || tool != pikedTool1)
                return;

            brush.position = position;
            brush.gameObject.SetActive(true);

            foreach (RawImage tile in tiles)
            {
                if (!tile.gameObject.activeSelf)
                    continue;

                Vector2 tilePosition = RectTransformUtility.WorldToScreenPoint(null, tile.rectTransform.position);
                if (Vector2.Distance(position, tilePosition) <= radius)
                {
                    tile.gameObject.SetActive(false);
                    clearedTiles++;
                }
            }

            if (tiles.Length > 0 && 100f * clearedTiles / tiles.Length >= autoClearPercent)
                CompleteLayer();
        }

        public void CompleteLayer()
        {
            if (IsFinished)
                return;

            IsFinished = true;
            foreach (RawImage tile in tiles)
                tile.gameObject.SetActive(false);

            HideBrush();
            Finished?.Invoke();
        }
    }
}
