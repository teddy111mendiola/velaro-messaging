using System.ComponentModel.DataAnnotations;

namespace Velaro.Messaging.Data
{
    public class ContactTagAssociation
    {
        public int ContactTagId { get; set; }
        [Key]
        public long ContactId { get; set; }

        public virtual ContactTag ContactTag { get; set; }
        public virtual Contact Contact { get; set; }
    }
}
