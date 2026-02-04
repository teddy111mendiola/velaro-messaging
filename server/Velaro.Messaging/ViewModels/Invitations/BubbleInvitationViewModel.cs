using System.Collections.Generic;
using Newtonsoft.Json;
using Velaro.Messaging.Data.Invitations;

namespace Velaro.Messaging.ViewModels.Invitations;

public class BubbleInvitationViewModel : InvitationViewModel
{
    public List<string> Messages { get; set; }
    public int MessageDelaySeconds { get; set; }
    
    public BubbleInvitationViewModel()
    {
    }

    public BubbleInvitationViewModel(BubbleInvitation model) : base(model)
    {
        Messages = JsonConvert.DeserializeObject<List<string>>(model.MessagesBlob);
        MessageDelaySeconds = model.MessageDelaySeconds;
    }

    public override Invitation ToModel()
    {
        var invite = new BubbleInvitation
        {
            MessagesBlob = JsonConvert.SerializeObject(Messages),
            MessageDelaySeconds = MessageDelaySeconds
        };

        return Map(invite);
    }
}