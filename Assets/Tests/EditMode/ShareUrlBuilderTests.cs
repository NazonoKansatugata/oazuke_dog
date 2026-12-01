using NUnit.Framework;
using OazukeDog.Result;

namespace OazukeDog.Tests
{
    public sealed class ShareUrlBuilderTests
    {
        [Test]
        public void BuildXShareUrl_IncludesScoreAndEncodedText()
        {
            string url = ShareUrlBuilder.BuildXShareUrl(12);

            Assert.That(url, Does.StartWith("https://twitter.com/intent/tweet?text="));
            Assert.That(url, Does.Contain("12"));
            Assert.That(url, Does.Not.Contain("！"));
        }

        [Test]
        public void BuildXShareUrl_AppendsEncodedGameUrl()
        {
            string url = ShareUrlBuilder.BuildXShareUrl(
                3,
                "https://example.com/game?id=dog");

            Assert.That(url, Does.Contain("&url=https%3A%2F%2Fexample.com%2Fgame%3Fid%3Ddog"));
        }

        [Test]
        public void BuildXShareUrl_NegativeScoreIsClamped()
        {
            string url = ShareUrlBuilder.BuildXShareUrl(-10);

            Assert.That(url, Does.Contain("0"));
        }
    }
}
