using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Twilio.TwiML;
using Twilio.TwiML.Voice;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data.Context;
using Velaro.Shared.Services;
using VelaroConversation = Velaro.Messaging.Data.Conversations.Conversation;
using Task = System.Threading.Tasks.Task;

namespace Velaro.Messaging.Services
{
    public interface IIVRErrorHandlingService
    {
        /// <summary>
        /// Handles IVR errors by speaking appropriate message to caller and hanging up
        /// </summary>
        Task HandleErrorAsync(VoiceResponse response, string errorCategory, int siteId, int? teamId,
            VelaroConversation conversation = null, Exception exception = null, string additionalContext = null);

        /// <summary>
        /// Gets the error message configuration for a specific error category
        /// </summary>
        System.Threading.Tasks.Task<string> GetErrorMessageAsync(string errorCategory, int siteId, int? teamId);
    }

    public class IVRErrorHandlingService : IIVRErrorHandlingService
    {
        private readonly MessagingContext _context;
        private static readonly ILoggingService Logger = new LoggingService<IVRErrorHandlingService>();

        // Default error messages if not configured in database
        private static readonly System.Collections.Generic.Dictionary<string, string> DefaultErrorMessages = new()
        {
            { IVRErrorCategory.NO_WORKFLOW, "This service is temporarily unavailable. Please contact support." },
            { IVRErrorCategory.NO_AGENTS_AVAILABLE, "All agents are currently assisting other customers. Please try again later or leave a message." },
            { IVRErrorCategory.SYSTEM_ERROR, "We're experiencing technical difficulties. Please call back shortly." },
            { IVRErrorCategory.INPUT_TIMEOUT, "We didn't receive a response. Let me try that again." },
            { IVRErrorCategory.INVALID_INPUT, "I didn't understand that. Let me try again." },
            { IVRErrorCategory.WORKFLOW_ERROR, "We encountered an issue processing your request. Please try again later." },
            { IVRErrorCategory.AI_ERROR, "Our automated assistant is temporarily unavailable. Please call back shortly." },
            { IVRErrorCategory.TRANSCRIPTION_ERROR, "We're having trouble understanding. Please call back or try again later." },
            { IVRErrorCategory.TTS_ERROR, "We're experiencing audio difficulties. Please call back shortly." },
            { IVRErrorCategory.CONNECTION_ERROR, "We're experiencing connection issues. Please try your call again." },
            { IVRErrorCategory.MAX_RETRIES_EXCEEDED, "We're having trouble understanding. Please call back or press 0 for assistance." }
        };

        public IVRErrorHandlingService(MessagingContext context)
        {
            _context = context;
        }

        public async Task HandleErrorAsync(VoiceResponse response, string errorCategory, int siteId, int? teamId,
            VelaroConversation conversation = null, Exception exception = null, string additionalContext = null)
        {
            var startTime = DateTime.UtcNow;

            // Validate errorCategory parameter
            if (string.IsNullOrWhiteSpace(errorCategory))
            {
                Logger.Warn("[IVR-ERROR] HandleErrorAsync - null/empty errorCategory, using SYSTEM_ERROR as fallback");
                errorCategory = IVRErrorCategory.SYSTEM_ERROR;
            }

            Logger.Error($"[IVR-ERROR] HandleErrorAsync BEGIN - errorCategory={errorCategory}, siteId={siteId}, teamId={teamId}, conversationId={conversation?.Id}, exception={exception?.Message}, context={additionalContext}");

            try
            {
                // Get the appropriate error message
                var errorMessage = await GetErrorMessageAsync(errorCategory, siteId, teamId);
                Logger.Info($"[IVR-ERROR] HandleErrorAsync - errorMessage='{errorMessage}'");

                // Speak the error message to the caller using Polly voice
                response.Say(errorMessage, voice: Say.VoiceEnum.PollyMatthewNeural);
                response.Hangup();

                // Persist error to conversation if provided
                if (conversation != null)
                {
                    await PersistErrorToConversationAsync(conversation, errorCategory, exception, additionalContext);
                }

                // Check if we should send admin alert (future enhancement)
                var shouldAlert = await ShouldSendAdminAlertAsync(errorCategory, siteId, teamId);
                if (shouldAlert)
                {
                    Logger.Warn($"[IVR-ERROR] HandleErrorAsync - admin alert required for errorCategory={errorCategory}, conversationId={conversation?.Id}");
                    // TODO: Implement admin alert mechanism (email, Slack, etc.)
                }

                var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
                Logger.Info($"[IVR-ERROR] HandleErrorAsync END - errorCategory={errorCategory}, conversationId={conversation?.Id}, elapsed={elapsed}ms");
            }
            catch (Exception ex)
            {
                var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
                Logger.Error($"[IVR-ERROR] HandleErrorAsync EXCEPTION - errorCategory={errorCategory}, conversationId={conversation?.Id}, elapsed={elapsed}ms, error={ex.Message}, stackTrace={ex.StackTrace}");

                // Ultimate fallback - use hardcoded message
                response.Say("We're sorry, we're experiencing technical difficulties. Please try your call again later.",
                    voice: Say.VoiceEnum.PollyMatthewNeural);
                response.Hangup();
            }
        }

