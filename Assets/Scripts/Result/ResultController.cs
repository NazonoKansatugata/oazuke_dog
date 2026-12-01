using System.Collections;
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
        [SerializeField] private RectTransform resultContent;
        [SerializeField, Min(0.05f)] private float entranceDuration = 0.32f;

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

            if (resultContent != null)
            {
                StartCoroutine(Entrance());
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

        private IEnumerator Entrance()
        {
            resultContent.localScale = Vector3.one * 0.86f;
            float elapsed = 0f;
            while (elapsed < entranceDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(elapsed / entranceDuration);
                float eased = 1f - Mathf.Pow(1f - progress, 3f);
                float scale = Mathf.Lerp(0.86f, 1f, eased) +
                    Mathf.Sin(progress * Mathf.PI) * 0.06f;
                resultContent.localScale = Vector3.one * scale;
                yield return null;
            }

            resultContent.localScale = Vector3.one;
        }
    }
}
