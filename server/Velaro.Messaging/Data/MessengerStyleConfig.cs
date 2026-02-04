using System.ComponentModel.DataAnnotations;
using Velaro.Messaging.Utilities;

namespace Velaro.Messaging.Data
{
    public class MessengerStyleConfig
    {
        public int Id { get; set; }
        public int SiteId { get; set; }
        public string Name { get; set; }
        public string LogoUrl { get; set; }
        public string QueueGraphicUrl { get; set; }
        public string BackgroundColor { get; set; } = "#2765eb";
        public string ActionColor { get; set; } = "#2765eb";
        public string LauncherPosition { get; set; } = "Right";
        public int SideSpacing { get; set; } = 20;
        public int BottomSpacing { get; set; } = 20;
        public bool ShowAgentTyping { get; set; } = false;
        public bool ShowAgentMessageStatus { get; set; } = false;
        public string Domain { get; set; }
        [MaxLength(StringMaxLengthConstants.Hex)]
        public string HeaderTextColor { get; set; }
        [MaxLength(StringMaxLengthConstants.Hex)]
        public string BodyTextColor { get; set; }
        public bool UseContrastedColorHeader { get; set; } = true;
        public bool UseContrastedColorBody { get; set; } = true;
        public bool ShowLogo { get; set; } = true;
        public bool EnableClickToCall { get; set; } = true;

        public static string GetLogoBlobName(int siteId, int id)
        {
            return $"tenants/{siteId}/messenger/{id.ToString() ?? "default"}/logo";
        }
        
        public static string GetQueueGraphicBlobName(int siteId, int id)
        {
            return $"tenants/{siteId}/messenger/{id.ToString() ?? "default"}/queue-graphic";
        }
    }
}
