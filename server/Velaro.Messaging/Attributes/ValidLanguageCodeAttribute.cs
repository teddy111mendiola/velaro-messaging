using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Velaro.Messaging.Attributes;

/// <summary>
/// Validates that a string is a supported language code for translation
/// </summary>
public class ValidLanguageCodeAttribute : ValidationAttribute
{
    private static readonly HashSet<string> ValidCodes = new()
    {
        "en", "es", "fr", "de", "it", "pt", "nl", "pl", "ru", "ar",
        "zh", "ja", "ko", "th", "vi", "tr", "sv", "no", "da", "fi",
        "el", "hu", "cs", "sk", "ro", "bg", "hr", "sr", "uk", "he",
        "fa", "hi", "bn", "id", "ms", "tl", "af", "ca", "eo"
    };

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value == null)
        {
            return new ValidationResult("Language code is required");
        }

        if (value is string languageCode && ValidCodes.Contains(languageCode.ToLower()))
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(
            $"'{value}' is not a valid language code. Supported codes: {string.Join(", ", ValidCodes.OrderBy(x => x))}"
        );
    }
}
