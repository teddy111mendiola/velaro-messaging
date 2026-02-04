using System.Collections.Generic;
using Newtonsoft.Json;
using Velaro.Messaging.Data.Invitations;

namespace Velaro.Messaging.ViewModels.Invitations.MessengerInvitations;

public class MessengerBubbleInvitation(BubbleInvitation invitation) : MessengerInvitation(invitation)
{
    public override string Type => "bubble";

    public List<string> Messages { get; set; } = JsonConvert.DeserializeObject<List<string>>(invitation.MessagesBlob);
    
    public int MessageDelaySeconds { get; set; } = invitation.MessageDelaySeconds;
}