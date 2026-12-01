using System;
using OazukeDog.Core;
using OazukeDog.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace OazukeDog.Difficulty
{
    public sealed class DifficultyManager : MonoBehaviour
    {
        [SerializeField] private ScreenManager screenManager;
        [SerializeField] private SnackController snackController;
        [SerializeField] private DifficultyConfig config;
        [SerializeField] private Text dangerText;
        [SerializeField] private Text delayText;
        [SerializeField] private Text elapsedText;

        public event Action<DangerLevel> DangerLevelChanged;
        public event Action<float> DelayChanged;

        public float ElapsedTime { get; private set; }
        public DangerLevel CurrentDanger { get; private set; } = DangerLevel.Safe;
        public float CurrentDelay { get; private set; } = Mathf.Infinity;

        private void OnEnable()
        {
            if (screenManager != null)
            {
                screenManager.ScreenChanged += HandleScreenChanged;
            }

            if (snackController != null)
            {
                snackController.DistanceChanged += HandleDistanceChanged;
            }
        }

        private void OnDisable()
        {
            if (screenManager != null)
            {
                screenManager.ScreenChanged -= HandleScreenChanged;
            }

            if (snackController != null)
            {
                snackController.DistanceChanged -= HandleDistanceChanged;
            }
        }

        private void Update()
        {
            if (screenManager == null || screenManager.CurrentScreen != ScreenId.Game)
            {
                return;
            }

            ElapsedTime += Time.unscaledDeltaTime;
            Recalculate(snackController != null ? snackController.Distance : 0f);
            UpdateElapsedText();
        }

        public float GetAttackDelay(float distance)
        {
            return config != null
                ? config.CalculateDelay(distance, ElapsedTime)
                : Mathf.Infinity;
        }

        public float GetReactionDelay(DangerLevel danger)
        {
            return config != null ? config.ReactionDelay(danger) : 0.6f;
        }

        public float GetNextFollowUpDistance(float currentTarget)
        {
            return config != null
                ? config.NextFollowUpDistance(currentTarget)
                : Mathf.Max(20f, currentTarget - 20f);
        }

        private void HandleScreenChanged(ScreenId previous, ScreenId current)
        {
            if (current != ScreenId.Game)
            {
                return;
            }

            ElapsedTime = 0f;
            Recalculate(snackController != null ? snackController.Distance : 0f);
            UpdateElapsedText();
        }

        private void HandleDistanceChanged(float distance)
        {
            Recalculate(distance);
        }

        private void Recalculate(float distance)
        {
            DangerLevel nextDanger = DifficultyRules.Classify(distance);
            float nextDelay = GetAttackDelay(distance);

            if (nextDanger != CurrentDanger)
            {
                CurrentDanger = nextDanger;
                DangerLevelChanged?.Invoke(CurrentDanger);
            }

            if (!Mathf.Approximately(CurrentDelay, nextDelay) &&
                !(float.IsInfinity(CurrentDelay) && float.IsInfinity(nextDelay)))
            {
                CurrentDelay = nextDelay;
                DelayChanged?.Invoke(CurrentDelay);
            }

            UpdateTexts();
        }

        private void UpdateTexts()
        {
            if (dangerText != null)
            {
                dangerText.text = $"危険度: {GetDangerLabel(CurrentDanger)}";
            }

            if (delayText != null)
            {
                delayText.text = float.IsInfinity(CurrentDelay)
                    ? "噛みつき: なし"
                    : $"噛みつき猶予: {CurrentDelay:0.00}秒";
            }
        }

        private void UpdateElapsedText()
        {
            if (elapsedText != null)
            {
                elapsedText.text = $"経過: {ElapsedTime:0.0}秒";
            }
        }

        private static string GetDangerLabel(DangerLevel danger)
        {
            switch (danger)
            {
                case DangerLevel.Caution:
                    return "注意";
                case DangerLevel.Danger:
                    return "危険";
                case DangerLevel.VeryDanger:
                    return "非常に危険";
                case DangerLevel.Desperate:
                    return "絶体絶命";
                case DangerLevel.Mouth:
                    return "口の中";
                default:
                    return "安全地帯";
            }
        }
    }
}
