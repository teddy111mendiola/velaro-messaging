using System;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.TwiML;
using Twilio.TwiML.Voice;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Utilities;
using Velaro.Shared;

namespace Velaro.Messaging.Services.Calls;

public class CallProvider
{
    private static bool IsDevEnvironment => AppSettings.AspNetCoreEnvironment == "Development";
    private readonly INgrokService _ngrokService;

    public CallProvider(INgrokService ngrokService)
    {
        _ngrokService = ngrokService;
        var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue(
            "Basic",
            Convert.ToBase64String(Encoding.Default.GetBytes(
                $"{AppSettings.TwilioAccountSid}:{AppSettings.TwilioAuthToken}")));
        TwilioClient.Init(AppSettings.TwilioAccountSid, AppSettings.TwilioAuthToken);
    }

    public async Task<string> CallAgentAsync(Call call)
    {
        var baseUrl = AppSettings.MessagingApiUrl;
        if (IsDevEnvironment)
        {
            var ngrokUri = await _ngrokService.GetPublicUriAsync();
            var protocol = ngrokUri.Scheme;
            var host = ngrokUri.Host;
            baseUrl = $"{protocol}://{host}";
        }

        var callBackUrl = UrlBuilder.Build(baseUrl, $"{call.SiteId}/TwilioWebhook/Agent")
            .WithParam("callId", call.Id);
        
        var gatherCallBackUrl = UrlBuilder.Build(baseUrl, $"{call.SiteId}/TwilioWebhook/AgentGather")
            .WithParam("callId", call.Id);
        
        var normalizedPhoneNumber = Regex.Replace(call.AssignedUser.Phone, @"[^\d^\+]", "");
        var response = new VoiceResponse();
        var gather = new Gather(action: new Uri(gatherCallBackUrl));
        gather.Say("Please press 1 to be connected to the contact.", Say.VoiceEnum.PollyJoanna, language: "en-US");
        response.Append(gather);
        
        var result = await CallResource.CreateAsync(
            to: new Twilio.Types.PhoneNumber(normalizedPhoneNumber),
            from: new Twilio.Types.PhoneNumber(AppSettings.TwilioNumber),
            statusCallback: new Uri(callBackUrl),
            statusCallbackEvent: ["initiated", "answered", "completed"],
            twiml: response.ToString(),
            timeout: 25
        );

        return result.Sid;
    }

    public async Task<string> CallContactAsync(Call call)
    {
        var baseUrl = AppSettings.MessagingApiUrl;
        if (IsDevEnvironment)
        {
            var ngrokUri = await _ngrokService.GetPublicUriAsync();
            var protocol = ngrokUri.Scheme;
            var host = ngrokUri.Host;
            baseUrl = $"{protocol}://{host}";
        }

        var callBackUrl = UrlBuilder.Build(baseUrl, $"{call.SiteId}/TwilioWebhook/Contact")
            .WithParam("callId", call.Id);

        var gatherCallBackUrl = UrlBuilder.Build(baseUrl, $"{call.SiteId}/TwilioWebhook/ContactGather")
            .WithParam("callId", call.Id);
        
        var normalizedPhoneNumber = Regex.Replace(call.Contact.Phone, @"[^\d^\+]", "");
        var response = new VoiceResponse();
        var gather = new Gather(action: new Uri(gatherCallBackUrl));
        gather.Say("Please press 1 to be connected with an agent.", Say.VoiceEnum.PollyJoanna, language: "en-US");
        response.Append(gather);
        
        var result = await CallResource.CreateAsync(
            to: new Twilio.Types.PhoneNumber(normalizedPhoneNumber),
            from: new Twilio.Types.PhoneNumber(AppSettings.TwilioNumber),
            statusCallback: new Uri(callBackUrl),
            statusCallbackEvent: ["initiated", "answered", "completed"],
            twiml: response.ToString(),
            timeout: 25
        );

        return result.Sid;
    }
}