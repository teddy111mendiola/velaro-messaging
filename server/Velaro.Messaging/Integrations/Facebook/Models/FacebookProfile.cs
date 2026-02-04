using Newtonsoft.Json;

namespace Velaro.Messaging.Integrations.Facebook.Models
{
    public class FacebookProfile
    {
        [JsonProperty("id")]
        public string Id { get; set; } = "";

        [JsonProperty("first_name")]
        public string FirstName { get; set; } = "";

        [JsonProperty("last_name")]
        public string LastName { get; set; } = "";

        [JsonProperty("profile_pic")]
        public string ProfilePic { get; set; } = "";
    }
}
