namespace Velaro.Messaging.ViewModels
{
    public class AutoResponseForm
    {
        public int? GroupId { get; set; }
        public string Timezone { get; set; }
        public string Title { get; set; }
        public double EndMinutes { get; set; }
        public string MessageText { get; set; }
        public int? SpecificDay { get; set; }
        public int? SpecificMonth { get; set; }
        public int? SpecificYear { get; set; }
        public double StartMinutes { get; set; }
        public string DaysOfWeek { get; set; }
        public bool IsAllDay { get; set; }
    }
}
