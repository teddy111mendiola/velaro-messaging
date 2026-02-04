using System;
using System.Collections.Generic;
using System.Linq;
using TimeZoneConverter;
using Velaro.Messaging.Data;

namespace Velaro.Messaging.Services
{
    public class AutoResponseService(List<AutoResponse> autoResponses)
    {
        public AutoResponse GetAutoResponseForDate(DateTime utcDate)
        {
            if (utcDate.Kind != DateTimeKind.Utc)
            {
                throw new Exception("utcDate.Kind must be Utc.");
            }

            return autoResponses.FirstOrDefault(autoResponse => IsMatch(autoResponse, utcDate));
        }

        private bool IsMatch(AutoResponse autoResponse, DateTime utcDate)
        {
            var tzi = TZConvert.GetTimeZoneInfo(autoResponse.Timezone);
            var localDate = TimeZoneInfo.ConvertTimeFromUtc(utcDate, tzi);
            var daysOfWeekArr = autoResponse.ParseDaysOfWeek();

            if (autoResponse.SpecificDay != null)
            {
                if (localDate.Day != autoResponse.SpecificDay)
                {
                    return false;
                }

                if (localDate.Month != autoResponse.SpecificMonth)
                {
                    return false;
                }

                if (localDate.Year != autoResponse.SpecificYear)
                {
                    return false;
                }
            }
            else if (!daysOfWeekArr.Contains(localDate.DayOfWeek))
            {
                return false;
            }

            if (!autoResponse.IsAllDay)
            {
                var start = TimeSpan.FromMinutes(autoResponse.StartMinutes);
                var end = TimeSpan.FromMinutes(autoResponse.EndMinutes);

                if (start >= localDate.TimeOfDay || end <= localDate.TimeOfDay)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
