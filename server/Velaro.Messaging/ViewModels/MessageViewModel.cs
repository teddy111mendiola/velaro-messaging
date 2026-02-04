using System;
using System.Collections.Generic;
using System.Linq;
using Velaro.Messaging.Data;

namespace Velaro.Messaging.ViewModels
{
    public class MessageViewModel
    {
        public MessageViewModel()
        {
        }

        public MessageViewModel(Message entity)
        {
            Id = entity.Id;
            ConversationBaseId = entity.Conversation?.Id ?? entity.ConversationBaseId;
            Text = entity.Text;
            OriginalText = entity.OriginalText;
            Language = entity.Language;
            Timestamp = entity.Timestamp;
            IsAutoResponse = entity.IsAutoResponse;
            Type = entity.Type;
            Color = entity.Color;
            Attachments = entity.Attachments.Select(x => new MessageAttachmentViewModel(x));
            Contact = entity.Contact == null ? null : new MessageContactViewModel(entity.Contact);
            User = entity.User == null ? null : new MessageUserViewModel(entity.User);
            Bot = entity.Bot == null ? null : new MessageBotViewModel(entity.Bot);
            Link = entity.Link;
            ContactSentiment = entity.ContactSentiment;
        }

        public long Id { get; set; }
        public long ConversationBaseId { get; set; }
        public string Text { get; set; }
        public string OriginalText { get; set; }
        public string Language { get; set; }
        public DateTimeOffset Timestamp { get; set; }
        public bool IsAutoResponse { get; set; }
        public string Type { get; set; }
        public string Color { get; set; }
        public string Link { get; set; }
        public string ContactSentiment { get; set; }
        public IEnumerable<MessageAttachmentViewModel> Attachments { get; set; }
        public MessageContactViewModel Contact { get; set; }
        public MessageUserViewModel User { get; set; }
        public MessageBotViewModel Bot { get; set; }
    }

    public class MessageUserViewModel
    {
        public MessageUserViewModel()
        {
        }

        public MessageUserViewModel(WorkspaceUser entity)
        {
            Id = entity.Id;
            Name = entity.DisplayName;
            Picture = entity.Picture;
            IsDeleted = entity.IsDeleted;
        }

        public int Id { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
        public string Picture { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class MessageContactViewModel
    {
        public MessageContactViewModel()
        {
        }

        public MessageContactViewModel(Contact entity)
        {
            Id = entity.Id;
            Email = entity.Email;
            Name = entity.Name;
            Picture = entity.Picture;
            DisplayName = entity.DisplayName;
        }

        public long Id { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string Picture { get; set; }
        public string DisplayName { get; set; }
    }

    public class MessageBotViewModel
    {
        public MessageBotViewModel()
        {
        }

        public MessageBotViewModel(BotProfile entity)
        {
            Id = entity.Id;
            Name = entity.Name;
            Picture = entity.Picture;
        }

        public long Id { get; set; }
        public string Name { get; set; }
        public string Picture { get; set; }
    }
    
    public class MessageAttachmentViewModel
    {
        public MessageAttachmentViewModel()
        {
        }

        public MessageAttachmentViewModel(MessageAttachment entity)
        {
            Id = entity.Id;
            Type = entity.Type;
            Url = entity.Url;
            FileName = entity.FileName;
            ContentType = entity.ContentType;
        }

        public long Id { get; set; }
        public string Type { get; set; }
        public string Url { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
    }
}
