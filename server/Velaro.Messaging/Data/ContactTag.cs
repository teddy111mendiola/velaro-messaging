using System.Collections.Generic;

namespace Velaro.Messaging.Data
{
    public class ContactTag
    {
        public ContactTag()
        {
            ContactTagAssociations = new HashSet<ContactTagAssociation>();
        }

        public int Id { get; set; }
        public int SiteId { get; set; }
        public string Name { get; set; }
        public bool IsDeleted { get; set; }
        public string Color { get; set; }
        
        public virtual ICollection<ContactTagAssociation> ContactTagAssociations { get; set; }
    }
}
