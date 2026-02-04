using System.ComponentModel.DataAnnotations;
using Velaro.Messaging.Utilities;

namespace Velaro.Messaging.Data
{
    public class MailgunIntegration
    {
        public int SiteId { get; set; }

        [MaxLength(StringMaxLengthConstants.Urls)]
        public string Domain { get; set; }
    }
}