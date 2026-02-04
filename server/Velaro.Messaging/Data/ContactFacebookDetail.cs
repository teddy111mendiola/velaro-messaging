namespace Velaro.Messaging.Data
{
    public class ContactFacebookDetail
    {
        public long Id { get; set; }
        public long ContactId { get; set; }
        public string FacebookId { get; set; }
        public virtual Contact Contact { get; set; }
    }
}
