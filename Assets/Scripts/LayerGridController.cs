using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LayerGridController : MonoBehaviour
{
    [SerializeField]
    int radius;
    [SerializeField, Range(1f, 100f)]
    float autoClearPercent;
    [SerializeField]
    RectTransform brushPrefab;
    [SerializeField]
    RectTransform rawsParent;
    [SerializeField]
    public PikedTool pikedTool1;
    RectTransform brush;
    public bool isFinal = false;
    private int removedRawsCount = 0;
    public RawImage[] raws;
    public event Action LayerFinished;
    public void ResetLayer()
    {
        isFinal = false;
        removedRawsCount = 0;
        foreach(RawImage raw in raws)
        {
            raw.gameObject.SetActive(true);
        }
    }
    public void HideBrush()
    {
        brush.gameObject.SetActive(false);
    }
    void ShowBrush(Vector2 clickPosition)
    {
        brush.position = clickPosition;
        brush.gameObject.SetActive(true);
    }
    public void FinishLayer()
    {
        if(raws.Length == 0 || isFinal)
        {
            return;
        }
        foreach(RawImage raw in raws)
        {
            raw.gameObject.SetActive(false);
        }
        isFinal = true;
        HideBrush();
        LayerFinished.Invoke();
    }
    void CheckFinal()
    {
        if(raws.Length == 0 || isFinal)
        {
            return;
        }
        float currentPrecent = 100f / (float)raws.Length * removedRawsCount;
        if(currentPrecent >= autoClearPercent)
        {
            FinishLayer();
        }
    }
    public void OnClick(Vector2 clickPosition, PikedTool pikedTool)
    {
        if(isFinal || pikedTool != pikedTool1)
        {
            return;
        }
        ShowBrush(clickPosition);
        foreach(RawImage raw in raws)
        {
            if(raw.gameObject.activeSelf == false)
            {
                continue;
            }
            Vector2 rawCenterOnScreen = RectTransformUtility.WorldToScreenPoint(null, raw.rectTransform.position);
            if(Vector2.Distance(clickPosition, rawCenterOnScreen) <= radius)
            {
                raw.gameObject.SetActive(false);
                removedRawsCount++;
            }
        }
        CheckFinal();
    }
    void Awake()
    {
        raws = gameObject.GetComponentsInChildren<RawImage>(true);
        if(brushPrefab != null)
        {
            brush = Instantiate(brushPrefab, rawsParent);
            HideBrush();
        }
    }

    void Update()
    {
        
    }
}
