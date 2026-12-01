using NUnit.Framework;
using OazukeDog.Input;
using UnityEngine;

namespace OazukeDog.Tests
{
    public sealed class SwipeGestureDetectorTests
    {
        [TestCase(0f, 100f, SwipeDirection.Up)]
        [TestCase(0f, -100f, SwipeDirection.Down)]
        [TestCase(-100f, 0f, SwipeDirection.Left)]
        [TestCase(100f, 0f, SwipeDirection.Right)]
        public void TryDetect_RecognizesCardinalDirections(
            float x,
            float y,
            SwipeDirection expected)
        {
            bool detected = SwipeGestureDetector.TryDetect(
                Vector2.zero,
                new Vector2(x, y),
                0.5f,
                50f,
                0.8f,
                out SwipeDirection actual);

            Assert.That(detected, Is.True);
            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void TryDetect_RejectsMovementBelowThreshold()
        {
            bool detected = SwipeGestureDetector.TryDetect(
                Vector2.zero,
                new Vector2(20f, 20f),
                0.2f,
                50f,
                0.8f,
                out SwipeDirection direction);

            Assert.That(detected, Is.False);
            Assert.That(direction, Is.EqualTo(SwipeDirection.None));
        }

        [Test]
        public void TryDetect_RejectsSlowSwipe()
        {
            bool detected = SwipeGestureDetector.TryDetect(
                Vector2.zero,
                Vector2.up * 200f,
                0.81f,
                50f,
                0.8f,
                out SwipeDirection direction);

            Assert.That(detected, Is.False);
            Assert.That(direction, Is.EqualTo(SwipeDirection.None));
        }

        [Test]
        public void TryDetect_UsesDominantAxis()
        {
            SwipeGestureDetector.TryDetect(
                Vector2.zero,
                new Vector2(80f, 120f),
                0.4f,
                50f,
                0.8f,
                out SwipeDirection direction);

            Assert.That(direction, Is.EqualTo(SwipeDirection.Up));
        }
    }
}
