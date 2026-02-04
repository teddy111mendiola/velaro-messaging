namespace Velaro.Messaging.Data
{
    public class ContactTwitterDetail
    {
        public long Id { get; set; }
        public long ContactId { get; set; }
        public string TwitterId { get; set; }

        public virtual Contact Contact { get; set; }
    }
}
