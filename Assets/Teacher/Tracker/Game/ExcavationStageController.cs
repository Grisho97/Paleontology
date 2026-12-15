using System;
using UnityEngine;

namespace Paleontology.Tracker
{
    public class ExcavationStageController : MonoBehaviour
    {
        [SerializeField]
        GameObject bonePuzzleScreen;
        [SerializeField]
        GameObject gameInterface;
        [SerializeField]
        ClickInput clickInput;
        [SerializeField]
        LayersSequence layersSequence;
        [SerializeField]
        ToolSelecter toolSelecter;
        public event Action ExcavationStageFinal;
        public void Initialize()
        {
            clickInput.Clear();
            toolSelecter.SetPikedToolInDefault();
            layersSequence.ResetLayers();
        }
        public void Begin()
        {
            gameInterface.SetActive(true);
            Initialize();
            bonePuzzleScreen.SetActive(true);
            clickInput.enabled = true;
            layersSequence.enabled = true;
            toolSelecter.enabled = true;
        }
        public void End()
        {
            gameInterface.SetActive(false);
            clickInput.enabled = false;
            layersSequence.enabled = false;
            toolSelecter.enabled = false;
            ExcavationStageFinal.Invoke();
        }
        void Start()
        {
            layersSequence.AllLayersFinished += End;
        }

        void OnDestroy()
        {
            layersSequence.AllLayersFinished -= End;
        }
    }
}
