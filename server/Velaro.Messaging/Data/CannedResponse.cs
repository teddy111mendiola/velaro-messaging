using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Velaro.Messaging.Utilities;

namespace Velaro.Messaging.Data
{
    public class CannedResponse
    {
        public int Id { get; set; }
        public int SiteId { get; set; }
        public bool IsGlobal { get; set; }
        public int? UserId { get; set; }

        [MaxLength(StringMaxLengthConstants.Max)]
        public string Message { get; set; }

        [MaxLength(StringMaxLengthConstants.Names)]
        public string Shortcut { get; set; }

        public virtual ICollection<Team> Teams { get; set; } = new List<Team>(); //zero to many teams
        public virtual WorkspaceUser User { get; set; } //zero to one user
    }
}