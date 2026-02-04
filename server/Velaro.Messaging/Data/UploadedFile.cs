namespace Velaro.Messaging.Data
{
    public class UploadedFile
    {
        public long Id { get; set; }
        public int SiteId { get; set; }
        public string FileName { get; set; }
        public long FileLength { get; set; }
        public string Url { get; set; }
        public string StorageType { get; set; } = FileType.General;
    }

    public static class FileType
    {
        public const string General = "General";
        public const string AI = "AI";
        public const string WebCrawl = "WebCrawl";
    }
}
