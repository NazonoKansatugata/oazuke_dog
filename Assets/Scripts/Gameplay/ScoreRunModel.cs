using UnityEngine;

namespace OazukeDog.Gameplay
{
    public sealed class ScoreRunModel
    {
        public ScoreRunModel(int highScore)
        {
            HighScore = Mathf.Max(0, highScore);
        }

        public int Score { get; private set; }
        public int HighScore { get; private set; }
        public bool IsNewHighScore { get; private set; }
        public bool IsFinished { get; private set; }

        public void AddSuccess()
        {
            if (!IsFinished)
            {
                Score++;
            }
        }

        public bool Finish()
        {
            if (IsFinished)
            {
                return false;
            }

            IsFinished = true;
            IsNewHighScore = Score > HighScore;
            if (IsNewHighScore)
            {
                HighScore = Score;
            }

            return IsNewHighScore;
        }
    }
}
