using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using InputTouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace OazukeDog.Input
{
    public sealed class InputManager : MonoBehaviour
    {
        [SerializeField, Range(0.01f, 0.5f)]
        private float minimumSwipeScreenRatio = 0.08f;

        [SerializeField, Min(0.01f)]
        private float maximumSwipeDuration = 0.8f;

        public event Action<int, Vector2> PointerPressed;
        public event Action<int, Vector2> PointerMoved;
        public event Action<int, Vector2> PointerReleased;
        public event Action<SwipeDirection> SwipeDetected;

        private bool isPointerActive;
        private int activePointerId;
        private Vector2 startPosition;
        private float startTime;

        public bool AcceptsInput { get; set; } = true;

        private void Update()
        {
            if (!AcceptsInput || !Application.isFocused)
            {
                ResetActivePointer();
                return;
            }

            TouchControl touch = Touchscreen.current?.primaryTouch;
            if (touch != null && touch.phase.ReadValue() != InputTouchPhase.None)
            {
                ProcessPrimaryTouch(touch);
                return;
            }

            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                ProcessMouse(mouse);
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                ResetActivePointer();
            }
        }

        private void OnDisable()
        {
            ResetActivePointer();
        }

        private void ProcessPrimaryTouch(TouchControl touch)
        {
            int pointerId = touch.touchId.ReadValue();
            Vector2 position = touch.position.ReadValue();

            switch (touch.phase.ReadValue())
            {
                case InputTouchPhase.Began:
                    BeginPointer(pointerId, position);
                    break;
                case InputTouchPhase.Moved:
                case InputTouchPhase.Stationary:
                    MovePointer(pointerId, position);
                    break;
                case InputTouchPhase.Ended:
                case InputTouchPhase.Canceled:
                    EndPointer(pointerId, position);
                    break;
            }
        }

        private void ProcessMouse(Mouse mouse)
        {
            const int mousePointerId = -1;
            Vector2 position = mouse.position.ReadValue();

            if (mouse.leftButton.wasPressedThisFrame)
            {
                BeginPointer(mousePointerId, position);
            }
            else if (isPointerActive && activePointerId == mousePointerId &&
                     mouse.leftButton.isPressed)
            {
                MovePointer(mousePointerId, position);
            }

            if (mouse.leftButton.wasReleasedThisFrame)
            {
                EndPointer(mousePointerId, position);
            }
        }

        public void BeginPointer(int pointerId, Vector2 position)
        {
            if (isPointerActive || !AcceptsInput)
            {
                return;
            }

            isPointerActive = true;
            activePointerId = pointerId;
            startPosition = position;
            startTime = Time.unscaledTime;
            PointerPressed?.Invoke(pointerId, position);
        }

        public void MovePointer(int pointerId, Vector2 position)
        {
            if (!isPointerActive || activePointerId != pointerId)
            {
                return;
            }

            PointerMoved?.Invoke(pointerId, position);
        }

        public void EndPointer(int pointerId, Vector2 position)
        {
            if (!isPointerActive || activePointerId != pointerId)
            {
                return;
            }

            float duration = Time.unscaledTime - startTime;
            float minimumDistance = Mathf.Min(Screen.width, Screen.height) * minimumSwipeScreenRatio;
            isPointerActive = false;

            PointerReleased?.Invoke(pointerId, position);

            if (SwipeGestureDetector.TryDetect(
                    startPosition,
                    position,
                    duration,
                    minimumDistance,
                    maximumSwipeDuration,
                    out SwipeDirection direction))
            {
                SwipeDetected?.Invoke(direction);
            }
        }

        public void ResetActivePointer()
        {
            isPointerActive = false;
            activePointerId = 0;
        }
    }
}
