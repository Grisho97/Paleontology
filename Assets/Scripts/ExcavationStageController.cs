using System;
using UnityEngine;

public class ExcavationStageController : GameStage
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
    public void Initialize()
    {
        toolSelecter.SetPikedToolInDefault();
        layersSequence.ResetLayers();
    }
    void Start()
    {
        layersSequence.AllLayersFinished += Finish;
    }

    void OnDestroy()
    {
        layersSequence.AllLayersFinished -= Finish;
    }

    public override void Exit()
    {
        gameInterface.SetActive(false);
        clickInput.enabled = false;
        layersSequence.enabled = false;
        toolSelecter.enabled = false;
    }

    public override void Enter()
    {
        Initialize();
        gameInterface.SetActive(true);
        bonePuzzleScreen.SetActive(true);
        clickInput.enabled = true;
        layersSequence.enabled = true;
        toolSelecter.enabled = true;
    }
}
