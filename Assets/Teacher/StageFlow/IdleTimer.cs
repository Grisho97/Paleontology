using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Teacher.StageFlow
{
    public class IdleTimer : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float idleTimeout = 60f;

        private float idleTime;

        public event Action IdleTimeout;

        private void OnEnable()
        {
            idleTime = 0f;
        }

        private void Update()
        {
            if (HasActivity())
            {
                idleTime = 0f;
                return;
            }

            idleTime += Time.unscaledDeltaTime;
            if (idleTime >= idleTimeout)
            {
                // До следующего включения таймер больше не сообщит о бездействии.
                enabled = false;
                IdleTimeout?.Invoke();
            }
        }

        private bool HasActivity()
        {
            if (Mouse.current != null && IsActivePress(Mouse.current.leftButton))
                return true;

            Touchscreen screen = Touchscreen.current;
            if (screen == null)
                return false;

            foreach (var touch in screen.touches)
            {
                if (IsActivePress(touch.press))
                    return true;
            }

            return false;
        }

        private bool IsActivePress(ButtonControl button)
        {
            // Удержание считается активностью. Отсчёт начнётся после отпускания.
            return button.isPressed || button.wasPressedThisFrame || button.wasReleasedThisFrame;
        }
    }
}
