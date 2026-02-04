namespace Velaro.Messaging.Data
{
    public class ContactAttribute
    {
        public long ContactId { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public virtual Contact Contact { get; set; }
    }
}
