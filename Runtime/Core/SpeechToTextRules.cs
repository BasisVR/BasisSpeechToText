#nullable disable
using System.Collections.Generic;

namespace Basis.SpeechToText
{
    /// <summary>The settings' keys and values, and the languages offered.</summary>
    public static class SpeechToTextRules
    {
        public const string EnabledKey = "speechtotext";
        public const string LanguageKey = "speechtotextlanguage";
        public const string ToEnglishKey = "speechtotextenglish";
        public const string ModelKey = "speechtotextmodel";
        public const string OutputKey = "speechtotextoutput";

        public const string DetectLanguage = "auto";
        public const string OutputSend = "send";
        public const string OutputReview = "review";

        public static readonly IReadOnlyList<string> Languages = new[]
        {
            DetectLanguage, "ar", "bn", "zh", "cs", "da", "nl", "en", "fi", "fr", "de", "el", "hi", "hu", "id", "it",
            "ja", "ko", "no", "pl", "pt", "ro", "ru", "es", "sv", "tr", "uk", "ur", "vi",
        };

        /// <summary>The recognizer's language: null, to detect it, for "auto" and for anything it does not know.</summary>
        public static string RecognizerLanguage(string setting)
        {
            for (int i = 1; i < Languages.Count; i++)
            {
                if (Languages[i] == setting)
                {
                    return setting;
                }
            }
            return null;
        }

        /// <summary>How likely another language must be before a sentence counts as spoken in it.</summary>
        public const float SureOfLanguage = 0.9f;

        /// <summary>The menu's language ("es-MX", "zh-Hans") as the recognizer's, or null when it does not know it.</summary>
        public static string MenuLanguage(string code)
        {
            return string.IsNullOrEmpty(code) ? null : RecognizerLanguage(code.Split('-')[0]);
        }

        /// <summary>
        /// The language to write a sentence in: the likeliest one when that is clear. A short or noisy sentence can sound like any
        /// language, so an unclear one keeps the language last heard clearly, or the menu's before there is one.
        /// </summary>
        public static string SpokenLanguage(string likeliest, float probability, string heard, string menu)
        {
            return probability >= SureOfLanguage ? likeliest : heard ?? menu ?? likeliest;
        }

        /// <summary>
        /// Whether speech may be written down now. Chat reaches everyone, so what is said to some people only, or to no one, is
        /// never sent there; put in the message box it stays with the player.
        /// </summary>
        public static bool MayListen(bool muted, bool localOnly, bool talksToEveryone, string output)
        {
            return !muted && !localOnly && (talksToEveryone || output == OutputReview);
        }
    }
}
