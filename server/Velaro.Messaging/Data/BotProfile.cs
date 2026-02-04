using System.Collections.Generic;

namespace Velaro.Messaging.Data
{
    public class BotProfile
    {
        public int Id { get; set; }
        public int SiteId { get; set; }
        public int? TeamId { get; set; }

        public string Name { get; set; }

        public string Picture { get; set; } =
            "https://velaromessagingstaging.blob.core.windows.net/images/default-bot-pfp.png";

        public string Language { get; set; } = "en";

        public virtual Team Team { get; set; }
        public virtual ICollection<AutomationJob> AutomationJobs { get; set; } = new List<AutomationJob>();
    }
}