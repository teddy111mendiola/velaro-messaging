using System.Collections.Generic;

namespace Velaro.Messaging.Data
{
    public class ConversationTag
    {
        public ConversationTag()
        {
            ConversationTagAssociations = new HashSet<ConversationTagAssociation>();
        }

        public int Id { get; set; }
        public int SiteId { get; set; }
        public string Name { get; set; }
        public bool IsDeleted { get; set; }
        public string Color { get; set; }

        public virtual ICollection<ConversationTagAssociation> ConversationTagAssociations { get; set; }
    }
}
