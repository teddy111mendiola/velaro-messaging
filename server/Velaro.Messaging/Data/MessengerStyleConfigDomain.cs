namespace Velaro.Messaging.Data
{
    public class MessengerStyleConfigDomain
    {
        public int Id { get; set; }
        public int MessengerStyleConfigBrandId { get; set; }
        public string Domain { get; set; }

        public virtual MessengerStyleConfigBrand MessengerStyleConfigBrand { get; set; }
    }
}