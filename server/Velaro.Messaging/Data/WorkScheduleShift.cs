namespace Velaro.Messaging.Data
{
    public class WorkScheduleShift
    {
        public int Id { get; set; }
        public int WorkScheduleId { get; set; }
        public int DayOfWeek { get; set; }
        public int StartHour { get; set; }
        public int StartMinute { get; set; }
        public int LengthInMinutes { get; set; }

        public virtual WorkSchedule WorkSchedule { get; set; }
    }
}