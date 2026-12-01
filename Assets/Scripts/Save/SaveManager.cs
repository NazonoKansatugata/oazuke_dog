using UnityEngine;

namespace OazukeDog.Save
{
    public sealed class SaveManager : MonoBehaviour
    {
        private const string HighScoreKey = "oazuke_dog.high_score";
        private const string SelectedCharacterKey = "oazuke_dog.selected_character";

        public int LoadHighScore()
        {
            return Mathf.Max(0, PlayerPrefs.GetInt(HighScoreKey, 0));
        }

        public void SaveHighScore(int score)
        {
            int sanitized = Mathf.Max(0, score);
            if (sanitized <= LoadHighScore())
            {
                return;
            }

            PlayerPrefs.SetInt(HighScoreKey, sanitized);
            PlayerPrefs.Save();
        }

        public string LoadSelectedCharacter(string fallback = "")
        {
            return PlayerPrefs.GetString(SelectedCharacterKey, fallback);
        }

        public void SaveSelectedCharacter(string characterId)
        {
            PlayerPrefs.SetString(SelectedCharacterKey, characterId ?? string.Empty);
            PlayerPrefs.Save();
        }
    }
}
