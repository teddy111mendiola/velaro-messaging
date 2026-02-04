using System.Collections.Generic;

namespace Velaro.Messaging.Data
{
    public class WorkSchedule
    {
        public WorkSchedule()
        {
            WorkScheduleUsers = new HashSet<WorkScheduleUser>();
            WorkScheduleShifts = new HashSet<WorkScheduleShift>();
        }

        public int Id { get; set; }
        public int SiteId { get; set; }
        public string Name { get; set; }
        public virtual ICollection<WorkScheduleUser> WorkScheduleUsers { get; set; }
        public virtual ICollection<WorkScheduleShift> WorkScheduleShifts { get; set; }
    }
}
