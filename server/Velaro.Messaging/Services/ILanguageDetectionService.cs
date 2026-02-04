using System.Threading.Tasks;

namespace Velaro.Messaging.Services
{
    public interface ILanguageDetectionService
    {
        /// <summary>
        /// Detects the language of the given text
        /// </summary>
        /// <param name="text">The text to analyze</param>
        /// <returns>Language code (e.g., "es", "fr", "de") or "en" as fallback</returns>
        Task<string> DetectLanguageAsync(string text);

        /// <summary>
        /// Detects the language of the given text with confidence score
        /// </summary>
        /// <param name="text">The text to analyze</param>
        /// <returns>Tuple of (languageCode, confidence)</returns>
        Task<(string languageCode, float confidence)> DetectLanguageWithConfidenceAsync(string text);
    }
}
