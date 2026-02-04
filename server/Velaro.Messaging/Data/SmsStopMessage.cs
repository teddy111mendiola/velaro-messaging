namespace Velaro.Messaging.Data
{
    public class SmsStopMessage
    {
        public long Id { get; set; }
        public int SiteId { get; set; }
        public string PhoneNumber { get; set; }

    }
}
