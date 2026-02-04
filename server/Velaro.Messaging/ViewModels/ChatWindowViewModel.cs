using System;
using Velaro.Messaging.Controllers;
using Velaro.Messaging.Data;

namespace Velaro.Messaging.ViewModels;

public class ChatWindowViewModel(ChatWindow chatWindow)
{
    public int Id { get; set; } = chatWindow.Id;
    public int SiteId { get; set; } = chatWindow.SiteId;
    public string Name { get; set; } = chatWindow.Name ?? string.Empty;
    public string CreatedByUserName { get; set; } = chatWindow.CreatedByUser.FirstName + " " + chatWindow.CreatedByUser.LastName;
    public DateTimeOffset UpdateTimestamp { get; set; } = chatWindow.UpdateTimestamp;
    public MessengerStyleConfigViewModel StyleConfig { get; set; } = new (chatWindow.StyleConfig);
    public MessengerLanguageConfigModel LanguageConfig { get; set; } = MessengerLanguageConfigModel.FromEntity(chatWindow.LanguageConfig);
}