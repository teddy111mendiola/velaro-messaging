using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Controllers;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Services;

public class ChatWindowService(MessagingContext context, BlobStorageService blobStorageService)
{
    public async Task<List<ChatWindow>> GetChatWindowsAsync(int sideId)
    {
        var chatWindows = await context.ChatWindows
            .Where(x => x.SiteId == sideId && !x.IsDeleted)
            .ToListAsync();
        
        return chatWindows;
    }
    
    public async Task<ChatWindow> GetChatWindowAsync(int chatWindowId)
    {
        var chatWindow = await context.ChatWindows
            .Where(x => x.Id == chatWindowId && !x.IsDeleted)
            .FirstOrDefaultAsync();
        
        return chatWindow;
    }
    
    public async Task<ChatWindow> CreateChatWindowAsync(int siteId, ChatWindowCreateModel model, int createdByUserId)
    {
        //To create a new chat window, we need to first create new default Language and Style configs
        var languageConfig = new MessengerLanguageConfig
        {
            SiteId = siteId,
            Name = model.Name
        };
        
        var styleConfig = new MessengerStyleConfig
        {
            SiteId = siteId,
            Name = model.Name
        };
        
        context.MessengerLanguageConfigs.Add(languageConfig);
        context.MessengerStyleConfigs.Add(styleConfig);
        await context.SaveChangesAsync();
        
        var chatWindow = new ChatWindow
        {
            SiteId = siteId,
            Name = model.Name,
            CreatedByUserId = createdByUserId,
            LanguageConfigId = languageConfig.Id,
            StyleConfigId = styleConfig.Id
        };

        context.ChatWindows.Add(chatWindow);
        await context.SaveChangesAsync();

        return chatWindow;
    }
    
    public async Task<ChatWindow> UpdateChatWindowAsync(int chatWindowId, ChatWindowUpdateModel model, int siteId)
    {
        var modelStyleConfig = JsonConvert.DeserializeObject<MessengerStyleConfig>(model.StyleConfig);
        var modelLanguageConfig = JsonConvert.DeserializeObject<MessengerLanguageConfig>(model.LanguageConfig);
        
        if (modelStyleConfig == null || modelLanguageConfig == null)
        {
            throw new ArgumentException("Invalid style or language configuration provided.");
        }
        
        var chatWindow = await GetChatWindowAsync(chatWindowId);
        
        if (chatWindow == null)
        {
            return null;
        }
        
        //Update the chat window properties
        chatWindow.Name = model.Name;
        chatWindow.UpdateTimestamp = DateTimeOffset.UtcNow;
        
        //Update the LanguageConfig properties
        UpdateLanguageConfig(chatWindow, modelLanguageConfig);
        
        //Update logo
        if (model.Logo != null)
        {
            var blobName = MessengerStyleConfig.GetLogoBlobName(siteId, chatWindow.StyleConfigId);
            var uri = await blobStorageService.UploadPublicAsync(blobName, model.Logo.OpenReadStream());
            chatWindow.StyleConfig.LogoUrl = $"{uri}?v={Guid.NewGuid()}";
        }
        if (model.Logo == null)
        {
            chatWindow.StyleConfig.LogoUrl = null;
        }
        
        //Update queue graphic
        if (model.QueueGraphic != null)
        {
            var blobName = MessengerStyleConfig.GetQueueGraphicBlobName(siteId, chatWindow.StyleConfigId);
            var uri = await blobStorageService.UploadPublicAsync(blobName, model.QueueGraphic.OpenReadStream());
            chatWindow.StyleConfig.QueueGraphicUrl = $"{uri}?v={Guid.NewGuid()}";
        }
        if (model.QueueGraphic == null)
        {
            chatWindow.StyleConfig.QueueGraphicUrl = null;
        }
        
        //Update the StyleConfig properties
        UpdateStyleConfig(chatWindow, modelStyleConfig);
        
        context.ChatWindows.Update(chatWindow);
        await context.SaveChangesAsync();
        return chatWindow;

    }
    
