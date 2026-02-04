using System;
using Velaro.Messaging.Constants;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Data.Conversations;

public class Call : ConversationBase
{
    public new string Source => ConversationSource.Call;
    public override DateTimeOffset SortDate => StartTimestamp;
    public override string Type { get; set; } = ConversationBaseType.Call;
    public override DateTimeOffset? LastMessageTimestamp { get; set; }
    public string CallState { get; set; }
    public string ContactExternalId { get; set; }
    public string AgentExternalId { get; set; }

    public override InboxViewModel ToInboxModel()
    {
        return new InboxViewModel(this);
    }

    public override ConversationBaseViewModel ToConversationBaseViewModel()
    {
        return new ConversationBaseViewModel(this); 
    }

    public override ContactConversationBaseViewModel ToContactViewModel()
    {
        return new ContactCallViewModel(this);
    }
}