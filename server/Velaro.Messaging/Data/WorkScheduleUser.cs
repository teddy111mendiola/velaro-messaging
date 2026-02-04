namespace Velaro.Messaging.Data
{
    public class WorkScheduleUser
    {
        public int Id { get; set; }
        public int WorkScheduleId { get; set; }
        public int WorkspaceUserId { get; set; }

        public virtual WorkSchedule WorkSchedule { get; set; }
        public virtual WorkspaceUser WorkspaceUser { get; set; }
    }
}
