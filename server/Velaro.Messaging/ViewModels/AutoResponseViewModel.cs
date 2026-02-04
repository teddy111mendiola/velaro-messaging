using Velaro.Messaging.Data;

namespace Velaro.Messaging.ViewModels
{
    public class AutoResponseViewModel
    {
        public AutoResponseViewModel()
        {
        }

        public AutoResponseViewModel(AutoResponse autoResponse)
        {
            Id = autoResponse.Id;
            GroupId = autoResponse.GroupId;
            Timezone = autoResponse.Timezone;
            Title = autoResponse.Title;
            EndMinutes = autoResponse.EndMinutes;
            MessageText = autoResponse.MessageText;
            SpecificDay = autoResponse.SpecificDay;
            SpecificMonth = autoResponse.SpecificMonth;
            SpecificYear = autoResponse.SpecificYear;
            StartMinutes = autoResponse.StartMinutes;
            DaysOfWeek = autoResponse.DaysOfWeek;
            IsAllDay = autoResponse.IsAllDay;
        }

        public int Id { get; set; }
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