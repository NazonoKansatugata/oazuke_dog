using OazukeDog.Core;
using OazukeDog.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace OazukeDog.Result
{
    public sealed class ResultController : MonoBehaviour
    {
        [SerializeField] private ScreenManager screenManager;
        [SerializeField] private ScoreService scoreService;
        [SerializeField] private Text finalScoreText;
        [SerializeField] private Text highScoreText;
        [SerializeField] private Text newRecordText;
        [SerializeField] private Button shareButton;
        [SerializeField] private string gameUrl = "";

        private void Awake()
        {
            if (shareButton != null)
            {
                shareButton.onClick.AddListener(ShareResult);
            }
        }

        private void OnDestroy()
        {
            if (shareButton != null)
            {
                shareButton.onClick.RemoveListener(ShareResult);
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

        public void Refresh()
        {
            if (scoreService == null)
            {
                return;
            }

            if (finalScoreText != null)
            {
                finalScoreText.text = $"最終スコア: {scoreService.CurrentScore}";
            }

            if (highScoreText != null)
            {
                highScoreText.text = $"ハイスコア: {scoreService.HighScore}";
            }

            if (newRecordText != null)
            {
                newRecordText.gameObject.SetActive(scoreService.IsNewHighScore);
            }
        }

        public void ShareResult()
        {
            int score = scoreService != null ? scoreService.CurrentScore : 0;
            Application.OpenURL(ShareUrlBuilder.BuildXShareUrl(score, gameUrl));
        }

        private void HandleScreenChanged(ScreenId previous, ScreenId current)
        {
            if (current == ScreenId.Result)
            {
                Refresh();
            }
        }
    }
}
