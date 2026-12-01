using NUnit.Framework;
using OazukeDog.Core;
using OazukeDog.Input;

namespace OazukeDog.Tests
{
    public sealed class ScreenTransitionTableTests
    {
        [TestCase(ScreenId.Title, ScreenId.CharacterSelect)]
        [TestCase(ScreenId.CharacterSelect, ScreenId.Game)]
        [TestCase(ScreenId.Result, ScreenId.Title)]
        public void TryGetNext_UpSwipeTransitionsForward(
            ScreenId current,
            ScreenId expected)
        {
            bool hasTransition = ScreenTransitionTable.TryGetNext(
                current,
                SwipeDirection.Up,
                false,
                out ScreenId next);

            Assert.That(hasTransition, Is.True);
            Assert.That(next, Is.EqualTo(expected));
        }

        [Test]
        public void TryGetNext_RejectsNavigationFromGameDuringPhase1()
        {
            bool hasTransition = ScreenTransitionTable.TryGetNext(
                ScreenId.Game,
                SwipeDirection.Up,
                false,
                out ScreenId next);

            Assert.That(hasTransition, Is.False);
            Assert.That(next, Is.EqualTo(ScreenId.Game));
        }

        [TestCase(SwipeDirection.Left)]
        [TestCase(SwipeDirection.Right)]
        [TestCase(SwipeDirection.Down)]
        public void TryGetNext_RejectsUnsupportedTitleGestures(SwipeDirection direction)
        {
            bool hasTransition = ScreenTransitionTable.TryGetNext(
                ScreenId.Title,
                direction,
                false,
                out ScreenId next);

            Assert.That(hasTransition, Is.False);
            Assert.That(next, Is.EqualTo(ScreenId.Title));
        }
    }
}
