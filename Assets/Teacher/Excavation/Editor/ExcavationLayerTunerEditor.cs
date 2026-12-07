using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Paleontology.Teacher
{
    [CustomEditor(typeof(ExcavationLayerTuner))]
    public sealed class ExcavationLayerTunerEditor : UnityEditor.Editor
    {
        private const string UndoName = "Apply Excavation Grid";
        private const int MaxCells = 4096;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var tuner = (ExcavationLayerTuner)target;
            bool validGrid = TryGetGrid(tuner, out Vector2Int grid);
            if (validGrid)
            {
                Vector2 actualSize = new Vector2(tuner.LayerSize.x / grid.x, tuner.LayerSize.y / grid.y);
                EditorGUILayout.LabelField("Grid after applying", $"{grid.x} × {grid.y} cells");
                EditorGUILayout.LabelField("Actual cell size", $"{actualSize.x:0.##} × {actualSize.y:0.##}");
            }
            else
            {
                EditorGUILayout.HelpBox($"Use positive sizes and at most {MaxCells} cells.", MessageType.Warning);
            }

            using (new EditorGUI.DisabledScope(!validGrid || EditorApplication.isPlayingOrWillChangePlaymode))
            {
                if (GUILayout.Button("Apply Bounds and Cell Size"))
                    ApplyGrid(tuner, grid);
            }

            EditorGUILayout.HelpBox("Save the scene after applying. Preview the uneven edge in Play mode.", MessageType.Info);
        }

        private static bool TryGetGrid(ExcavationLayerTuner tuner, out Vector2Int grid)
        {
            grid = default;
            Vector2 size = tuner.LayerSize;
            Vector2 position = tuner.LayerPosition;
            if (!float.IsFinite(position.x) || !float.IsFinite(position.y) ||
                !float.IsFinite(size.x) || !float.IsFinite(size.y) || !float.IsFinite(tuner.CellSize) ||
                size.x < 1f || size.y < 1f || tuner.CellSize < 1f)
                return false;

            float columns = size.x / tuner.CellSize;
            float rows = size.y / tuner.CellSize;
            if (columns > MaxCells || rows > MaxCells)
                return false;

            grid = new Vector2Int(Mathf.Max(1, Mathf.RoundToInt(columns)), Mathf.Max(1, Mathf.RoundToInt(rows)));
            return grid.x * grid.y <= MaxCells;
        }

        private static void ApplyGrid(ExcavationLayerTuner tuner, Vector2Int grid)
        {
            var layer = tuner.transform.parent as RectTransform;
            if (layer == null || !layer.gameObject.scene.IsValid())
            {
                Debug.LogWarning("Open a scene or Prefab Mode and place the tuner on the layer's surface.", tuner);
                return;
            }

            var cells = new List<RawImage>();
            foreach (Transform child in layer)
            {
                if (child.TryGetComponent(out RawImage cell))
                    cells.Add(cell);
            }

            if (cells.Count == 0)
            {
                Debug.LogWarning("The layer has no RawImage cells to use as a template.", tuner);
                return;
            }

            // Reuse existing cells from top left to bottom right, keeping their artwork.
            cells.Sort((first, second) =>
            {
                int row = second.uvRect.y.CompareTo(first.uvRect.y);
                return row != 0 ? row : first.uvRect.x.CompareTo(second.uvRect.x);
            });

            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName(UndoName);

            try
            {
                int needed = grid.x * grid.y;
                while (cells.Count > needed)
                {
                    int last = cells.Count - 1;
                    Undo.DestroyObjectImmediate(cells[last].gameObject);
                    cells.RemoveAt(last);
                }

                while (cells.Count < needed)
                {
                    RawImage cell = Instantiate(cells[0], layer);
                    cell.transform.SetSiblingIndex(tuner.transform.GetSiblingIndex());
                    Undo.RegisterCreatedObjectUndo(cell.gameObject, UndoName);
                    Undo.RegisterFullObjectHierarchyUndo(cell.gameObject, UndoName);
                    cells.Add(cell);
                }

                Undo.RecordObject(layer, UndoName);
                layer.anchoredPosition = tuner.LayerPosition;
                layer.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, tuner.LayerSize.x);
                layer.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, tuner.LayerSize.y);
                PrefabUtility.RecordPrefabInstancePropertyModifications(layer);

                Vector2 cellSize = new Vector2(tuner.LayerSize.x / grid.x, tuner.LayerSize.y / grid.y);
                for (int row = 0; row < grid.y; row++)
                {
                    for (int column = 0; column < grid.x; column++)
                    {
                        RawImage cell = cells[row * grid.x + column];
                        LayoutCell(cell, row, column, grid, cellSize);
                    }
                }

                Undo.CollapseUndoOperations(undoGroup);
            }
            catch (Exception exception)
            {
                Undo.RevertAllDownToGroup(undoGroup);
                Debug.LogException(exception, tuner);
            }
        }

        private static void LayoutCell(RawImage cell, int row, int column, Vector2Int grid, Vector2 cellSize)
        {
            RectTransform rect = cell.rectTransform;
            Undo.RecordObject(rect, UndoName);
            rect.anchorMin = rect.anchorMax = Vector2.up;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = cellSize;
            rect.anchoredPosition = new Vector2((column + 0.5f) * cellSize.x, -(row + 0.5f) * cellSize.y);
            PrefabUtility.RecordPrefabInstancePropertyModifications(rect);

            // The one surface image decodes this full, bottom-up UV grid into its digging mask.
            Undo.RecordObject(cell, UndoName);
            cell.uvRect = new Rect((float)column / grid.x, (float)(grid.y - 1 - row) / grid.y, 1f / grid.x, 1f / grid.y);
            PrefabUtility.RecordPrefabInstancePropertyModifications(cell);

            Undo.RecordObject(cell.gameObject, UndoName);
            cell.name = $"SoilCell_{column:00}_{row:00}";
            PrefabUtility.RecordPrefabInstancePropertyModifications(cell.gameObject);
        }
    }
}
