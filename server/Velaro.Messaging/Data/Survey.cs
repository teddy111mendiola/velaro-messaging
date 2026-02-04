using System.Collections.Generic;

namespace Velaro.Messaging.Data
{
    public class Survey
    {
        public int Id { get; set; }
        public int SiteId { get; set; }
        public string Name { get; set; }
        public virtual ICollection<SurveyQuestion> Questions { get; set; }
    }
    
    public class SurveyQuestion
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Options { get; set; }
        public string CrmOptions { get; set; }
        public string Text { get; set; }
        public string Variable { get; set; }
        public bool Required { get; set; }
        public virtual Survey Survey { get; set; }
    }

}