    public async Task DeleteChatWindowAsync(int chatWindowId)
    {
        var chatWindow = await context.ChatWindows.Where(x => x.Id == chatWindowId && !x.IsDeleted)
            .FirstOrDefaultAsync();
        
        if (chatWindow != null)
        {
            chatWindow.IsDeleted = true;
            context.ChatWindows.Update(chatWindow);
            await context.SaveChangesAsync();
        }
    }
    
    private static void UpdateLanguageConfig(ChatWindow chatWindow, MessengerLanguageConfig config)
    {
        var lang = chatWindow.LanguageConfig;
        lang.Title = config.Title;
        lang.Subtitle = config.Subtitle;
        lang.WelcomeTitle = config.WelcomeTitle;
        lang.WelcomeSubtitle = config.WelcomeSubtitle;
        lang.PrivacyTitle = config.PrivacyTitle;
        lang.PrivacyUrl = config.PrivacyUrl;
        lang.OfflineTitle = config.OfflineTitle;
        lang.OfflineMessage = config.OfflineMessage;
        lang.ConnectingMessage = config.ConnectingMessage;
        lang.ConnectingSubmessage = config.ConnectingSubmessage;
        lang.StartTitle = config.StartTitle;
        lang.StartSubtitle1 = config.StartSubtitle1;
        lang.StartSubtitle2 = config.StartSubtitle2;
        lang.WhatsAppTitle = config.WhatsAppTitle;
        lang.WhatsAppSubTitle = config.WhatsAppSubTitle;
        lang.WhatsAppResponseTime = config.WhatsAppResponseTime;
        lang.WhatsAppFormHeader = config.WhatsAppFormHeader;
        lang.WhatsAppFormFooter = config.WhatsAppFormFooter;
        lang.WhatsAppButton = config.WhatsAppButton;
        lang.FacebookTitle = config.FacebookTitle;
        lang.FacebookSubTitle = config.FacebookSubTitle;
        lang.FacebookResponseTime = config.FacebookResponseTime;
        lang.FacebookFormHeader = config.FacebookFormHeader;
        lang.FacebookFormFooter = config.FacebookFormFooter;
        lang.FacebookButton = config.FacebookButton;
        lang.SmsTitle = config.SmsTitle;
        lang.SmsSubTitle = config.SmsSubTitle;
        lang.SmsResponseTime = config.SmsResponseTime;
        lang.SmsFormHeader = config.SmsFormHeader;
        lang.SmsFormFooter = config.SmsFormFooter;
        lang.SmsButton = config.SmsButton;
        lang.CalendlyEnabled = config.CalendlyEnabled;
        lang.CalendlyUrl = config.CalendlyUrl;
        lang.CalendlyTitle = config.CalendlyTitle;
        lang.CalendlySubTitle = config.CalendlySubTitle;
        lang.ClickToCallTitle = config.ClickToCallTitle;
        lang.ClickToCallMessage = config.ClickToCallMessage;
        lang.ClickToCallButton = config.ClickToCallButton;
    }
    
    private static void UpdateStyleConfig(ChatWindow chatWindow, MessengerStyleConfig config)
    {
        var style = chatWindow.StyleConfig;
        style.BackgroundColor = config.BackgroundColor;
        style.HeaderTextColor = config.HeaderTextColor;
        style.BodyTextColor = config.BodyTextColor;
        style.UseContrastedColorHeader = config.UseContrastedColorHeader;
        style.UseContrastedColorBody = config.UseContrastedColorBody;
        style.LauncherPosition = config.LauncherPosition;
        style.SideSpacing = config.SideSpacing;
        style.BottomSpacing = config.BottomSpacing;
        style.ShowLogo = config.ShowLogo;
        style.EnableClickToCall = config.EnableClickToCall;
    }
    
}