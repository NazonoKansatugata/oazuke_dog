using System;
using System.Collections;
using OazukeDog.Core;
using OazukeDog.Input;
using UnityEngine;
using UnityEngine.UI;

namespace OazukeDog.Gameplay
{
    public sealed class SnackController : MonoBehaviour
    {
        [SerializeField] private InputManager inputManager;
        [SerializeField] private ScreenManager screenManager;
        [SerializeField] private RectTransform snackRect;
        [SerializeField] private RectTransform trackRect;
        [SerializeField] private RectTransform homeMarker;
        [SerializeField] private RectTransform mouthMarker;
        [SerializeField] private Text distanceText;
        [SerializeField] private Text statusText;
        [SerializeField, Min(0f)] private float releaseSuccessTolerance = 1f;
        [SerializeField, Min(0.05f)] private float dropDuration = 0.45f;
        [SerializeField, Min(0f)] private float dropDistance = 500f;

        public event Action<float> DistanceChanged;
        public event Action RoundSucceeded;
        public event Action<SnackReleaseOutcome> SnackFailed;
        public event Action ReachedMouth;

        public bool IsHeld { get; private set; }
        public bool IsResolving { get; private set; }
        public float Distance { get; private set; }

        private int heldPointerId;
        private float pointerYInset;
        private float currentX;
        private bool mouthNotified;
        private Coroutine resolveRoutine;
        private Canvas canvas;

        private void Awake()
        {
            canvas = snackRect != null ? snackRect.GetComponentInParent<Canvas>() : null;
            ResetSnack();
        }

        private void OnEnable()
        {
            if (inputManager != null)
            {
                inputManager.PointerPressed += HandlePointerPressed;
                inputManager.PointerMoved += HandlePointerMoved;
                inputManager.PointerReleased += HandlePointerReleased;
            }

            if (screenManager != null)
            {
                screenManager.ScreenChanged += HandleScreenChanged;
            }
        }

        private void OnDisable()
        {
            if (inputManager != null)
            {
                inputManager.PointerPressed -= HandlePointerPressed;
                inputManager.PointerMoved -= HandlePointerMoved;
                inputManager.PointerReleased -= HandlePointerReleased;
            }

            if (screenManager != null)
            {
                screenManager.ScreenChanged -= HandleScreenChanged;
            }

            if (resolveRoutine != null)
            {
                StopCoroutine(resolveRoutine);
                resolveRoutine = null;
            }
        }

        public void ResetSnack()
        {
            IsHeld = false;
            IsResolving = false;
            mouthNotified = false;
            heldPointerId = 0;

            if (snackRect != null && homeMarker != null)
            {
                snackRect.anchoredPosition = new Vector2(
                    snackRect.anchoredPosition.x,
                    homeMarker.anchoredPosition.y);
                snackRect.rotation = Quaternion.identity;
                snackRect.gameObject.SetActive(true);
                snackRect.localScale = Vector3.one;
                currentX = snackRect.anchoredPosition.x;
            }

            UpdateDistance();
            SetStatus("おやつをタッチして掴む");
        }

        public void CaptureByBite()
        {
            if (IsResolving)
            {
                return;
            }

            IsHeld = false;
            ReachedMouth?.Invoke();
            resolveRoutine = StartCoroutine(ResolveFailure(SnackReleaseOutcome.Eaten));
        }

        private void HandleScreenChanged(ScreenId previous, ScreenId current)
        {
            if (current == ScreenId.Game)
            {
                ResetSnack();
            }
            else if (IsHeld)
            {
                IsHeld = false;
                if (snackRect != null)
                {
                    snackRect.localScale = Vector3.one;
                }
            }
        }

        private void HandlePointerPressed(int pointerId, Vector2 screenPosition)
        {
            if (!CanInteract() ||
                !TryGetLocalY(screenPosition, out float localY) ||
                !RectTransformUtility.RectangleContainsScreenPoint(
                    snackRect,
                    screenPosition,
                    canvas?.worldCamera))
            {
                return;
            }

            IsHeld = true;
            heldPointerId = pointerId;
            pointerYInset = snackRect.anchoredPosition.y - localY;
            currentX = snackRect.anchoredPosition.x;
            snackRect.localScale = Vector3.one * 1.08f;
            SetStatus("奥へ近づける / 手前へ戻す");
        }

