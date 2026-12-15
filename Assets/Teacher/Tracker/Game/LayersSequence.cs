using System;
using UnityEngine;

namespace Paleontology.Tracker
{
    public class LayersSequence : MonoBehaviour
    {
        [SerializeField]
        LayerGridController[] layers;
        public event Action AllLayersFinished;
        public void ResetLayers()
        {
            foreach(LayerGridController layer in layers)
            {
                layer.ResetLayer();
            }
        }
        void OnLayerFinished()
        {
            if(IsEveryLayerFinal())
            AllLayersFinished.Invoke();
        }
        public bool IsEveryLayerFinal()
        {
            foreach(LayerGridController layer in layers)
            {
                if(layer.isFinal == false)
                {
                return false;
                }
            }
            return true;
        }
        public LayerGridController GetCurrentLayer()
        {
            foreach(LayerGridController layer in layers)
            {
                if(layer.isFinal == false)
                {
                return layer;
                }
            }
            return null;
        }
        void OnDestroy()
        {
            foreach(LayerGridController layer in layers)
            {
                layer.LayerFinished -= OnLayerFinished;
            }
        }
        void Start()
        {
            foreach(LayerGridController layer in layers)
            {
                layer.LayerFinished += OnLayerFinished;
            }
        }
    }
}
