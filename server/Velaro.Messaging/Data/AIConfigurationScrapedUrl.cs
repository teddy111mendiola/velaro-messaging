namespace Velaro.Messaging.Data
{
    public class AIConfigurationScrapedUrl
    {
        public int Id { get; set; }
        public int AIConfigurationId { get; set; }
        public string ScrapedUrl { get; set; }
        
        public virtual AIConfiguration AIConfiguration { get; set; }
    }
}