using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Twilio.AspNet.Core;
using Twilio.Security;
using Twilio.TwiML;
using Velaro.Messaging.Integrations.Twilio;
using Velaro.Shared;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers.Channels
{
    /// <summary>
    /// Controller for handling Twilio SMS/MMS webhook callbacks.
    /// </summary>
    [ApiController]
    public class TwilioWebhookController(ITwilioMessageReceiver receiver) : TwilioController
    {
        private static readonly ILoggingService Logger = new LoggingService<TwilioWebhookController>();

        // Form field constants for Twilio webhook requests
        private const string MessageSidField = "MessageSid";
        private const string FromField = "From";
        private const string ToField = "To";
        private const string NumMediaField = "NumMedia";

        /// <summary>
        /// Handles incoming SMS/MMS webhook requests from Twilio.
        /// Validates the request signature, processes the message, and returns TwiML response.
        /// </summary>
        /// <returns>Empty TwiML response acknowledging receipt of the message</returns>
        /// <remarks>
        /// This endpoint:
        /// - Validates Twilio signature for security
        /// - Processes SMS text and MMS media attachments
        /// - Returns TwiML (XML) format as required by Twilio
        /// - Always returns success to prevent Twilio Error 12300
        /// - Logs all errors for investigation without failing the request
        /// </remarks>
        [HttpPost, Route("twilio/webhook/sms")]
        public async Task<TwiMLResult> PostSmsAsync()
        {
            var startTime = DateTime.UtcNow;
            var messageSid = Request.Form[MessageSidField].ToString() ?? "unknown";
            var from = Request.Form[FromField].ToString() ?? "unknown";
            var to = Request.Form[ToField].ToString() ?? "unknown";

            Logger.Info($"[SMS] Webhook BEGIN - MessageSid={messageSid}, From={from}, To={to}");

            try
            {
                if (!ValidateSignature())
                {
                    var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                    Logger.Warn($"[SMS] Invalid signature - MessageSid={messageSid}, From={from}, To={to}, IP={ipAddress}");

                    // Return TwiML to acknowledge receipt to Twilio, but don't process the message
                    return TwiML(new MessagingResponse());
                }

                var input = BindModel();
                Logger.Info($"[SMS] Model bound - MessageSid={messageSid}, Body length={input.Body?.Length ?? 0}, NumMedia={input.MediaObjects.Count}");

                await receiver.HandleMessageAsync(input);

                var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
                Logger.Info($"[SMS] Webhook END (success) - MessageSid={messageSid}, elapsed={elapsed}ms");

                // Return empty TwiML response as required by Twilio
                return TwiML(new MessagingResponse());
            }
            catch (Exception ex)
            {
                var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
                Logger.Error($"[SMS] Webhook EXCEPTION - MessageSid={messageSid}, From={from}, To={to}, elapsed={elapsed}ms, error={ex.Message}, stackTrace={ex.StackTrace}");

                // Return TwiML even on error to prevent Twilio retries (Error 12300)
                // The error is logged for investigation but we acknowledge receipt to Twilio
                return TwiML(new MessagingResponse());
            }
        }

        /// <summary>
        /// Binds Twilio webhook request data to strongly-typed input model.
        /// Safely parses form data including SMS text and MMS media attachments.
        /// </summary>
        /// <returns>Parsed SMS/MMS input data</returns>
        /// <exception cref="InvalidOperationException">Thrown when request parsing fails</exception>
        private ReceiveTwilioSmsInput BindModel()
        {
            try
            {
                // https://www.twilio.com/docs/sms/tutorials/how-to-receive-and-download-images-incoming-mms-csharp

                var model = new ReceiveTwilioSmsInput
                {
                    ToCountry = Request.Form["ToCountry"],
                    ToState = Request.Form["ToState"],
                    SmsMessageSid = Request.Form["SmsMessageSid"],
                    ToCity = Request.Form["ToCity"],
                    FromZip = Request.Form["FromZip"],
                    SmsSid = Request.Form["SmsSid"],
                    FromState = Request.Form["FromState"],
                    SmsStatus = Request.Form["SmsStatus"],
                    FromCity = Request.Form["FromCity"],
                    Body = Request.Form["Body"],
                    FromCountry = Request.Form["FromCountry"],
                    To = Request.Form["To"],
                    ToZip = Request.Form["ToZip"],
                    MessageSid = Request.Form["MessageSid"],
                    AccountSid = Request.Form["AccountSid"],
                    From = Request.Form["From"],
                    ApiVersion = Request.Form["ApiVersion"]
                };

                // todo: not exactly sure what segments are for.
                // var numSegments = Request.Form["NumSegments"];

                // Since an MMS message can have multiple attachments, Twilio will send us form variables named MediaUrlX,
                // where X is a zero-based index. So, for example, the URL for the first media attachment will be in the
                // MediaUrl0 parameter, the second in MediaUrl1, and so on.

                // Safe parsing of NumMedia with fallback to 0
                var numMediaStr = Request.Form[NumMediaField].ToString();
                if (int.TryParse(numMediaStr, out var numMedia) && numMedia > 0)
                {
                    Logger.Info($"[SMS] Parsing {numMedia} media attachments - MessageSid={Request.Form[MessageSidField]}");

                    for (var i = 0; i < numMedia; i++)
                    {
                        var mediaUrl = Request.Form[$"MediaUrl{i}"].ToString();
                        var mediaContentType = Request.Form[$"MediaContentType{i}"].ToString();

                        // Only add media if URL is present
                        if (!string.IsNullOrEmpty(mediaUrl))
                        {
                            model.MediaObjects.Add(new MediaObject
                            {
                                Url = mediaUrl,
                                ContentType = mediaContentType
                            });

                            Logger.Info($"[SMS] Added media attachment {i}: ContentType={mediaContentType}, Url={mediaUrl}");
                        }
                        else
                        {
                            Logger.Warn($"[SMS] Missing MediaUrl{i} in request - MessageSid={Request.Form[MessageSidField]}");
                        }
                    }
                }

                return model;
            }
            catch (Exception ex)
            {
                Logger.Error($"[SMS] BindModel EXCEPTION - MessageSid={Request.Form[MessageSidField]}, error={ex.Message}, stackTrace={ex.StackTrace}");
                throw new InvalidOperationException("Failed to parse Twilio SMS request", ex);
            }
        }

        /// <summary>
        /// Validates the Twilio request signature for security.
        /// Verifies that the request actually came from Twilio and wasn't tampered with.
        /// </summary>
        /// <returns>True if signature is valid, false otherwise</returns>
        /// <remarks>
        /// Uses HMAC-SHA1 validation per Twilio security guidelines.
        /// Logs all validation failures with IP address for security monitoring.
        /// </remarks>
        private bool ValidateSignature()
        {
            try
            {
                // https://www.twilio.com/docs/usage/security#validating-requests

                var validator = new RequestValidator(AppSettings.TwilioAuthToken);
                var url = $"{Request.Scheme}://{Request.Host}{Request.Path}{Request.QueryString}";
                var twilioSignature = Request.Headers["X-Twilio-Signature"];

                if (string.IsNullOrEmpty(twilioSignature))
                {
                    Logger.Warn($"[SMS] Missing X-Twilio-Signature header - IP={HttpContext.Connection.RemoteIpAddress}");
                    return false;
                }

                var parameters = Request.Form
                    .ToDictionary(x => x.Key, x => x.Value.First());

                var isValid = validator.Validate(url, parameters, twilioSignature);

                if (!isValid)
                {
                    Logger.Warn($"[SMS] Signature validation failed - URL={url}, IP={HttpContext.Connection.RemoteIpAddress}");
                }

                return isValid;
            }
            catch (Exception ex)
            {
                Logger.Error($"[SMS] ValidateSignature EXCEPTION - error={ex.Message}, IP={HttpContext.Connection.RemoteIpAddress}");
                return false; // Fail closed on errors
            }
        }
    }
}
