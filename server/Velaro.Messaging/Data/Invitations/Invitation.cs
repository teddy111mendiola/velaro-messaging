using Velaro.Messaging.ViewModels.Invitations;
using Velaro.Messaging.ViewModels.Invitations.MessengerInvitations;

namespace Velaro.Messaging.Data.Invitations;

public abstract class Invitation
{
    public long Id { get; set; }
    public int SiteId { get; set; }
    public string Type { get; set; } // just bubble for now
    public string Name { get; set; }
    public string Description { get; set; }
    public string TriggerExpressionBlob { get; set; }
    public string ResetFrequency { get; set; } = InvitationResetFrequency.Never;

    public abstract InvitationViewModel ToViewModel();
    public abstract MessengerInvitation ToMessengerInvitation();
}