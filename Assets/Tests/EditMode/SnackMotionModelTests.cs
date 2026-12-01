using NUnit.Framework;
using OazukeDog.Gameplay;

namespace OazukeDog.Tests
{
    public sealed class SnackMotionModelTests
    {
        [TestCase(-700f, -600f)]
        [TestCase(400f, 300f)]
        [TestCase(-100f, -100f)]
        public void ClampY_KeepsSnackInsideTrack(float pointerY, float expected)
        {
            Assert.That(
                SnackMotionModel.ClampY(pointerY, -600f, 300f),
                Is.EqualTo(expected).Within(0.0001f));
        }

        [TestCase(-600f, 0f)]
        [TestCase(-150f, 50f)]
        [TestCase(300f, 100f)]
        public void DistanceFromY_NormalizesTrackToPercent(float y, float expected)
        {
            Assert.That(
                SnackMotionModel.DistanceFromY(y, -600f, 300f),
                Is.EqualTo(expected).Within(0.0001f));
        }

        [Test]
        public void DistanceFromY_SupportsDescendingTrack()
        {
            Assert.That(
                SnackMotionModel.DistanceFromY(-150f, 300f, -600f),
                Is.EqualTo(50f).Within(0.0001f));
        }

        [TestCase(0f, SnackReleaseOutcome.Success)]
        [TestCase(1f, SnackReleaseOutcome.Success)]
        [TestCase(1.01f, SnackReleaseOutcome.Dropped)]
        [TestCase(99.9f, SnackReleaseOutcome.Dropped)]
        [TestCase(100f, SnackReleaseOutcome.Eaten)]
        public void ResolveRelease_UsesExpectedOutcome(
            float distance,
            SnackReleaseOutcome expected)
        {
            Assert.That(
                SnackMotionModel.ResolveRelease(distance, 1f),
                Is.EqualTo(expected));
        }

        [TestCase(0f, -600f)]
        [TestCase(50f, -150f)]
        [TestCase(100f, 300f)]
        public void YFromDistance_RoundTripsDistance(float distance, float expectedY)
        {
            Assert.That(
                SnackMotionModel.YFromDistance(distance, -600f, 300f),
                Is.EqualTo(expectedY).Within(0.0001f));
        }
    }
}
