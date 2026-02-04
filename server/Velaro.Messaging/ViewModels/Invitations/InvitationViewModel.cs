using Newtonsoft.Json;
using Velaro.Messaging.Data.Invitations;
using Velaro.Messaging.Logic.Rules;

namespace Velaro.Messaging.ViewModels.Invitations;

public abstract class InvitationViewModel
{
    public long Id { get; set; }
    public int SiteId { get; set; }
    public string Type { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    
    public string ResetFrequency { get; set; }
    public Expression TriggerExpression { get; set; }

    protected InvitationViewModel()
    {
    }

    protected InvitationViewModel(Invitation invitation)
    {
        Id = invitation.Id;
        SiteId = invitation.SiteId;
        Type = invitation.Type;
        Name = invitation.Name;
        Description = invitation.Description;
        ResetFrequency = invitation.ResetFrequency;
        TriggerExpression = JsonConvert.DeserializeObject<Expression>(invitation.TriggerExpressionBlob);
    }

    public abstract Invitation ToModel();

    protected Invitation Map(Invitation invitation)
    {
        invitation.Id = Id;
        invitation.SiteId = SiteId;
        invitation.Type = Type;
        invitation.Name = Name;
        invitation.Description = Description;
        invitation.ResetFrequency = ResetFrequency;
        invitation.TriggerExpressionBlob = JsonConvert.SerializeObject(TriggerExpression);
        return invitation;
    }
}