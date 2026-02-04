namespace Velaro.Messaging.Data
{
    public static class MessageAttachmentTypes
    {
        public static string Image => "image";
        public static string File => "file";

        public static string MapFromContentType(string mimeType)
        {
            // https://developer.mozilla.org/en-US/docs/Web/HTTP/Basics_of_HTTP/MIME_types

            if (mimeType.StartsWith("image/"))
            {
                return Image;
            }

            return File;
        }
    }

    public class MessageAttachment
    {
        public long Id { get; set; }
        public long MessageId { get; set; }
        public string Type { get; set; }
        public string Url { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public string BlobName { get; set; }
        public string VirusScanResult { get; set; }

        public virtual Message Message { get; set; }
    }
}