        public async System.Threading.Tasks.Task<string> GetErrorMessageAsync(string errorCategory, int siteId, int? teamId)
        {
            // Validate errorCategory parameter
            if (string.IsNullOrWhiteSpace(errorCategory))
            {
                Logger.Warn("[IVR-ERROR] GetErrorMessageAsync - null/empty errorCategory, returning generic fallback");
                return "We're experiencing technical difficulties. Please try again later.";
            }

            try
            {
                Logger.Info($"[IVR-ERROR] GetErrorMessageAsync - errorCategory={errorCategory}, siteId={siteId}, teamId={teamId}");

                // Try to find team-specific configuration first (if teamId provided)
                if (teamId.HasValue)
                {
                    var teamConfig = await _context.IVRErrorMessageConfigurations
                        .Where(c => c.ErrorCategory == errorCategory && c.SiteId == siteId && c.TeamId == teamId.Value && c.IsActive)
                        .OrderByDescending(c => c.UpdatedAt ?? c.CreatedAt)
                        .FirstOrDefaultAsync();

                    if (teamConfig != null)
                    {
                        Logger.Info($"[IVR-ERROR] GetErrorMessageAsync - found team-specific config: id={teamConfig.Id}, message='{teamConfig.CallerMessage}'");
                        return teamConfig.CallerMessage;
                    }
                }

                // Try to find site-specific configuration
                var siteConfig = await _context.IVRErrorMessageConfigurations
                    .Where(c => c.ErrorCategory == errorCategory && c.SiteId == siteId && c.TeamId == null && c.IsActive)
                    .OrderByDescending(c => c.UpdatedAt ?? c.CreatedAt)
                    .FirstOrDefaultAsync();

                if (siteConfig != null)
                {
                    Logger.Info($"[IVR-ERROR] GetErrorMessageAsync - found site-specific config: id={siteConfig.Id}, message='{siteConfig.CallerMessage}'");
                    return siteConfig.CallerMessage;
                }

                // Try to find global default configuration (siteId = 0)
                var globalConfig = await _context.IVRErrorMessageConfigurations
                    .Where(c => c.ErrorCategory == errorCategory && c.SiteId == 0 && c.TeamId == null && c.IsActive)
                    .OrderByDescending(c => c.UpdatedAt ?? c.CreatedAt)
                    .FirstOrDefaultAsync();

                if (globalConfig != null)
                {
                    Logger.Info($"[IVR-ERROR] GetErrorMessageAsync - found global config: id={globalConfig.Id}, message='{globalConfig.CallerMessage}'");
                    return globalConfig.CallerMessage;
                }

                // Use hardcoded default if no configuration found
                if (DefaultErrorMessages.TryGetValue(errorCategory, out var defaultMessage))
                {
                    Logger.Info($"[IVR-ERROR] GetErrorMessageAsync - using hardcoded default: '{defaultMessage}'");
                    return defaultMessage;
                }

                // Ultimate fallback
                Logger.Warn($"[IVR-ERROR] GetErrorMessageAsync - no configuration or default found for errorCategory={errorCategory}, using generic fallback");
                return "We're experiencing technical difficulties. Please try again later.";
            }
            catch (Exception ex)
            {
                Logger.Error($"[IVR-ERROR] GetErrorMessageAsync EXCEPTION - errorCategory={errorCategory}, siteId={siteId}, teamId={teamId}, error={ex.Message}, stackTrace={ex.StackTrace}");
                return "We're experiencing technical difficulties. Please try again later.";
            }
        }

        private async Task PersistErrorToConversationAsync(VelaroConversation conversation, string errorCategory,
            Exception exception, string additionalContext)
        {
            try
            {
                Logger.Info($"[IVR-ERROR] PersistErrorToConversationAsync - conversationId={conversation.Id}, errorCategory={errorCategory}");

                conversation.IVRErrorCode = errorCategory;
                conversation.IVRErrorMessage = exception != null
                    ? $"{exception.GetType().Name}: {exception.Message}"
                    : additionalContext ?? errorCategory;
                conversation.IVRErrorTimestamp = DateTimeOffset.UtcNow;

                await _context.SaveChangesAsync();
                Logger.Info($"[IVR-ERROR] PersistErrorToConversationAsync - persisted error to conversationId={conversation.Id}");
            }
            catch (Exception ex)
            {
                Logger.Error($"[IVR-ERROR] PersistErrorToConversationAsync EXCEPTION - conversationId={conversation.Id}, error={ex.Message}, stackTrace={ex.StackTrace}");
                // Don't throw - this is non-critical
            }
        }

        private async System.Threading.Tasks.Task<bool> ShouldSendAdminAlertAsync(string errorCategory, int siteId, int? teamId)
        {
            try
            {
                // Check if admin alerts are configured for this error category
                var config = await _context.IVRErrorMessageConfigurations
                    .Where(c => c.ErrorCategory == errorCategory &&
                               (c.SiteId == siteId || c.SiteId == 0) &&
                               c.IsActive)
                    .OrderByDescending(c => c.SiteId) // Prefer site-specific over global
                    .FirstOrDefaultAsync();

                return config?.SendAdminAlert ?? false;
            }
            catch (Exception ex)
            {
                Logger.Error($"[IVR-ERROR] ShouldSendAdminAlertAsync EXCEPTION - errorCategory={errorCategory}, siteId={siteId}, error={ex.Message}");
                return false;
            }
        }
    }
}
