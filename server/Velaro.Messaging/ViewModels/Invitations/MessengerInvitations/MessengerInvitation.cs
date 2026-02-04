using Velaro.Messaging.Data.Invitations;

namespace Velaro.Messaging.ViewModels.Invitations.MessengerInvitations;

public abstract class MessengerInvitation(Invitation invitation)
{
    public long Id { get; set; } = invitation.Id;
    public abstract string Type { get; }
    public int? TimeOnPageSeconds { get; set; }
}