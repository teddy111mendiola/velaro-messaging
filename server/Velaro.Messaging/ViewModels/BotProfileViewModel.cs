using System.Collections.Generic;
using System.Linq;
using Velaro.Messaging.Data;

namespace Velaro.Messaging.ViewModels
{
    public class BotProfileViewModel(BotProfile profile)
    {
        public int Id { get; set; } = profile.Id;
        public string Picture { get; set; } = profile.Picture;
        public string Name { get; set; } = profile.Name;
        public string Language { get; set; } = profile.Language;

        public static IEnumerable<BotProfileViewModel> FromEntities(List<BotProfile> profiles) =>
            profiles.Select(botProfile => new BotProfileViewModel(botProfile));
        
    }
}
