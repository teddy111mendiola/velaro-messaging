using System;
using System.ComponentModel.DataAnnotations;

namespace Velaro.Messaging.Data.v10Config
{
    public class V10Subscription
    {
        [Key]
        public int SiteId { get; set; }
        public DateTime ExpirationDate { get; set; }

        public bool IsActive()
        {
            return ExpirationDate > DateTime.UtcNow;
        }
    }
}