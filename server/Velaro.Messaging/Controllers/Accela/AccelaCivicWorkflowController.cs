using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Services.CRM.Accela;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Net.Http;

namespace Velaro.Messaging.Controllers.Accela
{
    public class AccelaCivicWorkflowController(MessagingContext context, IAccelaCivicWorkflowService workflowService, IAccelaCivicSearchService searchService) : ClientControllerBase
    {
        #region Records endpointss
        [AllowAnonymous]
        [HttpGet("Accela/GetRecordFromWorkFlow")]
        public async Task<IActionResult> GetRecordFromWorkFlow([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var agencyName = Convert.ToString(data.agencyName);
            var recordId = Convert.ToString(data.recordId);
            var config = await GetAccelaConfig(agencyName);

            dynamic result = await workflowService.GetRecordAync(config, HttpMethod.Get, recordId);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("Accela/CreateRecordFromWorkFlow")]
        public async Task<IActionResult> CreateRecordFromWorkflowAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var agencyName = Convert.ToString(data.agencyName);
            var conversation = await GetConversation(jobId);
            var config = await GetAccelaConfig(agencyName);

            dynamic result = await workflowService.CreateRecordAsync(config, conversation, data, "records", HttpMethod.Post);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPut("Accela/UpdateRecordFromWorkFlow")]
        public async Task<IActionResult> UpdateRecordFromWorkFlow([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var agencyName = Convert.ToString(data.agencyName);
            var recordId = Convert.ToString(data.recordId);
            var conversation = await GetConversation(jobId);
            var config = await GetAccelaConfig(agencyName);

            dynamic result = await workflowService.UpdateRecordAsync(config, conversation, data, recordId, "records", HttpMethod.Put);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpDelete("Accela/DeleteRecordFromWorkFlow")]
        public async Task<IActionResult> DeleteRecordFromWorkflowAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var agencyName = Convert.ToString(data.agencyName);
            var recordId = Convert.ToString(data.recordId);
            var config = await GetAccelaConfig(agencyName);

            dynamic result = await workflowService.DeleteRecordAsync(config, data, HttpMethod.Delete);

            return Ok(result);
        }

        #endregion

        #region Contacts endpoints
        [AllowAnonymous]
        [HttpGet("Accela/GetContactFromWorkFlow")]
        public async Task<IActionResult> GetContactFromWorkFlow([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var agencyName = Convert.ToString(data.agencyName);
            var recordId = Convert.ToString(data.recordId);
            var config = await GetAccelaConfig(agencyName);

            dynamic result = await workflowService.GetContactAync(config, HttpMethod.Get, recordId);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("Accela/CreateContactFromWorkFlow")]
        public async Task<IActionResult> CreateContactFromWorkFlow([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var agencyName = Convert.ToString(data.agencyName);
            var conversation = await GetConversation(jobId);
            var config = await GetAccelaConfig(agencyName);

            dynamic result = await workflowService.CreateContactAsync(config, conversation, data, "contacts", HttpMethod.Post);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPut("Accela/UpdateContactFromWorkFlow")]
        public async Task<IActionResult> UpdateContactFromWorkFlow([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var agencyName = Convert.ToString(data.agencyName);
            var recordId = Convert.ToString(data.recordId);
            var conversation = await GetConversation(jobId);
            var config = await GetAccelaConfig(agencyName);

            dynamic result = await workflowService.UpdateContactAsync(config, conversation, data, recordId, "contacts", HttpMethod.Put);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpDelete("Accela/DeleteContactFromWorkFlow")]
        public async Task<IActionResult> DeleteContactFromWorkFlow([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var agencyName = Convert.ToString(data.agencyName);
            var recordId = Convert.ToString(data.recordId);
            var config = await GetAccelaConfig(agencyName);

            dynamic result = await workflowService.DeleteContactAsync(config, data, HttpMethod.Delete);

            return Ok(result);
        }
        #endregion

        #region Search endpoints
        [AllowAnonymous]
        [HttpPost("Accela/SearchContactFromWorkFlow")]
        public async Task<IActionResult> SearchContactFromWorkFlow([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var agencyName = Convert.ToString(data.agencyName);
            var config = await GetAccelaConfig(agencyName);

            dynamic result = await searchService.SearchContactAsync(config, data, HttpMethod.Post, "contacts");

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("Accela/SearchRecordFromWorkFlow")]
        public async Task<IActionResult> SearchRecordFromWorkFlow([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var agencyName = Convert.ToString(data.agencyName);
            var config = await GetAccelaConfig(agencyName);

            dynamic result = await searchService.SearchContactAsync(config, data, HttpMethod.Post, "records");

            return Ok(result);
        }
        #endregion

        #region Helper Methods
        private async Task<AccelaCivicConfig> GetAccelaConfig(string agencyName)
        {
            var config = await context.AccelaCivicConfigs
                .Where(x => x.AgencyName == agencyName)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                throw new Exception("Accela config missing");
            }

            return config;
        }

        private async Task<Conversation> GetConversation(string jobid)
        {
            return await (from c in context.Conversations
                          join wj in context.WorkflowJobs on c.Id equals wj.ConversationBaseId
                          where wj.Id == jobid
                          select c)
               .Include(x => x.Contact)
               .Include(x => x.Team)
               .Include(x => x.Attributes)
               .FirstOrDefaultAsync();
        }
        #endregion
    }
}
