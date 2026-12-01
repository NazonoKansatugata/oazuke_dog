using NUnit.Framework;
using OazukeDog.Characters;
using UnityEngine;

namespace OazukeDog.Tests
{
    public sealed class CharacterCarouselLayoutTests
    {
        [Test]
        public void Position_SelectedCharacterIsAtFrontCenter()
        {
            Vector2 position = CharacterCarouselLayout.Position(1, 1, 3, 330f, 110f);

            Assert.That(position.x, Is.EqualTo(0f).Within(0.0001f));
            Assert.That(position.y, Is.EqualTo(-110f).Within(0.0001f));
        }

        [Test]
        public void Position_LeftAndRightCharactersAreSymmetric()
        {
            Vector2 right = CharacterCarouselLayout.Position(1, 0, 3, 330f, 110f);
            Vector2 left = CharacterCarouselLayout.Position(2, 0, 3, 330f, 110f);

            Assert.That(right.x, Is.EqualTo(-left.x).Within(0.0001f));
            Assert.That(right.y, Is.EqualTo(left.y).Within(0.0001f));
        }

        [Test]
        public void Depth_SelectedCharacterIsNearest()
        {
            Assert.That(CharacterCarouselLayout.Depth(0, 0, 3), Is.EqualTo(1f).Within(0.0001f));
            Assert.That(CharacterCarouselLayout.Depth(1, 0, 3), Is.LessThan(1f));
            Assert.That(CharacterCarouselLayout.Depth(2, 0, 3), Is.LessThan(1f));
        }

        [Test]
        public void Position_EmptyCarouselReturnsOrigin()
        {
            Assert.That(
                CharacterCarouselLayout.Position(0, 0, 0, 330f, 110f),
                Is.EqualTo(Vector2.zero));
        }
    }
}
