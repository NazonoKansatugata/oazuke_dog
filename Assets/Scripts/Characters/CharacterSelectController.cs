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
        [SerializeField] private Image selectionVisual;
        [SerializeField] private Text selectionName;
        [SerializeField] private Image gameVisual;
        [SerializeField] private Text gameCharacterName;
        [SerializeField, Min(0.05f)] private float switchDuration = 0.22f;

        public event Action<CharacterDefinition> SelectionChanged;
        public CharacterDefinition SelectedCharacter { get; private set; }

        private CharacterSelectionModel selection;
        private Coroutine switchRoutine;

        public bool IsSwitching => switchRoutine != null;

        private void Awake()
        {
            selection = new CharacterSelectionModel(characters?.Length ?? 0);
            ApplySelectionImmediate();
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
                SetSelectionScale(1f);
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

            switchRoutine = StartCoroutine(SwitchSelection());
            return true;
        }

        private IEnumerator SwitchSelection()
        {
            float halfDuration = switchDuration * 0.5f;
            yield return AnimateScale(1f, 0f, halfDuration);

            ApplySelectionImmediate();

            yield return AnimateScale(0f, 1f, halfDuration);
            switchRoutine = null;
        }

        private IEnumerator AnimateScale(float from, float to, float duration)
        {
            if (selectionVisual == null)
            {
                yield break;
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(elapsed / duration);
                float eased = progress * progress * (3f - 2f * progress);
                SetSelectionScale(Mathf.Lerp(from, to, eased));
                yield return null;
            }

            SetSelectionScale(to);
        }

        private void SetSelectionScale(float horizontalScale)
        {
            if (selectionVisual != null)
            {
                Vector3 scale = selectionVisual.rectTransform.localScale;
                scale.x = horizontalScale;
                selectionVisual.rectTransform.localScale = scale;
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

            if (selectionVisual != null)
            {
                selectionVisual.color = SelectedCharacter.PlaceholderColor;
            }

            if (selectionName != null)
            {
                selectionName.text = SelectedCharacter.DisplayName;
            }

            if (gameVisual != null)
            {
                gameVisual.color = SelectedCharacter.PlaceholderColor;
            }

            if (gameCharacterName != null)
            {
                gameCharacterName.text = SelectedCharacter.DisplayName;
            }

            SelectionChanged?.Invoke(SelectedCharacter);
        }
    }
}
