using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Logic.Rules;
using Velaro.Messaging.Logic.Rules.TriggerRules;
using Velaro.Messaging.Services;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Controllers.Messenger
{
    [Route("Messenger/Survey")]
    public class MessengerSurveyController(
        TriggerRuleRunner ruleRunner,
        ContactService contactService,
        MessagingContext context,
        SurveyService surveyService) : MessengerControllerBase
    {
        [HttpGet("prechat")]
        public async Task<IActionResult> GetPrechatSurveyAsync()
        {
            var contact = await contactService.GetByIdAsync(SiteId, ContactId);
            if (contact == null)
            {
                throw new Exception("Can't find contact when trying to Get prechat survey");
            }

            var surveyViewModel = await FindSurveyAsync("prechat", contact);
            return Ok(surveyViewModel);
        }

        [HttpGet("postchat/{conversationBaseId}")]
        public async Task<IActionResult> GetPostchatAsync(long conversationBaseId)
        {
            var conversation = context.ConversationBases
                .Include(x => x.Contact)
                .Include(x => x.WorkflowJobs)
                .Include(x => x.AutomationJob)
                .FirstOrDefault(x => x.Id == conversationBaseId);

            if (conversation == null)
            {
                throw new Exception("Can't find conversation when trying to get postchat survey");
            }

            var surveyViewModel = await FindSurveyAsync("postchat", conversation);
            return Ok(surveyViewModel);
        }

        [HttpGet("unavailable/{conversationBaseId}")]
        public async Task<IActionResult> GetUnavailableAsync(long conversationBaseId)
        {
            var conversation = context.ConversationBases
                .Include(x => x.Contact)
                .Include(x => x.WorkflowJobs)
                .Include(x => x.AutomationJob)
                .FirstOrDefault(x => x.Id == conversationBaseId);

            if (conversation == null)
            {
                throw new Exception("Can't find conversation when trying to get postchat survey");
            }

            if (conversation.Status != ConversationStatus.Missed)
            {
                throw new Exception("Trying to get unavailable survey for a conversation that is not missed");
            }

            var surveyViewModel = await FindSurveyAsync("unavailable", conversation);
            return Ok(surveyViewModel);
        }
        
        [HttpPost("netsuite/listfields")]
        public async Task<IActionResult> GetNetSuiteListFields([FromBody] List<NetSuiteMapping> mappings)
        {
            try
            {
                var netSuiteListFields = await surveyService.NetSuiteListFieldsAsync(SiteId, mappings);
                return Ok(netSuiteListFields);
            }
            catch (Exception ex)
            {
                //Logger.Error($"Error fetching NetSuite list fields: {ex.Message}");
                return StatusCode(500, "Failed to fetch list fields");
            }
        }

        private async Task<SurveyViewModel> FindSurveyAsync(string type, IConvertForEval model)
        {
            var surveyId = type switch
            {
                "prechat" => (await ruleRunner.RunUsePrechatSurveyAsync(SiteId, model))?.SurveyId,
                "postchat" => (await ruleRunner.RunUsePostchatSurveyAsync(SiteId, model))?.SurveyId,
                "unavailable" => (await ruleRunner.RunUseUnavailableSurveyAsync(SiteId, model))?.SurveyId,
                _ => null
            };

            if (!surveyId.HasValue)
            {
                return null;
            }

            var survey = await surveyService.GetByIdAsync(SiteId, surveyId.Value);
            if (survey == null)
            {
                throw new Exception("Rule returned a survey id that does not exist");
            }

            return new SurveyViewModel(survey);
        }
    }
}