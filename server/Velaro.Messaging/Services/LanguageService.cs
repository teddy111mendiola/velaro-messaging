using System;
using System.Collections.Generic;
using System.Linq;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services;

public class LanguageService
{
    #region list
    //http://www.lingoes.net/en/translator/langcode.htm
    private static readonly HashSet<LanguageModel> Languages =
    [
        new()
            {
                Display = "Afrikaans",
                DefaultISOCode = "af",
                ISOCodes = ["af", "af-ZA"]
            },


            new()
            {
                Display = "Arabic",
                DefaultISOCode = "ar",
                ISOCodes =
                [
                    "ar", "ar-AE", "ar-BH", "ar-DZ", "ar-EG", "ar-IQ", "ar-JO", "ar-KW", "ar-LB", "ar-LY", "ar-MA",
                    "ar-OM", "ar-QA", "ar-SA", "ar-SY", "ar-TN", "ar-YE"
                ]
            },


            new()
            {
                Display = "Azeri",
                DefaultISOCode = "az",
                ISOCodes = ["az", "az-AZ"]
            },


            new()
            {
                Display = "Belarusian",
                DefaultISOCode = "be",
                ISOCodes = ["be", "be-BY"]
            },


            new()
            {
                Display = "Bulgarian",
                DefaultISOCode = "bg",
                ISOCodes = ["bg", "bg-BG", "bg-BA"]
            },


            new()
            {
                Display = "Catalan",
                DefaultISOCode = "ca",
                ISOCodes = ["ca", "ca-ES"]
            },


            new()
            {
                Display = "Czech",
                DefaultISOCode = "cs",
                ISOCodes = ["cs", "cs-CZ"]
            },


            new()
            {
                Display = "Welsh",
                DefaultISOCode = "cy",
                ISOCodes = ["cy", "cy-GB"]
            },


            new()
            {
                Display = "Danish",
                DefaultISOCode = "da",
                ISOCodes = ["da", "da-DK"]
            },


            new()
            {
                Display = "German",
                DefaultISOCode = "de",
                ISOCodes = ["de", "de-AT", "de-AT", "de-CH", "de-DE", "de-LI", "de-LU"]
            },


            new()
            {
                Display = "Divehi",
                DefaultISOCode = "dv",
                ISOCodes = ["dv", "dv-MN"]
            },


            new()
            {
                Display = "Greek",
                DefaultISOCode = "el",
                ISOCodes = ["el", "el-GR"]
            },


            new()
            {
                Display = "English",
                DefaultISOCode = "en",
                ISOCodes =
                [
                    "en", "en-US", "en-CB", "en-AU", "en-BZ", "en-CA", "en-CB", "en-GB", "en-IE", "en-JM", "en-NZ",
                    "en-PH", "en-TT", "en-ZA", "en-ZW"
                ]
            },


            new()
            {
                Display = "Esperanto",
                DefaultISOCode = "eo",
                ISOCodes = ["eo"]
            },


            new()
            {
                Display = "Spanish",
                DefaultISOCode = "es",
                ISOCodes =
                [
                    "es", "es-AR", "es-BO", "es-CL", "es-CO", "es-CR", "es-DO", "es-EC", "es-ES", "es-GT", "es-HN",
                    "es-NI", "es-PA", "es-PE", "es-PR", "es-PY", "es-SV", "es-UY", "es-VE"
                ]
            },


            new()
            {
                Display = "Spanish (Mexico)",
                DefaultISOCode = "es-MX",
                ISOCodes = ["es-MX"]
            },


            new()
            {
                Display = "Estonian",
                DefaultISOCode = "et",
                ISOCodes = ["et", "et-EE"]
            },


            new()
            {
                Display = "Basque",
                DefaultISOCode = "eu",
                ISOCodes = ["eu", "eu-ES"]
            },


            new()
            {
                Display = "Farsi",
                DefaultISOCode = "fa",
                ISOCodes = ["fa", "fa-IR"]
            },


            new()
            {
                Display = "Finnish",
                DefaultISOCode = "fi",
                ISOCodes = ["fi", "fi-FI"]
            },


            new()
            {
                Display = "Faroese",
                DefaultISOCode = "fo",
                ISOCodes = ["fo", "fo-FO"]
            },


            new()
            {
                Display = "French",
                DefaultISOCode = "fr",
                ISOCodes =
                [
                    "fr", "fr-BE", "fr-CH", "fr-FR", "fr-LU", "fr-MC"
                ]
            },


            new()
            {
                Display = "French (Canada)",
                DefaultISOCode = "fr-CA",
                ISOCodes = ["fr-CA"]
            },


            new()
            {
                Display = "Galician",
                DefaultISOCode = "gl",
                ISOCodes = ["gl", "gl-ES"]
            },


            new()
            {
                Display = "Gujarati",
                DefaultISOCode = "gu",
                ISOCodes = ["gu", "gu-IN"]
            },


            new()
            {
                Display = "Hebrew",
                DefaultISOCode = "he",
                ISOCodes = ["he", "he-IL"]
            },


            new()
            {
                Display = "Hindi",
                DefaultISOCode = "hi",
                ISOCodes = ["hi", "hi-IN"]
            },


            new()
            {
                Display = "Croatian",
                DefaultISOCode = "hr",
                ISOCodes = ["hr", "hr-BA", "hr-HR"]
            },


            new()
            {
                Display = "Hungarian",
                DefaultISOCode = "hu",
                ISOCodes = ["hu", "hu-HU"]
            },


            new()
            {
                Display = "Armenian",
                DefaultISOCode = "hy",
                ISOCodes = ["hy", "hy-AM"]
            },


            new()
            {
                Display = "Indonesian",
                DefaultISOCode = "id",
                ISOCodes = ["id", "id-ID"]
            },


            new()
            {
                Display = "Icelandic",
                DefaultISOCode = "is",
                ISOCodes = ["is", "is-IS"]
            },


            new()
            {
                Display = "Italian",
                DefaultISOCode = "it",
                ISOCodes = ["it", "it-CH", "it-IT"]
            },


            new()
            {
                Display = "Japanese",
                DefaultISOCode = "ja",
                ISOCodes = ["ja", "ja-JP"]
            },


            new()
            {
                Display = "Georgian",
                DefaultISOCode = "ka",
                ISOCodes = ["ka", "ka-GE"]
            },


            new()
            {
                Display = "Kazakh",
                DefaultISOCode = "kk",
                ISOCodes = ["kk", "kk-KZ"]
            },


            new()
            {
                Display = "Kannada",
                DefaultISOCode = "kn",
                ISOCodes = ["kn", "kn-KN"]
            },


            new()
            {
                Display = "Korean",
                DefaultISOCode = "ko",
                ISOCodes = ["ko", "ko-KR"]
            },


            new()
            {
                Display = "Konkani",
                DefaultISOCode = "kok",
                ISOCodes = ["kok", "kok-IN"]
            },


            new()
            {
                Display = "Kyrgyz",
                DefaultISOCode = "ky",
                ISOCodes = ["ky", "ky-KG"]
            },


            new()
            {
                Display = "Lithuanian",
                DefaultISOCode = "lt",
                ISOCodes = ["lt", "lt-LT"]
            },


            new()
            {
                Display = "Latvian",
                DefaultISOCode = "lv",
                ISOCodes = ["lv", "lv-LV"]
            },


            new()
            {
                Display = "Maori",
                DefaultISOCode = "mi",
                ISOCodes = ["mi", "mi-NZ"]
            },


            new()
            {
                Display = "FYRO Macedonian",
                DefaultISOCode = "mk",
                ISOCodes = ["mk", "mk-MK"]
            },


            new()
            {
                Display = "Mongolian",
                DefaultISOCode = "mn",
                ISOCodes = ["mn", "mn-MN"]
            },


            new()
            {
                Display = "Marathi",
                DefaultISOCode = "mr",
                ISOCodes = ["mr", "mr-IN"]
            },


            new()
            {
                Display = "Malay",
                DefaultISOCode = "ms",
                ISOCodes = ["ms", "ms-BN", "ms-MY"]
            },


            new()
            {
                Display = "Maltese",
                DefaultISOCode = "mt",
                ISOCodes = ["mt", "mt-MT"]
            },


            new()
            {
                Display = "Norwegian",
                DefaultISOCode = "nb",
                ISOCodes = ["nb", "nb-NO", "nn-NO"]
            },


            new()
            {
                Display = "Dutch",
                DefaultISOCode = "nl",
                ISOCodes = ["nl", "nl-BE", "nl-NL"]
            },


            new()
            {
                Display = "Northern Sotho",
                DefaultISOCode = "ns",
                ISOCodes = ["ns", "ns-ZA"]
            },


            new()
            {
                Display = "Punjabi",
                DefaultISOCode = "pa",
                ISOCodes = ["pa", "pa-IN"]
            },


            new()
            {
                Display = "Polish",
                DefaultISOCode = "pl",
                ISOCodes = ["pl", "pl-PL"]
            },


            new()
            {
                Display = "Pashto",
                DefaultISOCode = "ps",
                ISOCodes = ["ps", "ps-AR"]
            },


            new()
            {
                Display = "Portuguese",
                DefaultISOCode = "pt",
                ISOCodes = ["pt", "pt-BR", "pt-PT"]
            },


            new()
            {
                Display = "Quechua",
                DefaultISOCode = "qu",
                ISOCodes = ["qu", "qu-BO", "qu-EC", "qu-PE"]
            },


            new()
            {
                Display = "Romanian",
                DefaultISOCode = "ro",
                ISOCodes = ["ro", "ro-RO"]
            },


            new()
            {
                Display = "Russian",
                DefaultISOCode = "ru",
                ISOCodes = ["ru", "ru-RU"]
            },


            new()
            {
                Display = "Sanskrit",
                DefaultISOCode = "sa",
                ISOCodes = ["sa", "sa-IN"]
            },


            new()
            {
                Display = "Sami",
                DefaultISOCode = "se",
                ISOCodes = ["se", "se-FI", "se-NO", "se-SE"]
            },


            new()
            {
                Display = "Slovak",
                DefaultISOCode = "sk",
                ISOCodes = ["sk", "sk-SK"]
            },


            new()
            {
                Display = "Slovenian",
                DefaultISOCode = "sl",
                ISOCodes = ["sl", "sl-SI"]
            },


            new()
            {
                Display = "Albanian",
                DefaultISOCode = "sq",
                ISOCodes = ["sq", "aq-AL"]
            },


            new()
            {
                Display = "Serbian",
                DefaultISOCode = "sr-BA",
                ISOCodes = ["sr-BA", "sr-SP"]
            },


            new()
            {
                Display = "Swedish",
                DefaultISOCode = "sv",
                ISOCodes = ["sv", "sv-FI", "sv-SE"]
            },


            new()
            {
                Display = "Swahili",
                DefaultISOCode = "sw",
                ISOCodes = ["sw", "sw-KE"]
            },


            new()
            {
                Display = "Syriac",
                DefaultISOCode = "syr",
                ISOCodes = ["syr", "syr-SY"]
            },


            new()
            {
                Display = "Tamil",
                DefaultISOCode = "ta",
                ISOCodes = ["ta", "ta-IN"]
            },


            new()
            {
                Display = "Telugu",
                DefaultISOCode = "te",
                ISOCodes = ["te", "te-IN"]
            },


            new()
            {
                Display = "Thai",
                DefaultISOCode = "th",
                ISOCodes = ["th", "th-TH"]
            },


            new()
            {
                Display = "Tagalog",
                DefaultISOCode = "tl",
                ISOCodes = ["tl", "tl-PH", "fil", "fil-PH"]
            },


            new()
            {
                Display = "Tswana",
                DefaultISOCode = "tn",
                ISOCodes = ["tn", "tn-ZA"]
            },


            new()
            {
                Display = "Turkish",
                DefaultISOCode = "tr",
                ISOCodes = ["tr", "tr-TR"]
            },


            new()
            {
                Display = "Tatar",
                DefaultISOCode = "tt",
                ISOCodes = ["tt", "tt-RU"]
            },


            new()
            {
                Display = "Tsonga",
                DefaultISOCode = "ts",
                ISOCodes = ["ts"]
            },


            new()
            {
                Display = "Ukrainian",
                DefaultISOCode = "uk",
                ISOCodes = ["uk", "uk-UA"]
            },


            new()
            {
                Display = "Urdu",
                DefaultISOCode = "ur",
                ISOCodes = ["ur", "ur-PK"]
            },


            new()
            {
                Display = "Uzbek",
                DefaultISOCode = "uz",
                ISOCodes = ["uz", "uz-UZ"]
            },


            new()
            {
                Display = "Vietnamese",
                DefaultISOCode = "vi",
                ISOCodes = ["vi", "vi-VN"]
            },


            new()
            {
                Display = "Xhosa",
                DefaultISOCode = "xh",
                ISOCodes = ["xh", "xh-ZA"]
            },


            new()
            {
                Display = "Chinese (S)",
                DefaultISOCode = "zh-CN",
                ISOCodes = ["zh", "zh-CN", "zh-HK", "zh-MO", "zh-SG"]
            },


            new()
            {
                Display = "Chinese (T)",
                DefaultISOCode = "zh-TW",
                ISOCodes = ["zh-TW"]
            },


            new()
            {
                Display = "Zulu",
                DefaultISOCode = "zu",
                ISOCodes = ["zu", "zu-ZA"]
            }

    ];
    #endregion

