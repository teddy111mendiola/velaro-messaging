using System;
using System.ComponentModel.DataAnnotations;
using Velaro.Messaging.Utilities;

namespace Velaro.Messaging.Data.Invitations;

public class InvitationInteraction
{
    public long InvitationId { get; set; }
    public long ContactId { get; set; }

    [MaxLength(StringMaxLengthConstants.Names)]
    public string InvitationName { get; set; }

    [MaxLength(15)] 
    public string InteractionType { get; set; } // click | close
    public DateTimeOffset InteractionDate { get; set; }
    public DateTimeOffset ExpirationDate { get; set; }
}