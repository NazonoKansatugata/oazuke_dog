using System;
using OazukeDog.Core;
using OazukeDog.Save;
using UnityEngine;
using UnityEngine.UI;

namespace OazukeDog.Gameplay
{
    public sealed class ScoreService : MonoBehaviour
    {
        [SerializeField] private ScreenManager screenManager;
        [SerializeField] private SnackController snackController;
        [SerializeField] private SaveManager saveManager;
        [SerializeField] private Text scoreText;

        public event Action<int> ScoreChanged;

        public int CurrentScore => run != null ? run.Score : 0;
        public int HighScore => run != null ? run.HighScore : 0;
        public bool IsNewHighScore => run != null && run.IsNewHighScore;

        private ScoreRunModel run;

        private void Awake()
        {
            ResetRun();
        }

        private void OnEnable()
        {
            if (screenManager != null)
            {
                screenManager.ScreenChanged += HandleScreenChanged;
            }

            if (snackController != null)
            {
                snackController.RoundSucceeded += HandleRoundSucceeded;
                snackController.SnackFailed += HandleSnackFailed;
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
                snackController.RoundSucceeded -= HandleRoundSucceeded;
                snackController.SnackFailed -= HandleSnackFailed;
            }
        }

        public void ResetRun()
        {
            int highScore = saveManager != null ? saveManager.LoadHighScore() : 0;
            run = new ScoreRunModel(highScore);
            UpdateScoreText();
            ScoreChanged?.Invoke(CurrentScore);
        }

        private void HandleScreenChanged(ScreenId previous, ScreenId current)
        {
            if (current == ScreenId.Game && previous != ScreenId.Game)
            {
                ResetRun();
            }
        }

        private void HandleRoundSucceeded()
        {
            run?.AddSuccess();
            UpdateScoreText();
            ScoreChanged?.Invoke(CurrentScore);
        }

        private void HandleSnackFailed(SnackReleaseOutcome outcome)
        {
            if (run == null || run.IsFinished)
            {
                return;
            }

            run.Finish();
            if (run.IsNewHighScore && saveManager != null)
            {
                saveManager.SaveHighScore(run.HighScore);
            }
        }

        private void UpdateScoreText()
        {
            if (scoreText != null)
            {
                scoreText.text = $"スコア: {CurrentScore}";
            }
        }
    }
}
