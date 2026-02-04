using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Twilio.Exceptions;
using Twilio.Types;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Integrations.Twilio;
using Velaro.Messaging.Services;
using Velaro.Shared;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers.Channels
{
    [Route("Sms/Integrations")]
    public class SmsIntegrationsController(
        MessagingContext context,
        ITwilioApi twilioApi,
        INgrokService ngrokService,
        ConfigContext configContext)
        : ClientControllerBase
    {
        private static readonly ILoggingService Logger = new LoggingService<SmsIntegrationsController>();

        private static bool IsDevEnvironment => AppSettings.AspNetCoreEnvironment == "Development";

        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
            var integrations = await context.TwilioIntegrations
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Deleted == false)
                .Select(x => new
                {
                    x.Id,
                    x.PhoneNumber,
                    x.TeamId,
                    x.IsIvr,
                    x.IVRVoiceConfigurationId
                })
                .ToListAsync();

            return Ok(integrations);
        }

        [HttpPost]
        [Route("GetPhoneNumbers")]
        public IActionResult GetPhoneNumbers(PostSmsModel model)
        {
            var localNumbers = twilioApi.FindAvailablePhoneNumbers(model.CountryCode, model.AreaCode);

            if (!localNumbers.Any())
            {
                Logger.Warn($"No available numbers found for area code {model.AreaCode}");
            }

            return Ok(localNumbers);
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync(PostPhoneNumberModel model)
        {
            var site = await configContext.Sites.SingleOrDefaultAsync(x => x.SiteId == SiteId);

            if (site == null)
            {
                return BadRequest("site does not exist.");
            }

            var webhookUrl = await GetWebhookUrlAsync();
            if (model.IsIvr)
                webhookUrl = await GetWebhookUrlAsync(true);

            TwilioIntegration integration = new TwilioIntegration();

            try
            {
                if (model.IsIvr)
                {
                    var ivrNumber = twilioApi.PurchaseIVRPhoneNumber(
                        tenantName: $"{site.CompanyName} {site.SiteId} ({AppSettings.AspNetCoreEnvironment})",
                        webhookUrl: webhookUrl,
                        phoneNumber: model.PhoneNumber);

                    integration = new TwilioIntegration
                    {
                        SiteId = SiteId,
                        PhoneNumber = ivrNumber.PhoneNumber,
                        PhoneNumberSid = ivrNumber.Sid,
                        TeamId = model.TeamId,
                        IsIvr = true
                    };
                    // todo: if this fails after we've bought the number, we're gonna have a bad time. Might want to use
                    // a retry policy here.

                    await context.TwilioIntegrations.AddAsync(integration);
                    await context.SaveChangesAsync();

                    return Ok(new { });
                }

                var number = twilioApi.PurchasePhoneNumber(
                    tenantName: $"{site.CompanyName} {site.SiteId} ({AppSettings.AspNetCoreEnvironment})",
                    webhookUrl: webhookUrl,
                    phoneNumber: model.PhoneNumber);

                integration = new TwilioIntegration
                {
                    SiteId = SiteId,
                    PhoneNumber = number.PhoneNumber,
                    PhoneNumberSid = number.Sid,
                    TeamId = model.TeamId
                };
                // todo: if this fails after we've bought the number, we're gonna have a bad time. Might want to use
                // a retry policy here.

                await context.TwilioIntegrations.AddAsync(integration);
                await context.SaveChangesAsync();

                return Ok(new { });
            }
            catch (TwilioNoNumberFoundException)
            {
                return BadRequest("number_not_found");
            }
            catch (ApiException e)
            {
                Logger.Exception(new Exception("Twilio failed to purchase a phone number.", e));
                return BadRequest("sms_error");
            }
            catch (Exception e)
            {
                Logger.Exception(e, new Dictionary<object, object> { { "integration", integration } });
                return BadRequest("sms_error");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var integration = await context.TwilioIntegrations
                .Where(x => x.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Id == id);

            if (integration == null)
            {
                return NoContent();
            }

            twilioApi.ReleasePhoneNumber(integration.PhoneNumberSid);

            context.TwilioIntegrations.Remove(integration);
            await context.SaveChangesAsync();

            return Ok();
        }

        [HttpPost]
        [Route("UpdatePhoneNumber")]
        public async Task<IActionResult> UpdatePhoneNumberAsync(PostUpdatePhoneNumberModel model)
        {
            var integration = await context.TwilioIntegrations
                .Where(x => x.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Id == model.Id);

            if (integration == null)
            {
                return BadRequest(
                    $"Twilio integration not found for site Id {SiteId} and Twilio Integration Id {model.Id}");
            }

            integration.TeamId = model.TeamId;
            integration.IVRVoiceConfigurationId = model.IVRVoiceConfigurationId;

            context.TwilioIntegrations.Update(integration);

            await context.SaveChangesAsync();

            return Ok();
        }

        private async Task<string> GetWebhookUrlAsync(bool ivr = false)
        {
            var protocol = Request.Scheme;
            var host = Request.Host.Value;

            if (IsDevEnvironment)
            {
                var ngrokUri = await ngrokService.GetPublicUriAsync();
                protocol = ngrokUri.Scheme;
                host = ngrokUri.Host;
            }

            if (ivr)
            {
                return Url.Action(
                    action: "Start",
                    controller: "TwilioVoiceWebhook",
                    values: null,
                    protocol: protocol,
                    host: host
                );
            }

            return Url.Action(
                action: "PostSms",
                controller: "TwilioWebhook",
                values: null,
                protocol: protocol,
                host: host
            );
        }
    }

    public class PostSmsModel
    {
        public string CountryCode { get; set; }
        public int AreaCode { get; set; }
    }

    public class PostPhoneNumberModel
    {
        public PhoneNumber PhoneNumber { get; set; }
        public int TeamId { get; set; }
        public bool IsIvr { get; set; }
    }

    public class PostUpdatePhoneNumberModel
    {
        public int Id { get; set; }
        public int TeamId { get; set; }
        public int? IVRVoiceConfigurationId { get; set; }
    }
}