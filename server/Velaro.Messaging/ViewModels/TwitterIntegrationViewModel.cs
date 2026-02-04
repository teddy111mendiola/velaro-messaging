using Velaro.Messaging.Data;

namespace Velaro.Messaging.ViewModels
{
    public class TwitterIntegrationViewModel
    {
        public TwitterIntegrationViewModel()
        {
        }
        
        public TwitterIntegrationViewModel(TwitterIntegration integration)
        {
            Id = integration.Id;
            GroupId = integration.GroupId;
            ScreenName = integration.ScreenName;
        }

        public int Id { get; set; }
        public int? GroupId { get; set; }
        public string ScreenName { get; set; }
    }
}