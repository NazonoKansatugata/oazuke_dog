using System.Collections;
using OazukeDog.Difficulty;
using OazukeDog.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace OazukeDog.Characters
{
    public sealed class CharacterVisualPresenter : MonoBehaviour
    {
        [SerializeField] private DifficultyManager difficultyManager;
        [SerializeField] private CharacterSelectController characterSelectController;
        [SerializeField] private CharacterBiteController biteController;
        [SerializeField] private SnackController snackController;
        [SerializeField] private Image characterImage;
        [SerializeField, Min(0f)] private float reactionDuration = 0.18f;
        [SerializeField, Min(0f)] private float shakeDistance = 12f;

        private Color baseColor = Color.white;
        private Coroutine reactionRoutine;
        private RectTransform visualRect;
        private Vector2 restingPosition;

        private void Awake()
        {
            visualRect = characterImage != null ? characterImage.rectTransform : null;
            if (visualRect != null)
            {
                restingPosition = visualRect.anchoredPosition;
            }

            CaptureBaseColor();
        }

        private void OnEnable()
        {
            if (characterSelectController != null)
            {
                characterSelectController.SelectionChanged += HandleSelectionChanged;
            }

            if (difficultyManager != null)
            {
                difficultyManager.DangerLevelChanged += HandleDangerChanged;
            }

            if (biteController != null)
            {
                biteController.BiteEvaded += PlayEvadeReaction;
                biteController.SnackCaptured += PlayCaptureReaction;
            }

            if (snackController != null)
            {
                snackController.SnackFailed += HandleSnackFailed;
            }
        }

        private void OnDisable()
        {
            if (characterSelectController != null)
            {
                characterSelectController.SelectionChanged -= HandleSelectionChanged;
            }

            if (difficultyManager != null)
            {
                difficultyManager.DangerLevelChanged -= HandleDangerChanged;
            }

            if (biteController != null)
            {
                biteController.BiteEvaded -= PlayEvadeReaction;
                biteController.SnackCaptured -= PlayCaptureReaction;
            }

            if (snackController != null)
            {
                snackController.SnackFailed -= HandleSnackFailed;
            }

            if (reactionRoutine != null)
            {
                StopCoroutine(reactionRoutine);
                reactionRoutine = null;
            }
        }

        public void SetSelectedColor(Color color)
        {
            baseColor = color;
            if (difficultyManager == null)
            {
                ApplyTint(color);
                return;
            }

            HandleDangerChanged(difficultyManager.CurrentDanger);
        }

        private void HandleSelectionChanged(CharacterDefinition character)
        {
            if (character != null)
            {
                SetSelectedColor(character.PlaceholderColor);
            }
        }

        private void HandleDangerChanged(DangerLevel danger)
        {
            ApplyTint(GetDangerTint(danger));
            float normalized = (int)danger / 5f;
            if (visualRect != null)
            {
                float scale = 1f + normalized * 0.05f;
                visualRect.localScale = Vector3.one * scale;
            }
        }

        private void PlayEvadeReaction()
        {
            StartReaction(new Vector2(0f, -6f), Color.Lerp(baseColor, Color.cyan, 0.35f));
        }

        private void PlayCaptureReaction()
        {
            StartReaction(new Vector2(shakeDistance, 0f), Color.Lerp(baseColor, Color.red, 0.55f));
        }

        private void HandleSnackFailed(SnackReleaseOutcome outcome)
        {
            if (outcome == SnackReleaseOutcome.Dropped)
            {
                StartReaction(new Vector2(-shakeDistance, 0f), Color.Lerp(baseColor, Color.yellow, 0.45f));
            }
        }

        private void StartReaction(Vector2 offset, Color tint)
        {
            if (visualRect == null || characterImage == null)
            {
                return;
            }

            if (reactionRoutine != null)
            {
                StopCoroutine(reactionRoutine);
            }

            reactionRoutine = StartCoroutine(ReactionRoutine(offset, tint));
        }

        private IEnumerator ReactionRoutine(Vector2 offset, Color tint)
        {
            Vector2 start = restingPosition;
            Color startColor = characterImage.color;
            float halfDuration = reactionDuration * 0.5f;

            yield return AnimateReaction(start, start + offset, startColor, tint, halfDuration);
            yield return AnimateReaction(start + offset, start, tint, startColor, halfDuration);
            reactionRoutine = null;
        }

        private IEnumerator AnimateReaction(
            Vector2 fromPosition,
            Vector2 toPosition,
            Color fromColor,
            Color toColor,
            float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);
                visualRect.anchoredPosition = Vector2.Lerp(fromPosition, toPosition, progress);
                characterImage.color = Color.Lerp(fromColor, toColor, progress);
                yield return null;
            }

            visualRect.anchoredPosition = toPosition;
            characterImage.color = toColor;
        }

        private Color GetDangerTint(DangerLevel danger)
        {
            switch (danger)
            {
                case DangerLevel.Caution:
                    return Color.Lerp(baseColor, Color.yellow, 0.18f);
                case DangerLevel.Danger:
                    return Color.Lerp(baseColor, new Color(1f, 0.55f, 0.15f), 0.3f);
                case DangerLevel.VeryDanger:
                    return Color.Lerp(baseColor, Color.red, 0.38f);
                case DangerLevel.Desperate:
                case DangerLevel.Mouth:
                    return Color.Lerp(baseColor, new Color(0.65f, 0f, 0.12f), 0.55f);
                default:
                    return baseColor;
            }
        }

        private void CaptureBaseColor()
        {
            if (characterImage != null)
            {
                baseColor = characterImage.color;
            }
        }

        private void ApplyTint(Color color)
        {
            if (characterImage != null)
            {
                characterImage.color = color;
            }
        }
    }
}
