using System;
using System.ComponentModel.DataAnnotations;
using Velaro.Messaging.Utilities;

namespace Velaro.Messaging.Data;

public class ChatWindow
{
    public int Id { get; set; }
    public int SiteId { get; set; }
    [MaxLength(StringMaxLengthConstants.Names)]
    public string Name { get; set; } 
    public int CreatedByUserId { get; set; }
    public int LanguageConfigId { get; set; }
    public int StyleConfigId { get; set; }
    public DateTimeOffset UpdateTimestamp { get; set; } = DateTimeOffset.UtcNow;
    public bool IsDeleted { get; set; } = false;
    public virtual WorkspaceUser CreatedByUser { get; set; }
    public virtual MessengerLanguageConfig LanguageConfig { get; set; }
    public virtual MessengerStyleConfig StyleConfig { get; set; }
}