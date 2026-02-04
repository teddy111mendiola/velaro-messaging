using Velaro.Messaging.ViewModels.Invitations;
using Velaro.Messaging.ViewModels.Invitations.MessengerInvitations;

namespace Velaro.Messaging.Data.Invitations;

public class BubbleInvitation : Invitation
{
    public string MessagesBlob { get; set; }
    public int MessageDelaySeconds { get; set; }
    public override InvitationViewModel ToViewModel()
    {
        return new BubbleInvitationViewModel(this);
    }

    public override MessengerInvitation ToMessengerInvitation()
    {
        return new MessengerBubbleInvitation(this);
    }
}