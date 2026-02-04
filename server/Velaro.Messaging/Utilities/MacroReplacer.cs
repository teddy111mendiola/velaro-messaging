using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Velaro.Messaging.Utilities;

public static class MacroReplacer
{
    public enum WrapperType
    {
        CurlyBraces, // {{key}}
        SquareBrackets, // [[key]]
        AngleBrackets, // <<key>>
        Parentheses, // ((key))
        DollarBraces // ${key}
    }

    private static readonly Dictionary<WrapperType, (string left, string right)> WrapperPairs = new()
    {
        { WrapperType.CurlyBraces, ("{{", "}}") },
        { WrapperType.SquareBrackets, ("[[", "]]") },
        { WrapperType.AngleBrackets, ("<<", ">>") },
        { WrapperType.Parentheses, ("((", "))") },
        { WrapperType.DollarBraces, ("${", "}") }
    };

    public static string ReplaceMacros(string inputString, Func<string, string> replacementFunc,
        WrapperType wrapperType)
    {
        return ReplaceMacros(new List<string> { inputString }, replacementFunc, wrapperType).First();
    }

    public static List<string> ReplaceMacros(List<string> inputStrings, Func<string, string> replacementFunc,
        WrapperType wrapperType)
    {
        var (leftWrapper, rightWrapper) = WrapperPairs[wrapperType];

        var leftWrapperEscaped = Regex.Escape(leftWrapper);
        var rightWrapperEscaped = Regex.Escape(rightWrapper);

        var macroPattern = $"{leftWrapperEscaped}(.*?){rightWrapperEscaped}";

        return (from input in inputStrings
            where input != null
            select Regex.Replace(input, macroPattern, match =>
            {
                var key = match.Groups[1].Value;
                return replacementFunc(key) ?? match.Value;
            })).ToList();
    }
}