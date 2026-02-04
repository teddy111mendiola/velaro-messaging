using System.Collections.Generic;
using Velaro.Messaging.Data;

namespace Velaro.Messaging.Integrations.Common
{
    public class SendMessageInput
    {
        public int SiteId { get; set; }
        public int? UserId { get; set; }
        public long ConversationBaseId { get; set; }
        public string Text { get; set; }
        public bool IsAutoResponse { get; set; }
        public List<SendMessageInputAttachment> Attachments { get; set; } = new();
    }

    public class SendMessageInputAttachment
    {
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public string BlobName { get; set; }
        public string Type { get; set; }
        public string Url { get; set; }
        public string VirusScanResult { get; set; }

        public MessageAttachment ToEntity()
        {
            return new MessageAttachment
            {
                Type = Type,
                Url = Url,
                FileName = FileName,
                ContentType = ContentType,
                BlobName = BlobName,
                VirusScanResult = VirusScanResult
            };
        }
    }
}
