using Velaro.Messaging.Data;

namespace Velaro.Messaging.ViewModels
{
    public class MessengerStyleConfigViewModel
    {
        public MessengerStyleConfigViewModel()
        {
        }

        public MessengerStyleConfigViewModel(MessengerStyleConfig config)
        {
            BackgroundColor = config.BackgroundColor;
            ActionColor = config.ActionColor;
            LauncherPosition = config.LauncherPosition;
            SideSpacing = config.SideSpacing;
            BottomSpacing = config.BottomSpacing;
            LogoUrl = config.LogoUrl;
            ShowAgentTyping = config.ShowAgentTyping;
            ShowAgentMessageStatus = config.ShowAgentMessageStatus;
            Name = config.Name;
            Id = config.Id;
            Domain = config.Domain;
            QueueGraphicUrl = config.QueueGraphicUrl;
            HeaderTextColor = config.HeaderTextColor;
            BodyTextColor = config.BodyTextColor;
            UseContrastedColorHeader = config.UseContrastedColorHeader;
            UseContrastedColorBody = config.UseContrastedColorBody;
            ShowLogo = config.ShowLogo;
            EnableClickToCall = config.EnableClickToCall;
            
        }

        public int Id { get; set; }
        public string BackgroundColor { get; set; }
        public string ActionColor { get; set; }
        public string LauncherPosition { get; set; }
        public int SideSpacing { get; set; }
        public int BottomSpacing { get; set; }
        public string LogoUrl { get; set; }
        public bool ShowAgentTyping { get; set; }
        public bool ShowAgentMessageStatus { get; set; }
        public string Name { get; set; }
        public string Domain { get; set; }
        public string QueueGraphicUrl { get; set; }
        public string HeaderTextColor { get; set; }
        public string BodyTextColor { get; set; }
        public bool UseContrastedColorHeader { get; set; }
        public bool UseContrastedColorBody { get; set; }
        public bool ShowLogo { get; set; }
        public bool EnableClickToCall { get; set; }
        
    }
}