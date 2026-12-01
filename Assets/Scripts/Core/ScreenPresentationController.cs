using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace OazukeDog.Core
{
    public sealed class ScreenPresentationController : MonoBehaviour
    {
        [SerializeField] private ScreenManager screenManager;
        [SerializeField] private ScreenPanelBinding[] panels;
        [SerializeField, Min(0.01f)] private float transitionDuration = 0.24f;

        private readonly Dictionary<ScreenId, CanvasGroup> groups =
            new Dictionary<ScreenId, CanvasGroup>();
        private Coroutine transitionRoutine;

        private void Awake()
        {
            if (panels == null)
            {
                return;
            }

            foreach (ScreenPanelBinding panel in panels)
            {
                if (panel.group != null)
                {
                    groups[panel.screen] = panel.group;
                }
            }
        }

        private void OnEnable()
        {
            if (screenManager != null)
            {
                screenManager.ScreenChanged += HandleScreenChanged;
            }
        }

        private void OnDisable()
        {
            if (screenManager != null)
            {
                screenManager.ScreenChanged -= HandleScreenChanged;
            }
        }

        private void HandleScreenChanged(ScreenId previous, ScreenId current)
        {
            if (!groups.TryGetValue(current, out CanvasGroup currentGroup))
            {
                return;
            }

            if (transitionRoutine != null)
            {
                StopCoroutine(transitionRoutine);
            }

            transitionRoutine = StartCoroutine(Present(currentGroup));
        }

        private IEnumerator Present(CanvasGroup group)
        {
            group.alpha = 0f;
            RectTransform rect = group.transform as RectTransform;
            Vector2 start = rect != null ? rect.anchoredPosition : Vector2.zero;
            if (rect != null)
            {
                rect.anchoredPosition = start + Vector2.up * 24f;
            }

            float elapsed = 0f;
            while (elapsed < transitionDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(elapsed / transitionDuration);
                float eased = 1f - Mathf.Pow(1f - progress, 3f);
                group.alpha = eased;
                if (rect != null)
                {
                    rect.anchoredPosition = Vector2.Lerp(start + Vector2.up * 24f, start, eased);
                }

                yield return null;
            }

            group.alpha = 1f;
            if (rect != null)
            {
                rect.anchoredPosition = start;
            }

            transitionRoutine = null;
        }

        [System.Serializable]
        public sealed class ScreenPanelBinding
        {
            public ScreenId screen;
            public CanvasGroup group;
        }
    }
}