    public const string DefaultLanguage = "en";
    private static readonly ILoggingService Logger = new LoggingService<LanguageService>();
    private static readonly List<LanguageViewModel> LanguageViewModels = BuildLanguageViewModels();
    private static readonly List<string> LanguageDisplayNames = BuildLanguageDisplayNames();

    public static List<string> GetLanguageDisplayNames()
    {
        return LanguageDisplayNames;
    }

    public static List<LanguageViewModel> GetLanguageViewModels()
    {
        return LanguageViewModels;
    }

    public static bool LanguageCodesFromSameLanguage(string code1, string code2)
    {
        var model1 = GetModel(code1);
        var model2 = GetModel(code2);

        if (model1 == null)
        {
            WarnMissingLanguage(code1);
            return true;
        }

        if (model2 == null)
        {
            WarnMissingLanguage(code2);
            return true;
        }

        return model1 == model2;
    }

    public static string GetLanguageDisplayName(string languageCode)
    {
        var model = GetModel(languageCode);

        if (model == null)
        {
            WarnMissingLanguage(languageCode);
            model = Languages.FirstOrDefault(x => x.DefaultISOCode == DefaultLanguage);
        }

        return model?.Display;
    }

    // The default codes are set up to be what google translate needs to work. We need to 
    // normalize all of the iso codes that come in to ones that google can use.
    public static string GetDefaultCodeForCode(string languageCode)
    {
        var model = GetModel(languageCode);

        if (model == null)
        {
            WarnMissingLanguage(languageCode);
            model = Languages.FirstOrDefault(x => x.DefaultISOCode == DefaultLanguage);
        }

        return model?.DefaultISOCode;
    }

