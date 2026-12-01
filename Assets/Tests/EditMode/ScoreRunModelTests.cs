using NUnit.Framework;
using OazukeDog.Gameplay;

namespace OazukeDog.Tests
{
    public sealed class ScoreRunModelTests
    {
        [Test]
        public void AddSuccess_IncreasesScore()
        {
            ScoreRunModel model = new ScoreRunModel(0);

            model.AddSuccess();
            model.AddSuccess();

            Assert.That(model.Score, Is.EqualTo(2));
        }

        [Test]
        public void Finish_UpdatesHighScore()
        {
            ScoreRunModel model = new ScoreRunModel(3);
            for (int i = 0; i < 5; i++)
            {
                model.AddSuccess();
            }

            bool isNewHighScore = model.Finish();

            Assert.That(isNewHighScore, Is.True);
            Assert.That(model.HighScore, Is.EqualTo(5));
            Assert.That(model.IsNewHighScore, Is.True);
        }

        [Test]
        public void Finish_BelowHighScoreDoesNotMarkNewRecord()
        {
            ScoreRunModel model = new ScoreRunModel(5);
            model.AddSuccess();

            bool isNewHighScore = model.Finish();

            Assert.That(isNewHighScore, Is.False);
            Assert.That(model.HighScore, Is.EqualTo(5));
            Assert.That(model.IsNewHighScore, Is.False);
        }

        [Test]
        public void AddSuccess_AfterFinishIsIgnored()
        {
            ScoreRunModel model = new ScoreRunModel(0);
            model.AddSuccess();
            model.Finish();

            model.AddSuccess();

            Assert.That(model.Score, Is.EqualTo(1));
        }

        [Test]
        public void Finish_CanOnlyFinalizeOnce()
        {
            ScoreRunModel model = new ScoreRunModel(0);
            model.AddSuccess();

            Assert.That(model.Finish(), Is.True);
            Assert.That(model.Finish(), Is.False);
        }
    }
}
