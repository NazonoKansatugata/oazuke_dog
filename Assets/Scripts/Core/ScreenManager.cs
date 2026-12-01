using System;
using OazukeDog.Input;
using UnityEngine;

namespace OazukeDog.Core
{
    public sealed class ScreenManager : MonoBehaviour
    {
        [SerializeField] private InputManager inputManager;
        [Header("Main Screens")]
        [SerializeField] private GameObject titlePanel;
        [SerializeField] private GameObject characterSelectPanel;
        [SerializeField] private GameObject gamePanel;
        [SerializeField] private GameObject resultPanel;
        [Header("Title Overlays")]
        [SerializeField] private GameObject creditsOverlay;
        [SerializeField] private GameObject howToPlayOverlay;

        public event Action<ScreenId, ScreenId> ScreenChanged;

        public ScreenId CurrentScreen { get; private set; } = ScreenId.Title;
        public bool IsTransitioning { get; private set; }

        private bool IsTitleOverlayVisible =>
            (creditsOverlay != null && creditsOverlay.activeSelf) ||
            (howToPlayOverlay != null && howToPlayOverlay.activeSelf);

        private void Awake()
        {
            Show(ScreenId.Title, true);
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
        }

        public bool TryShow(ScreenId nextScreen)
        {
            if (IsTransitioning || nextScreen == CurrentScreen)
            {
                return false;
            }

            Show(nextScreen, false);
            return true;
        }

        public void ReturnToTitle()
        {
            Show(ScreenId.Title, true);
        }

        private void HandleSwipe(SwipeDirection direction)
        {
            if (IsTransitioning)
            {
                return;
            }

            if (CurrentScreen == ScreenId.Title &&
                HandleTitleOverlaySwipe(direction))
            {
                return;
            }

            if (ScreenTransitionTable.TryGetNext(
                    CurrentScreen,
                    direction,
                    IsTitleOverlayVisible,
                    out ScreenId nextScreen))
            {
                TryShow(nextScreen);
            }
        }

        private bool HandleTitleOverlaySwipe(SwipeDirection direction)
        {
            if (IsTitleOverlayVisible)
            {
                if (direction == SwipeDirection.Left || direction == SwipeDirection.Right)
                {
                    CloseTitleOverlays();
                    return true;
                }

                return false;
            }

            switch (direction)
            {
                case SwipeDirection.Right:
                    SetTitleOverlays(true, false);
                    return true;
                case SwipeDirection.Left:
                    SetTitleOverlays(false, true);
                    return true;
                default:
                    return false;
            }
        }

        private void Show(ScreenId screen, bool force)
        {
            ScreenId previousScreen = CurrentScreen;
            CurrentScreen = screen;
            IsTransitioning = false;

            SetActive(titlePanel, screen == ScreenId.Title);
            SetActive(characterSelectPanel, screen == ScreenId.CharacterSelect);
            SetActive(gamePanel, screen == ScreenId.Game);
            SetActive(resultPanel, screen == ScreenId.Result);
            CloseTitleOverlays();

            if (force || previousScreen != screen)
            {
                ScreenChanged?.Invoke(previousScreen, screen);
            }
        }

        private void CloseTitleOverlays()
        {
            SetTitleOverlays(false, false);
        }

        private void SetTitleOverlays(bool showCredits, bool showHowToPlay)
        {
            SetActive(creditsOverlay, showCredits);
            SetActive(howToPlayOverlay, showHowToPlay);
        }

        private static void SetActive(GameObject target, bool active)
        {
            if (target != null && target.activeSelf != active)
            {
                target.SetActive(active);
            }
        }
    }
}
