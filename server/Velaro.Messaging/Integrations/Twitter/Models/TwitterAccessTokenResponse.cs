namespace Velaro.Messaging.Integrations.Twitter.Models
{
    public class TwitterAccessTokenResponse
    {   
        public string Token { get; set; }
        public string TokenSecret { get; set; }
        public string UserId { get; set; }
        public string ScreenName { get; set; }
    }
}