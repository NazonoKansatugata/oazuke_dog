using NUnit.Framework;
using OazukeDog.Characters;

namespace OazukeDog.Tests
{
    public sealed class CharacterSelectionModelTests
    {
        [Test]
        public void Move_WrapsForwardFromLastToFirst()
        {
            CharacterSelectionModel model = new CharacterSelectionModel(3, 2);

            bool moved = model.Move(1);

            Assert.That(moved, Is.True);
            Assert.That(model.SelectedIndex, Is.EqualTo(0));
        }

        [Test]
        public void Move_WrapsBackwardFromFirstToLast()
        {
            CharacterSelectionModel model = new CharacterSelectionModel(3, 0);

            bool moved = model.Move(-1);

            Assert.That(moved, Is.True);
            Assert.That(model.SelectedIndex, Is.EqualTo(2));
        }

        [Test]
        public void Move_WithSingleCharacterDoesNotChange()
        {
            CharacterSelectionModel model = new CharacterSelectionModel(1);

            bool moved = model.Move(1);

            Assert.That(moved, Is.False);
            Assert.That(model.SelectedIndex, Is.Zero);
        }

        [Test]
        public void SelectionModel_HandlesEmptyCatalog()
        {
            CharacterSelectionModel model = new CharacterSelectionModel(0);

            Assert.That(model.CanSelect, Is.False);
            Assert.That(model.SelectedIndex, Is.EqualTo(-1));
            Assert.That(model.Move(1), Is.False);
            Assert.That(model.Peek(1), Is.EqualTo(-1));
        }

        [TestCase(-4, 2)]
        [TestCase(-1, 2)]
        [TestCase(3, 0)]
        [TestCase(5, 2)]
        public void InitialIndex_IsWrapped(int initialIndex, int expected)
        {
            CharacterSelectionModel model = new CharacterSelectionModel(3, initialIndex);

            Assert.That(model.SelectedIndex, Is.EqualTo(expected));
        }
    }
}
