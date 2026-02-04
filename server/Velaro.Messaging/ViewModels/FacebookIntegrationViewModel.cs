using Velaro.Messaging.Data;

namespace Velaro.Messaging.ViewModels
{
    public class FacebookIntegrationViewModel
    {
        public FacebookIntegrationViewModel()
        {
        }
        
        public FacebookIntegrationViewModel(FacebookIntegration integration)
        {
            Id = integration.Id;
            GroupId = integration.GroupId;
            PageName = integration.PageName;
        }

        public int Id { get; set; }
        public int? GroupId { get; set; }
        public string PageName { get; set; }
    }
}