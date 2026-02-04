using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;
using Velaro.Messaging.Utilities;

namespace Velaro.Messaging.Data
{
    public class AutomationJob
    {
        public string Id { get; set; }

        public int? BotId { get; set; }
        public int? AIConfigurationId { get; set; }
        public string AutomationStatus { get; set; }
        public string QuickRepliesBlob { get; set; }
        public string RequestedDataBlob { get; set; }

        [NotMapped]
        public string[] QuickReplies =>
            string.IsNullOrWhiteSpace(QuickRepliesBlob)
                ? default
                : JsonConvert.DeserializeObject<string[]>(QuickRepliesBlob);

        [NotMapped]
        public DataFieldRequest[] RequestedData =>
            string.IsNullOrWhiteSpace(RequestedDataBlob)
                ? default
                : JsonConvert.DeserializeObject<DataFieldRequest[]>(RequestedDataBlob);

        public virtual BotProfile Bot { get; set; }
        public virtual AIConfiguration AIConfiguration { get; set; }
    }

    public class DataFieldRequest
    {
        public string Name { get; set; } = null!;
        public string Type { get; set; } = null!; //string | email | number | set
    }
}