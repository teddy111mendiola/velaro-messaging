using System.Collections.Generic;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Data
{
    public class SurveySubmission
    {
        public int Id { get; set; }
        public long ConversationBaseId { get; set; }
        public string Name { get; set; }
        public string Type { get; set; } //prechat | postchat
        public virtual ICollection<SurveyAnswer> Answers { get; set; }
        public virtual Contact Contact { get; set; }
        public virtual ConversationBase ConversationBase  { get; set; }
    }
    
    public class SurveyAnswer
    {
        public int Id { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public virtual SurveySubmission SurveySubmission { get; set; }
    }
}
