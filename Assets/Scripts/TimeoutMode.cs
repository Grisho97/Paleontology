using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class TimeoutMode : MonoBehaviour
{
    [SerializeField]
    float timeotValue = 30f;
    float currentTime = 0f;
    public event Action Timeout;
    void Start()
    {
        
    }
    void Update()
    {
        if(Mouse.current.leftButton.isPressed || Mouse.current.rightButton.isPressed)
        {
            currentTime = 0f;
        }
        else
        {
            currentTime += Time.unscaledDeltaTime;
            if(currentTime >= timeotValue)
            {
                currentTime = 0f;
                Timeout.Invoke();
            }
        }
    }
}
