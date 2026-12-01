using System;
using System.Collections;
using OazukeDog.Core;
using OazukeDog.Input;
using UnityEngine;
using UnityEngine.UI;

namespace OazukeDog.Characters
{
    public sealed class CharacterSelectController : MonoBehaviour
    {
        [SerializeField] private InputManager inputManager;
        [SerializeField] private ScreenManager screenManager;
        [SerializeField] private CharacterDefinition[] characters;
        [SerializeField] private Image[] selectionVisuals;
        [SerializeField] private Text selectionName;
        [SerializeField] private Image gameVisual;
        [SerializeField] private Text gameCharacterName;
        [SerializeField, Min(0.05f)] private float switchDuration = 0.42f;
        [SerializeField, Min(0f)] private float carouselRadiusX = 330f;
        [SerializeField, Min(0f)] private float carouselRadiusY = 110f;

        public event Action<CharacterDefinition> SelectionChanged;
        public CharacterDefinition SelectedCharacter { get; private set; }

        private CharacterSelectionModel selection;
        private Coroutine switchRoutine;
        private float carouselRotation;

        public bool IsSwitching => switchRoutine != null;

        private void Awake()
        {
            selection = new CharacterSelectionModel(characters?.Length ?? 0);
            ApplySelectionImmediate();
            ApplyCarouselRotation(0f);
        }

        private void OnEnable()
        {
            if (inputManager != null)
            {
                inputManager.SwipeDetected += HandleSwipe;
            }
        }

        private void OnDisable()
        {
            if (inputManager != null)
            {
                inputManager.SwipeDetected -= HandleSwipe;
            }

            if (switchRoutine != null)
            {
                StopCoroutine(switchRoutine);
                switchRoutine = null;
                ApplyCarouselRotation(carouselRotation);
            }
        }

        public bool TryMoveLeft()
        {
            return TryMove(-1);
        }

        public bool TryMoveRight()
        {
            return TryMove(1);
        }

        private void HandleSwipe(SwipeDirection direction)
        {
            if (screenManager == null ||
                screenManager.CurrentScreen != ScreenId.CharacterSelect ||
                IsSwitching)
            {
                return;
            }

            switch (direction)
            {
                case SwipeDirection.Right:
                    TryMoveLeft();
                    break;
                case SwipeDirection.Left:
                    TryMoveRight();
                    break;
            }
        }

        private bool TryMove(int offset)
        {
            if (selection == null || !selection.Move(offset))
            {
                return false;
            }

            switchRoutine = StartCoroutine(SwitchSelection(offset));
            return true;
        }

        private IEnumerator SwitchSelection(int offset)
        {
            float startRotation = offset;
            float endRotation = 0f;
            float elapsed = 0f;
            while (elapsed < switchDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(elapsed / switchDuration);
                float eased = 1f - Mathf.Pow(1f - progress, 3f);
                carouselRotation = Mathf.Lerp(startRotation, endRotation, eased);
                ApplyCarouselRotation(carouselRotation);
                yield return null;
            }

            carouselRotation = 0f;
            ApplySelectionImmediate();
            ApplyCarouselRotation(0f);
            switchRoutine = null;
        }

        private void ApplyCarouselRotation(float rotation)
        {
            if (selectionVisuals == null || characters == null)
            {
                return;
            }

            int count = Mathf.Min(selectionVisuals.Length, characters.Length);
            for (int slot = 0; slot < count; slot++)
            {
                float selectedProgress = selection.SelectedIndex - rotation;
                float angle = (slot - selectedProgress) * (Mathf.PI * 2f / count);
                RectTransform rect = selectionVisuals[slot].rectTransform;
                rect.anchoredPosition = new Vector2(
                    Mathf.Sin(angle) * carouselRadiusX,
                    -Mathf.Cos(angle) * carouselRadiusY);
                float depth = Mathf.Cos(angle);
                float normalizedDepth = (depth + 1f) * 0.5f;
                float scale = Mathf.Lerp(0.72f, 1.08f, normalizedDepth);
                rect.localScale = Vector3.one * scale;
                selectionVisuals[slot].transform.SetSiblingIndex(
                    Mathf.RoundToInt(normalizedDepth * 10f));
            }
        }

        private void ApplySelectionImmediate()
        {
            if (selection == null || !selection.CanSelect || characters == null)
            {
                SelectedCharacter = null;
                return;
            }

            SelectedCharacter = characters[selection.SelectedIndex];
            if (SelectedCharacter == null)
            {
                return;
            }

            if (selectionVisuals != null)
            {
                for (int i = 0; i < selectionVisuals.Length && i < characters.Length; i++)
                {
                    CharacterDefinition character = characters[i];
                    if (selectionVisuals[i] != null && character != null)
                    {
                        selectionVisuals[i].color = character.PlaceholderColor;
                        selectionVisuals[i].sprite = character.Portrait;
                    }
                }
            }

            if (selectionName != null)
            {
                selectionName.text = SelectedCharacter.DisplayName;
            }

            if (gameVisual != null)
            {
                gameVisual.color = SelectedCharacter.PlaceholderColor;
                gameVisual.sprite = SelectedCharacter.Portrait;
            }

            if (gameCharacterName != null)
            {
                gameCharacterName.text = SelectedCharacter.DisplayName;
            }

            SelectionChanged?.Invoke(SelectedCharacter);
        }
    }
}
