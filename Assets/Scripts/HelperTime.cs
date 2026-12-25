using System;
using UnityEngine;

public class HelperTime : MonoBehaviour
{
    [SerializeField]
    float helpTime = 60f;
    float currentTime = 0f;
    bool helped = false;
    public event Action TimeToHelp;
    public void ResetHelperTime()
    {
        helped = false;
        currentTime = 0f;
    }
    void Update()
    {
        if(helped)
        return;
        currentTime += Time.unscaledDeltaTime;
        if(currentTime >= helpTime)
        {
            TimeToHelp.Invoke();
            helped = true;
        }
    }
}
