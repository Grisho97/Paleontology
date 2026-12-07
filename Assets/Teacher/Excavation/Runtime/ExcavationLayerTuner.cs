using UnityEngine;
using UnityEngine.UI;

namespace Paleontology.Teacher
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RockExcavationVisual))]
    public sealed class ExcavationLayerTuner : BaseMeshEffect
    {
        [SerializeField, Tooltip("Положение слоя относительно его якорей на Canvas.")]
        private Vector2 layerPosition;

        [SerializeField, Tooltip("Ширина и высота слоя в единицах Canvas.")]
        private Vector2 layerSize = new Vector2(1260f, 840f);

        [SerializeField, Min(1f), Tooltip("Желаемая сторона ячейки. Сетка делит слой на равные ячейки без зазоров.")]
        private float cellSize = 70f;

        [SerializeField, Min(0f), Tooltip("Глубина неровностей по внешнему краю в Play Mode. При 0 край прямой.")]
        private float edgeRoughness = 9f;

        public Vector2 LayerPosition => layerPosition;
        public Vector2 LayerSize => layerSize;
        public float CellSize => cellSize;

#if UNITY_EDITOR
        protected override void Reset()
        {
            base.Reset();
            if (!(transform.parent is RectTransform layer))
                return;

            layerPosition = layer.anchoredPosition;
            layerSize = layer.rect.size;
            foreach (Transform child in layer)
            {
                if (!child.TryGetComponent(out RawImage cell) || cell.uvRect.width <= 0f || cell.uvRect.height <= 0f)
                    continue;

                float cellWidth = layerSize.x * cell.uvRect.width;
                float cellHeight = layerSize.y * cell.uvRect.height;
                cellSize = Mathf.Max(1f, (cellWidth + cellHeight) * 0.5f);
                break;
            }
        }
#endif

        public override void ModifyMesh(VertexHelper mesh)
        {
            if (!IsActive() || !Application.IsPlaying(gameObject) || !(edgeRoughness > 0f) || mesh.currentVertCount != 4)
                return;

            UIVertex bottomLeft = default;
            UIVertex topLeft = default;
            UIVertex topRight = default;
            UIVertex bottomRight = default;
            mesh.PopulateUIVertex(ref bottomLeft, 0);
            mesh.PopulateUIVertex(ref topLeft, 1);
            mesh.PopulateUIVertex(ref topRight, 2);
            mesh.PopulateUIVertex(ref bottomRight, 3);

            float width = topRight.position.x - bottomLeft.position.x;
            float height = topRight.position.y - bottomLeft.position.y;
            if (!(width > 0f) || !(height > 0f))
                return;

            int columns = Mathf.Clamp(Mathf.CeilToInt(width / 28f), 2, 64);
            int rows = Mathf.Clamp(Mathf.CeilToInt(height / 28f), 2, 64);
            float stepX = width / columns;
            float stepY = height / rows;
            // Сдвиг меньше шага сетки сохраняет порядок вершин у края.
            float insetX = Mathf.Min(edgeRoughness, 0.37f * Mathf.Min(stepX, cellSize));
            float insetY = Mathf.Min(edgeRoughness, 0.37f * Mathf.Min(stepY, cellSize));
            if (!(insetX > 0f) || !(insetY > 0f))
                return;

            mesh.Clear();
            for (int row = 0; row <= rows; row++)
            {
                for (int column = 0; column <= columns; column++)
                {
                    float x = column * stepX;
                    float y = row * stepY;
                    if (column == 0)
                        x += EdgeNoise(y, 4.2f) * insetX;
                    else if (column == columns)
                        x -= EdgeNoise(y, 16.8f) * insetX;

                    if (row == 0)
                        y += EdgeNoise(column * stepX, 8.6f) * insetY;
                    else if (row == rows)
                        y -= EdgeNoise(column * stepX, 21.3f) * insetY;

                    UIVertex vertex = bottomLeft;
                    vertex.position = bottomLeft.position + new Vector3(x, y, 0f);
                    // Берём UV из исходной позиции на слое, чтобы маска раскопки совпадала с ячейками.
                    float u = x / width;
                    float v = y / height;
                    Vector4 bottomUV = Vector4.Lerp(bottomLeft.uv0, bottomRight.uv0, u);
                    Vector4 topUV = Vector4.Lerp(topLeft.uv0, topRight.uv0, u);
                    vertex.uv0 = Vector4.Lerp(bottomUV, topUV, v);
                    mesh.AddVert(vertex);
                }
            }

            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    int lowerLeft = row * (columns + 1) + column;
                    int upperLeft = lowerLeft + columns + 1;
                    mesh.AddTriangle(lowerLeft, upperLeft, upperLeft + 1);
                    mesh.AddTriangle(upperLeft + 1, lowerLeft + 1, lowerLeft);
                }
            }
        }

        private static float EdgeNoise(float distance, float seed)
        {
            return Mathf.Clamp01(Mathf.PerlinNoise(distance / 73f, seed) * 1.6f - 0.3f);
        }
    }
}