    public static string GetLanguageCode(string displayName)
    {
        var model = Languages.FirstOrDefault(x => x.Display == displayName);

        if (model == null)
        {
            WarnMissingLanguage(displayName);
            model = Languages.FirstOrDefault(x => x.DefaultISOCode == DefaultLanguage);
        }

        return model?.DefaultISOCode;
    }

    public static bool IsLanguageSame(string firstLanguage, string secondLanguage)
    {
        var check = (GetDefaultCodeForCode(firstLanguage) == GetDefaultCodeForCode(secondLanguage));
        return check;
    }

    private static LanguageModel GetModel(string code)
    {
        return Languages.FirstOrDefault(x => x.ISOCodes.Contains(code, StringComparer.OrdinalIgnoreCase));
    }

    private static void WarnMissingLanguage(string lang)
    {
        Logger.Warn($"Warning: We did not find a language for {lang}!");
    }

    private static List<string> BuildLanguageDisplayNames()
    {
        return Languages.Select(x => x.Display).ToList();
    }

    private static List<LanguageViewModel> BuildLanguageViewModels()
    {
        return Languages.Select(x => new LanguageViewModel { Label = x.Display, Value = x.DefaultISOCode }).ToList();
    }
}

public class LanguageModel
{
    public string Display { get; set; }
    public string DefaultISOCode { get; set; }
    public HashSet<string> ISOCodes { get; set; }
}

public class LanguageViewModel
{
    public string Label { get; set; }
    public string Value { get; set; }
}