using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;
using Velaro.Messaging.Utilities;
using Velaro.Messaging.ViewModels;
using Velaro.Shared.Services;
using Velaro.Shared.Utilities;

namespace Velaro.Messaging.Controllers.Messenger
{
    [Route("Messenger/Conversations")]
    public class MessengerConversationsController(
        MessagingContext context,
        ConversationService conversationService,
        IMessageService messageService,
        DeploymentService deploymentService,
        IGeoLocationService geoLocationService,
        IMessageScrubberService messageScrubberService,
        IGoogleTranslateService translateService)
        : MessengerControllerBase
    {
        private static readonly ILoggingService Logger = new LoggingService<MessengerConversationsController>();
        private readonly IMessageScrubberService MessageScrubber = messageScrubberService;

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetAsync(long id)
        {
            var conversation = await context.Conversations
                .Where(x => x.SiteId == SiteId)
                .Include(x => x.Team)
                .Include(x => x.SurveySubmissions)
                .Include(x => x.AssignedUser)
                .Include(x => x.AutomationJob)
                .ThenInclude(x => x.Bot)
                .Include(x => x.WorkflowJobs)
                .ThenInclude(x => x.Bot)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (conversation == null)
            {
                return NotFound();
            }

            return Ok(conversation.ToContactViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> CreateConversationAsync([FromBody] CreateConversationForm form)
        {
            try
            {
                if (form == null)
                {
                    return BadRequest("model missing");
                }

                var blockPersonalEmails = context.SiteSettings
                    .Where(x => x.SiteId == SiteId)
                    .Select(x => x.BlockPersonalEmails)
                    .FirstOrDefault();

                if (form.SurveySubmissionForm != null && blockPersonalEmails)
                {
                    //validate the survey submission form
                    //right now we just need to check email answers for blocked emails
                    //everything else is handled on the front end

                    var answers = form.SurveySubmissionForm.Answers;
                    var errors = answers
                        .Select(answer =>
                            answer.Type == "email" && BlockedEmailDomains.IsBlocked(answer.Answer)
                                ? "The provided email address is not allowed."
                                : null)
                        .ToList();

                    if (errors.Any(x => x != null))
                    {
                        return BadRequest(new
                        {
                            Message = "The survey submission form contains invalid answers.",
                            SurveyErrors = errors
                        });
                    }
                }

                var team = await deploymentService.GetTeamFromDeploymentIdAsync(SiteId, form.DeploymentId);

                // Extract IP address from request
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                Logger.Info(string.Format("POST /Messenger/Conversations - IP: {0}", ipAddress));

                // Perform geolocation lookup (city-level where available)
                var city = await geoLocationService.GetCityAsync(ipAddress);
                Logger.Info(string.Format("GeoLocation result - CountryCode: {0}, CountryName: {1}",
                    city?.CountryCode, city?.CountryName));

                var model = new CreateConversationModel
                {
                    SiteId = SiteId,
                    TeamId = team.Id,
                    Language = form.Language,
                    Survey = form.SurveySubmissionForm,
                    ContactId = ContactId,
                    Source = ConversationSource.Web
                };

                // Populate geo fields if lookup succeeded
                if (city != null)
                {
                    model.GeoCountryCode = city.CountryCode;
                    model.CountryName = GeolocationHelper.GetCountryNameFromCode(city.CountryCode, city.CountryName, Logger);
                    model.CityName = city.CityName;
                    model.Latitude = city.Latitude;
                    model.Longitude = city.Longitude;
                    Logger.Info(string.Format("CreateConversationModel populated - GeoCountryCode: {0}, CountryName: {1}, CityName: {2}",
                        model.GeoCountryCode, model.CountryName, model.CityName));
                }
                else
                {
                    Logger.Warn(string.Format("GeoLocation lookup returned NULL for IP: {0}", ipAddress));
                }

                // Always include the ip address when available
                model.IpAddress = ipAddress;

                var (contactId, conversationBaseId) =
                    await conversationService.StartAsync(model);

                Logger.Info(string.Format("Conversation created - ContactId: {0}, ConversationId: {1}",
                    contactId, conversationBaseId));

                return Ok(new
                {
                    ContactId = contactId,
                    ConversationBaseId = conversationBaseId
                });
            }
            catch (Exception e)
            {
                Logger.Exception(e);
                return StatusCode(500, "An error occured while creating the conversation");
            }
        }

        [HttpGet("{id:long}/Messages")]
        public async Task<IActionResult> GetMessagesAsync(long id, long? lastMessageId = null, string language = null)
        {
            // Get conversation with contact language
            var conversation = await context.Conversations
                .Include(c => c.Contact)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (conversation == null)
            {
                return NotFound();
            }

            // If language parameter is not provided, fall back to Contact.Language
            if (string.IsNullOrWhiteSpace(language))
            {
                language = conversation.Contact.Language;
            }

            // If requesting translations and it's the first load (no lastMessageId),
            // ensure translations exist for the requested language
            if (lastMessageId == null && !string.IsNullOrWhiteSpace(language))
            {
                await messageService.UpdateTranslationsAsync(
                    siteId: SiteId,
                    conversationBaseId: id,
                    language: language,
                    secondaryLanguage: ""
                );
            }

            var messages = await messageService.GetTranslatedMessagesAsync(
                siteId: SiteId,
                conversationBaseId: id,
                lastMessageId: lastMessageId,
                take: 100,
                language: language
            );

            foreach (var msg in messages)
            {
                msg.Text = MessageScrubber.ScrubMessage(msg.Text);
            }

            var viewModels = messages.Select(x => new MessageViewModel(x));

            return Ok(viewModels);
        }

        // Returns geolocation info (city-level when available) for the calling IP addresses
        [HttpGet("Geo")]
        public async Task<IActionResult> GetGeoAsync()
        {
            try
            {
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

                var city = await geoLocationService.GetCityAsync(ipAddress);

                if (city == null)
                {
                    return NoContent();
                }

                // Return a flattened object including the detected IP and relevant location fields
                return Ok(new
                {
                    IpAddress = ipAddress,
                    CountryName = city.CountryName,
                    CountryCode = city.CountryCode,
                    CityName = city.CityName,
                    PostalCode = city.PostalCode,
                    Region = city.Region,
                    Latitude = city.Latitude,
                    Longitude = city.Longitude
                });
            }
            catch (Exception e)
            {
                Logger.Exception(e);
                return StatusCode(500, "An error occured while fetching geolocation/maxmind data");
            }
        }

        [HttpPost("DetectLanguage")]
        public async Task<IActionResult> DetectLanguageAsync([FromBody] DetectLanguageForm form)
        {
            if (string.IsNullOrWhiteSpace(form.Text))
            {
                return BadRequest("Text is required");
            }

            try
            {
                var (language, confidence) = await translateService.DetectLanguageWithConfidence(form.Text);

                return Ok(new
                {
                    Language = language,
                    Confidence = confidence
                });
            }
            catch (Exception e)
            {
                Logger.Exception(e);
                return StatusCode(500, "An error occured while detecting language");
            }
        }
    }

    public class CreateConversationForm
    {
        public string DeploymentId { get; set; }
        public SurveySubmissionForm SurveySubmissionForm { get; set; }
        public string Language { get; set; }
        public string Type { get; set; }
    }

    public class SurveySubmissionForm
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public List<SurveyAnswerForm> Answers { get; set; }
        public Dictionary<string, string> ExtractedData { get; set; }
    }

    public class SurveyAnswerForm
    {
        public int Id { get; set; }
        public string Question { get; set; }
        public string Type { get; set; }
        public string Answer { get; set; }
    }

    public class DetectLanguageForm
    {
        public string Text { get; set; }
    }
}