        private void HandlePointerMoved(int pointerId, Vector2 screenPosition)
        {
            if (!IsHeld ||
                pointerId != heldPointerId ||
                !TryGetLocalY(screenPosition, out float localY))
            {
                return;
            }

            SetSnackY(localY + pointerYInset);
        }

        private void HandlePointerReleased(int pointerId, Vector2 screenPosition)
        {
            if (!IsHeld || pointerId != heldPointerId)
            {
                return;
            }

            IsHeld = false;
            if (snackRect != null)
            {
                snackRect.localScale = Vector3.one;
            }
            SnackReleaseOutcome outcome = SnackMotionModel.ResolveRelease(
                Distance,
                releaseSuccessTolerance);

            switch (outcome)
            {
                case SnackReleaseOutcome.Success:
                    ResetSnack();
                    SetStatus("成功！次のおやつへ");
                    RoundSucceeded?.Invoke();
                    break;
                case SnackReleaseOutcome.Eaten:
                    ReachedMouth?.Invoke();
                    resolveRoutine = StartCoroutine(ResolveFailure(outcome));
                    break;
                default:
                    resolveRoutine = StartCoroutine(ResolveFailure(outcome));
                    break;
            }
        }

        private bool CanInteract()
        {
            return screenManager != null &&
                   screenManager.CurrentScreen == ScreenId.Game &&
                   !IsResolving &&
                   !IsHeld;
        }

        private bool TryGetLocalY(Vector2 screenPosition, out float localY)
        {
            localY = 0f;
            if (trackRect == null)
            {
                return false;
            }

            bool converted = RectTransformUtility.ScreenPointToLocalPointInRectangle(
                trackRect,
                screenPosition,
                canvas?.worldCamera,
                out Vector2 localPosition);
            localY = localPosition.y;
            return converted;
        }

        private void SetSnackY(float targetY)
        {
            if (snackRect == null || homeMarker == null || mouthMarker == null)
            {
                return;
            }

            float clampedY = SnackMotionModel.ClampY(
                targetY,
                homeMarker.anchoredPosition.y,
                mouthMarker.anchoredPosition.y);
            snackRect.anchoredPosition = new Vector2(currentX, clampedY);
            UpdateDistance();

            if (Distance >= 100f && !mouthNotified)
            {
                mouthNotified = true;
                IsHeld = false;
                snackRect.localScale = Vector3.one;
                ReachedMouth?.Invoke();
                SetStatus("口の中！手前へ戻す");
                resolveRoutine = StartCoroutine(ResolveFailure(SnackReleaseOutcome.Eaten));
            }
            else if (Distance < 100f)
            {
                mouthNotified = false;
            }
        }

        private void UpdateDistance()
        {
            if (snackRect == null || homeMarker == null || mouthMarker == null)
            {
                return;
            }

            float nextDistance = SnackMotionModel.DistanceFromY(
                snackRect.anchoredPosition.y,
                homeMarker.anchoredPosition.y,
                mouthMarker.anchoredPosition.y);
            if (!Mathf.Approximately(Distance, nextDistance))
            {
                Distance = nextDistance;
                DistanceChanged?.Invoke(Distance);
            }

            if (distanceText != null)
            {
                distanceText.text = $"距離: {Distance:0}";
            }
        }

        private IEnumerator ResolveFailure(SnackReleaseOutcome outcome)
        {
            IsResolving = true;
            SnackFailed?.Invoke(outcome);
            SetStatus(outcome == SnackReleaseOutcome.Eaten
                ? "犬に食べられた"
                : "おやつを落とした");

            Vector2 start = snackRect.anchoredPosition;
            Vector2 end = start + Vector2.down * dropDistance;
            Quaternion startRotation = snackRect.rotation;
            float elapsed = 0f;
            while (elapsed < dropDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(elapsed / dropDuration);
                float eased = progress * progress;
                snackRect.anchoredPosition = Vector2.Lerp(start, end, eased);
                snackRect.rotation = startRotation * Quaternion.Euler(0f, 0f, -180f * progress);
                yield return null;
            }

            snackRect.gameObject.SetActive(false);
            yield return new WaitForSecondsRealtime(0.2f);
            IsResolving = false;
            resolveRoutine = null;
            screenManager?.TryShow(ScreenId.Result);
        }

        private void SetStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message;
            }
        }
    }
}
