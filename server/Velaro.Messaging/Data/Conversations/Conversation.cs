using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Utilities;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Data.Conversations;

public class Conversation : ConversationBase
{
    public override string Type { get; set; } = ConversationBaseType.Conversation;
    public override DateTimeOffset SortDate => LastMessageTimestamp ?? StartTimestamp;
    public string ContactStatus { get; set; } = Constants.ContactStatus.Joined;
    public override DateTimeOffset? LastMessageTimestamp { get; set; }
    public string Sentiment { get; set; }
    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();

    public virtual ICollection<MessageTranslation> MessageTranslations { get; set; } =
        new List<MessageTranslation>();
    // Cobrowse functionality
    [MaxLength(StringMaxLengthConstants.Names)]
    public string CobrowseSessionId { get; set; }

    [MaxLength(StringMaxLengthConstants.Names)]
    public string CobrowseState { get; set; }

    [MaxLength(512)]
    public string CobrowseRootUrl { get; set; }
    public bool AIChatTransferButtonEnabled { get; set; }

    public override InboxViewModel ToInboxModel()
    {
        return new InboxViewModel(this)
        {
            LastMessageText = LastMessageText,
            LastMessageTimestamp = LastMessageTimestamp,
            ContactStatus = ContactStatus,
            GeoCountryCode = GeoCountryCode,
            CountryName = CountryName,
            IpAddress = IpAddress,
            CityName = CityName,
            Latitude = Latitude,
            Longitude = Longitude
        };
    }

    public override ConversationBaseViewModel ToConversationBaseViewModel()
    {
        return new ConversationBaseViewModel(this)
        {
            ContactStatus = ContactStatus,
            GeoCountryCode = GeoCountryCode,
            CountryName = CountryName,
            IpAddress = IpAddress,
            CityName = CityName,
            Latitude = Latitude,
            Longitude = Longitude
        };
    }

    public override ContactConversationBaseViewModel ToContactViewModel()
    {
        return new ContactConversationViewModel(this);
    }
}