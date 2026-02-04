using System.Collections.Generic;
namespace Velaro.Messaging.Utilities;

public class TimezoneHelper
{
    public string GetTimezoneAbbreviation(string timezone)
    {
        return string.IsNullOrEmpty(timezone) ? "" : TimeZoneAbbreviations.GetValueOrDefault(timezone, "");
    }
    
    private static readonly Dictionary<string, string> TimeZoneAbbreviations = new()
    {
        { "Eastern Standard Time", "EST" },
        { "Central Standard Time", "CST" },
        { "Mountain Standard Time", "MST" },
        { "Pacific Standard Time", "PST" },
        { "GMT Standard Time", "GMT" },
        { "UTC", "UTC" }
    };
}