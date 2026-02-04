using System;

namespace Velaro.Messaging.Services
{
    public class DateRangeGenerator(TimeZoneInfo timeZoneInfo = null, DateTime? relativeDate = null)
    {
        private readonly DateTime _relativeDate = relativeDate ?? DateTime.UtcNow;
        private readonly TimeZoneInfo _timeZoneInfo = timeZoneInfo ?? TimeZoneInfo.Utc;

        public (DateTime, DateTime) Today()
        {
            var currentDateTime = GetCurrentDateTime();
            var start = currentDateTime.Date;
            var end = start.AddDays(1).AddTicks(-1);
            return ConvertToUtc(start, end);
        }

        public (DateTime, DateTime) Yesterday()
        {
            var currentDateTime = GetCurrentDateTime();
            var start = currentDateTime.Date - TimeSpan.FromDays(1);
            var end = start.AddDays(1).AddTicks(-1);
            return ConvertToUtc(start, end);
        }

        public (DateTime, DateTime) ThisWeek()
        {
            var start = GetStartOfWeek();
            var end = start.AddDays(7).AddTicks(-1);
            return ConvertToUtc(start, end);
        }

        public (DateTime, DateTime) LastWeek()
        {
            var start = GetStartOfWeek().AddDays(-7);
            var end = start.AddDays(7).AddTicks(-1);
            return ConvertToUtc(start, end);
        }

        public (DateTime, DateTime) ThisMonth()
        {
            var currentDateTime = GetCurrentDateTime();
            var start = new DateTime(currentDateTime.Year, currentDateTime.Month, 1);
            var end = start.AddMonths(1).AddTicks(-1);
            return ConvertToUtc(start, end);
        }

        public (DateTime, DateTime) LastMonth()
        {
            var currentDateTime = GetCurrentDateTime();
            var start = new DateTime(currentDateTime.Year, currentDateTime.Month, 1).AddMonths(-1);
            var end = start.AddMonths(1).AddTicks(-1);
            return ConvertToUtc(start, end);
        }

        public (DateTime, DateTime) LastDays(int days)
        {
            var currentDateTime = GetCurrentDateTime();
            var end = currentDateTime.Date.AddDays(1).AddTicks(-1);
            var start = end.AddDays(-days);
            return ConvertToUtc(start, end);
        }

        private DateTime GetStartOfWeek()
        {
            var currentDateTime = GetCurrentDateTime();
            var diff = (7 + (currentDateTime.DayOfWeek - DayOfWeek.Sunday)) % 7;
            return currentDateTime.AddDays(-1 * diff).Date;
        }

        private DateTime GetCurrentDateTime()
        {
            var currentDateTime = TimeZoneInfo.ConvertTimeFromUtc(_relativeDate, _timeZoneInfo);
            return currentDateTime;
        }

        private (DateTime, DateTime) ConvertToUtc(DateTime startLocal, DateTime endLocal)
        {
            var startUtc = TimeZoneInfo.ConvertTimeToUtc(startLocal, _timeZoneInfo);
            var endUtc = TimeZoneInfo.ConvertTimeToUtc(endLocal, _timeZoneInfo);
            return (startUtc, endUtc);
        }
    }
}