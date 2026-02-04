using System.Collections.Generic;

namespace Velaro.Messaging.Data
{
    public class MessengerStyleConfigBrand
    {
        public MessengerStyleConfigBrand()
        {
            MessengerStyleConfigDomains = new HashSet<MessengerStyleConfigDomain>();
        }

        public int Id { get; set; }
        public string Name { get; set; }

        public virtual MessengerStyleConfig MessengerStyleConfig { get; set; }
        public virtual ICollection<MessengerStyleConfigDomain> MessengerStyleConfigDomains { get; set; }
    }
}
