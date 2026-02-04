using System;
using System.Collections.Generic;
using System.Linq;

namespace Velaro.Messaging.Data
{
    public class AutoResponse
    {
        public int Id { get; set; }
        public int SiteId { get; set; }
        public int? GroupId { get; set; }
        public string Title { get; set; }
        public string MessageText { get; set; }
        public double StartMinutes { get; set; }
        public double EndMinutes { get; set; }
        public bool IsAllDay { get; set; }
        public string DaysOfWeek { get; set; }
        public int? SpecificDay { get; set; }
        public int? SpecificMonth { get; set; }
        public int? SpecificYear { get; set; }
        public string Timezone { get; set; } = "Etc/UTC";
        public virtual Team Team { get; set; }

        public IEnumerable<DayOfWeek> ParseDaysOfWeek()
        {
            if (string.IsNullOrWhiteSpace(DaysOfWeek))
            {
                return new List<DayOfWeek>();
            }

            return DaysOfWeek
                .Split(",")
                .Select(str => (DayOfWeek) Convert.ToInt32(str));
        }
    }
}
