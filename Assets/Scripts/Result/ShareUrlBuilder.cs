using System;

namespace OazukeDog.Result
{
    public static class ShareUrlBuilder
    {
        public static string BuildXShareUrl(int score, string gameUrl = "")
        {
            string message =
                $"「おあずけ！どっぐず（仮名）」で{Math.Max(0, score)}点！";
            string encodedMessage = Uri.EscapeDataString(message);
            string urlParameter = string.IsNullOrWhiteSpace(gameUrl)
                ? string.Empty
                : "&url=" + Uri.EscapeDataString(gameUrl);
            return "https://twitter.com/intent/tweet?text=" + encodedMessage + urlParameter;
        }
    }
}
