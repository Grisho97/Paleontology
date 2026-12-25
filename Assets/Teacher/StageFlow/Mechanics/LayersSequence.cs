using System;
using UnityEngine;

namespace Teacher.StageFlow.Mechanics
{
    public class LayersSequence : MonoBehaviour
    {
        [SerializeField] private LayerGridController[] layers;

        public event Action Finished;

        private void OnEnable()
        {
            foreach (LayerGridController layer in layers)
            {
                layer.Finished += OnLayerFinished;
            }
        }

        private void OnDisable()
        {
            foreach (LayerGridController layer in layers)
            {
                layer.Finished -= OnLayerFinished;
            }
        }

        public void ResetLayers()
        {
            foreach (LayerGridController layer in layers)
            {
                layer.ResetLayer();
            }
        }

        public void CompleteAllLayers()
        {
            foreach (LayerGridController layer in layers)
                layer.CompleteLayer();
        }

        public LayerGridController GetCurrentLayer()
        {
            foreach (LayerGridController layer in layers)
            {
                if (!layer.IsFinished)
                    return layer;
            }

            return null;
        }

        private void OnLayerFinished()
        {
            if (GetCurrentLayer() == null)
            {
                Finished?.Invoke();
            }
        }
    }
}
