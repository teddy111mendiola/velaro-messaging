using System;

namespace Velaro.Messaging.Data
{
    public class Tenant
    {
        public int Id { get; set; }
        public string License { get; set; } = Guid.NewGuid().ToString("N");
        public int SiteId { get; set; }
        public string CompanyName { get; set; }
    }
}
