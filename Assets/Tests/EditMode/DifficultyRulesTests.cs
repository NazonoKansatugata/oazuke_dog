using NUnit.Framework;
using OazukeDog.Difficulty;

namespace OazukeDog.Tests
{
    public sealed class DifficultyRulesTests
    {
        private static readonly float[] BaseDelays = { 1.5f, 1f, 0.7f, 0.5f };
        private static readonly float[] TimeThresholds = { 15f, 30f, 45f, 60f };
        private static readonly float[] Multipliers = { 1f, 0.9f, 0.8f, 0.7f, 0.6f };

        [TestCase(0f, DangerLevel.Safe)]
        [TestCase(20f, DangerLevel.Safe)]
        [TestCase(20.01f, DangerLevel.Safe)]
        [TestCase(21f, DangerLevel.Caution)]
        [TestCase(40f, DangerLevel.Caution)]
        [TestCase(41f, DangerLevel.Danger)]
        [TestCase(60f, DangerLevel.Danger)]
        [TestCase(61f, DangerLevel.VeryDanger)]
        [TestCase(80f, DangerLevel.VeryDanger)]
        [TestCase(81f, DangerLevel.Desperate)]
        [TestCase(99f, DangerLevel.Desperate)]
        [TestCase(100f, DangerLevel.Mouth)]
        public void Classify_UsesExpectedBoundary(float distance, DangerLevel expected)
        {
            Assert.That(DifficultyRules.Classify(distance), Is.EqualTo(expected));
        }

        [TestCase(20f, 0f, float.PositiveInfinity)]
        [TestCase(21f, 0f, 1.5f)]
        [TestCase(40f, 0f, 1.5f)]
        [TestCase(41f, 0f, 1f)]
        [TestCase(60f, 0f, 1f)]
        [TestCase(61f, 0f, 0.7f)]
        [TestCase(80f, 0f, 0.7f)]
        [TestCase(81f, 0f, 0.5f)]
        [TestCase(99f, 0f, 0.5f)]
        [TestCase(100f, 0f, float.PositiveInfinity)]
        public void CalculateDelay_UsesDistanceBand(
            float distance,
            float elapsed,
            float expected)
        {
            float actual = DifficultyRules.CalculateDelay(
                distance,
                elapsed,
                BaseDelays,
                TimeThresholds,
                Multipliers,
                0.25f);

            Assert.That(actual, Is.EqualTo(expected).Within(0.0001f));
        }

        [TestCase(0f, 1f)]
        [TestCase(14.99f, 1f)]
        [TestCase(15f, 0.9f)]
        [TestCase(30f, 0.8f)]
        [TestCase(45f, 0.7f)]
        [TestCase(60f, 0.6f)]
        [TestCase(600f, 0.6f)]
        public void ElapsedMultiplier_UsesTimeBands(float elapsed, float expected)
        {
            Assert.That(
                DifficultyRules.ElapsedMultiplier(elapsed, TimeThresholds, Multipliers),
                Is.EqualTo(expected).Within(0.0001f));
        }

        [Test]
        public void CalculateDelay_AppliesElapsedMultiplier()
        {
            float delay = DifficultyRules.CalculateDelay(
                70f,
                40f,
                BaseDelays,
                TimeThresholds,
                Multipliers,
                0.25f);

            Assert.That(delay, Is.EqualTo(0.56f).Within(0.0001f));
        }

        [Test]
        public void CalculateDelay_ClampsToHumanMinimum()
        {
            float delay = DifficultyRules.CalculateDelay(
                90f,
                100f,
                BaseDelays,
                TimeThresholds,
                Multipliers,
                0.35f);

            Assert.That(delay, Is.EqualTo(0.35f).Within(0.0001f));
        }

        [TestCase(80f, 60f)]
        [TestCase(60f, 40f)]
        [TestCase(40f, 20f)]
        [TestCase(20f, 20f)]
        public void NextFollowUpDistance_StepsForwardAndStopsAtTwenty(
            float current,
            float expected)
        {
            Assert.That(
                DifficultyRules.NextFollowUpDistance(current, 20f, 20f),
                Is.EqualTo(expected));
        }

        [Test]
        public void BiteOutline_SubtractsTargetOffset()
        {
            Assert.That(
                OazukeDog.Characters.BiteAttackOutline.Calculate(80f, 5f),
                Is.EqualTo(75f));
        }
    }
}
