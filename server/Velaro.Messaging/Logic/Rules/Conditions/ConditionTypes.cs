using Newtonsoft.Json;

namespace Velaro.Messaging.Logic.Rules.Conditions;

public static class ConditionTypes
{
    public const string Channel = "channel";
    public const string Country = "country";
    public const string Language = "language";
    public const string Domain = "domain";
    public const string Url = "url";
    public const string DayOfWeek = "dayOfWeek";
    public const string TimeOfDay = "timeOfDay";
    public const string Date = "date";
    public const string Attribute = "attribute";
    public const string Team = "team";
    public const string TimeOnPage = "timeOnPage";
    public const string TeamAvailability = "teamAvailability";
}

public static class ConditionDeserializer
{
    public static Condition Deserialize(string type, string data)
    {
        return type switch
        {
            ConditionTypes.Channel => JsonConvert.DeserializeObject<ChannelCondition>(data),
            ConditionTypes.Domain => JsonConvert.DeserializeObject<DomainCondition>(data),
            ConditionTypes.Url => JsonConvert.DeserializeObject<UrlCondition>(data),
            ConditionTypes.DayOfWeek => JsonConvert.DeserializeObject<DayOfWeekCondition>(data),
            ConditionTypes.TimeOfDay => JsonConvert.DeserializeObject<TimeOfDayCondition>(data),
            ConditionTypes.Date => JsonConvert.DeserializeObject<DateCondition>(data),
            ConditionTypes.Attribute => JsonConvert.DeserializeObject<AttributeCondition>(data),
            ConditionTypes.Team => JsonConvert.DeserializeObject<TeamCondition>(data),
            ConditionTypes.TimeOnPage => JsonConvert.DeserializeObject<TimeOnPageCondition>(data),
            ConditionTypes.TeamAvailability => JsonConvert.DeserializeObject<TeamAvailabilityCondition>(data),
            ConditionTypes.Country => JsonConvert.DeserializeObject<CountryCondition>(data),
            ConditionTypes.Language => JsonConvert.DeserializeObject<LanguageCondition>(data),
            _ => throw new ConditionException("Invalid condition type")
        };
    }
}