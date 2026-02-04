using System;
using System.Collections.Generic;
using System.Linq;
using Velaro.Messaging.Data;

namespace Velaro.Messaging.Services
{
    public interface IScheduleService
    {
        bool IsScheduled(List<WorkSchedule> schedules, DateTime scheduleTime);
    }

    public class ScheduleService : IScheduleService
    {
        public bool IsScheduled(List<WorkSchedule> schedules, DateTime scheduleTime)
        {
            if (schedules == null || !schedules.Any())
            {
                return false;
            }

            return schedules.Any(x => x.WorkScheduleShifts.Any(s => IsScheduleTimeWithinShift(s, scheduleTime)));
        }

        public static DateTime GetLatestDayOfWeek(DayOfWeek dayOfWeek, int hour, int minute, DateTime from)
        {
            var date = from;

            while (date.DayOfWeek != dayOfWeek)
            {
                date = date.AddDays(-1);
            }

            return new DateTime(date.Year, date.Month, date.Day, hour, minute, 0);
        }

        public static DateTime GetStartOfWeek()
        {
            var dt = DateTime.UtcNow;
            var diff = dt.DayOfWeek - DayOfWeek.Sunday;

            if (diff < 0)
            {
                diff += 7;
            }

            return dt.AddDays(-1 * diff).Date;
        }

        private bool IsScheduleTimeWithinShift(WorkScheduleShift shift, DateTime scheduleTime)
        {
            var start = GetLatestDayOfWeek((DayOfWeek)shift.DayOfWeek,
                shift.StartHour,
                shift.StartMinute,
                scheduleTime);

            var end = start + TimeSpan.FromMinutes(shift.LengthInMinutes);
            return scheduleTime >= start && scheduleTime <= end;
        }

        private bool IsScheduledForTimeFrame(DateTime start, DateTime end, DateTime scheduleTime)
        {
            var shiftLength = end - start;
            var shiftStart = GetLatestDayOfWeek(start.DayOfWeek, start.Hour, start.Minute, scheduleTime);
            var shiftEnd = shiftStart.Add(shiftLength);
            return scheduleTime >= shiftStart && scheduleTime <= shiftEnd;
        }
    }
}
