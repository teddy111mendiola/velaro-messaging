using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Extensions;
using Velaro.Messaging.Services.CRM.NetSuite;
using Velaro.Messaging.Services.Workflows;

namespace Velaro.Messaging.Controllers.CRMs
{
    public class NetSuiteWorkflowController(INetSuiteApi netSuiteApi, MessagingContext context, INetSuiteSearchService netSuiteSearchService,
        INetSuiteUtils netSuiteUtils, INetSuiteWorkflowService netSuiteWorkflowService)
        : Controller //Change to client controllerbase once joe adds auth settings to post node in automation
    {
        protected int SiteId => HttpContext.Request.GetClientSiteId().GetValueOrThrow();

        [HttpPost("NetSuite/CreateLeadFromWorkflow")]
        public async Task<IActionResult> CreateLeadFromWorkflowAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);

            dynamic lead = await netSuiteWorkflowService.CreateNetSuiteLeadOrProspect(config, conversation, data, "Lead");

            return Ok();
        }

        [HttpPost("NetSuite/CreateProspectFromWorkflow")]
        public async Task<IActionResult> CreateProspectFromWorkflowAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);

            dynamic lead = await netSuiteWorkflowService.CreateNetSuiteLeadOrProspect(config, conversation, data, "Prospect");

            return Ok();
        }

        [HttpPost("NetSuite/CreateCustomerFromWorkflow")]
        public async Task<IActionResult> CreateCustomerFromWorkflowAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);
           
            dynamic customer = await netSuiteWorkflowService.CreateNetSuiteCustomer(config, conversation, data, "Customer");
            return Ok(customer);
        }

        [HttpPost("NetSuite/CreateAccountFromWorkflow")]
        public async Task<IActionResult> CreateAccountFromWorkflowAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);
           
            dynamic customer = await netSuiteWorkflowService.CreateNetSuiteAccount(config, conversation, data, "Account");
            return Ok(customer);
        }
        
        [HttpPut("NetSuite/UpdateLeadFromWorkflow")]
        public async Task<IActionResult> UpdateLeadFromWorkflowAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);

            dynamic lead = await netSuiteWorkflowService.CreateNetSuiteCustomer(config, conversation, data, "Lead", HttpMethod.Patch);

            return Ok();
        }

        private async Task<NetSuiteConfig> GetNetSuiteConfig(Conversation conversation)
        {
            var config = await context.NetSuiteConfigs
                .Where(x => x.SiteId == conversation.SiteId)
                //.Where(x => x.Team == conversation.Team)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                throw new Exception("NetSuite config missing");
            }

            return config;
        }
        
        [HttpGet("NetSuite/GetTicketFromWorkflow")]
        public async Task<IActionResult> GetTicketFromWorkflow([FromBody] dynamic search)
        {
            var response = new CustomActionWorkflowResponse();
            string jobId = Convert.ToString(search.jobId);
            int selectedConfig = Convert.ToInt32(search.selectedconfig);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            
            var config = selectedConfig > 0 ? await netSuiteSearchService.GetNetSuiteConfigAsync(selectedConfig, SiteId) : await GetNetSuiteConfig(conversation);

            var ticketSearchFields = netSuiteUtils.GetSearchFieldsFromConfig(config, (JObject)search, "SupportCase");

            var searchFields = netSuiteUtils.GetAllUsedForSearchFields(config, "SupportCase");

            if (searchFields.Any(f => f.Equals("createddate", StringComparison.OrdinalIgnoreCase)))
            {
                searchFields = searchFields
                    .Select(f => f.Equals("createddate", StringComparison.OrdinalIgnoreCase)
                        ? "datecreated"
                        : f)
                    .ToList();
            }

            var fieldsString = string.Join(", ", searchFields);

            if (ticketSearchFields.ContainsKey("createddate"))
            {
                ticketSearchFields["datecreated"] = ticketSearchFields["createddate"];
                ticketSearchFields.Remove("createddate");
            }

            var whereCondition = netSuiteSearchService.BuildAndWhereCondition(ticketSearchFields);

            var query = $"SELECT {fieldsString} FROM supportcase {whereCondition}";
            dynamic json = await netSuiteApi.ExecuteQueryAsync<object>(config, query);
            
            List<NewWorkflowProp> workflowProps = netSuiteUtils.GetFieldsToShowInSearchResults(config, json, "SupportCase");
            response.Data.AddRange(workflowProps);

            return Ok(response);
        }

        [HttpGet("NetSuite/GetLeadFromWorkflow")]
        public async Task<IActionResult> GetLeadFromWorkflow([FromBody] dynamic search)
        {
            var response = new CustomActionWorkflowResponse();
            string jobId = Convert.ToString(search.jobId);
            int selectedConfig = Convert.ToInt32(search.selectedconfig);
            var conversation = await netSuiteUtils.GetConversation(jobId);

            var config = selectedConfig > 0 ? await netSuiteSearchService.GetNetSuiteConfigAsync(selectedConfig, SiteId) : await GetNetSuiteConfig(conversation);

            var ticketSearchFields = netSuiteUtils.GetSearchFieldsFromConfig(config, (JObject)search, "Lead");
            
            var whereCondition = netSuiteSearchService.BuildAndWhereCondition(ticketSearchFields);

            var query = $"SELECT * FROM customer {whereCondition}";
            dynamic json = await netSuiteApi.ExecuteQueryAsync<object>(config, query);
            
            List<NewWorkflowProp> workflowProps = netSuiteUtils.GetFieldsToShowInSearchResults(config, json, "Lead");
            response.Data.AddRange(workflowProps);

            return Ok(response);
        }

        [HttpGet("NetSuite/GetCreatedCaseRecordFromWorkflow")]
        public async Task<IActionResult> GetCreatedCaseRecordFromWorkflow([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);

            var caseRecord =  await netSuiteWorkflowService.GetNetSuiteSupportCaseRecord(config, data, "SupportCase");

            return Ok(caseRecord);
        }
        
        [HttpPost("NetSuite/CreateOpportunityRestFromWorkflow")]
        public async Task<IActionResult> CreateOpportunityRestFromWorkflow([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);

            dynamic opportunity = await netSuiteWorkflowService.CreateNetSuiteOpportunityRest(config, conversation, data, "Opportunity");
            return Ok(opportunity);
        }

        [HttpPost("NetSuite/CreateOpportunityFromWorkflow")]
        public async Task<IActionResult> CreateOpportunityFromWorkflow([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);

            dynamic opportunity = await netSuiteWorkflowService.CreateNetSuiteOpportunity(config, conversation, data, "Opportunity");
            return Ok(opportunity);
        }
        
        [HttpPost("NetSuite/CreateSalesOrderFromWorkflow")]
        public async Task<IActionResult> CreateSalesOrderFromWorkflow([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);
            
            dynamic salesOrder = await netSuiteWorkflowService.CreateNetSuiteSalesOrder(config, conversation, data);
            return Ok(salesOrder);
        }
        
        [HttpGet("NetSuite/GetSalesOrderFromWorkflow")]
        public async Task<IActionResult> GetSalesOrderFromWorkflow([FromBody] dynamic search)
        {
            var response = new CustomActionWorkflowResponse();
            string jobId = Convert.ToString(search.jobId);
            int selectedConfig = Convert.ToInt32(search.selectedconfig);
            var conversation = await netSuiteUtils.GetConversation(jobId);

            var config = selectedConfig > 0 ? await netSuiteSearchService.GetNetSuiteConfigAsync(selectedConfig, SiteId) : await GetNetSuiteConfig(conversation);

            var salesOrderSearchFields = netSuiteUtils.GetSearchFieldsFromConfig(config, (JObject)search, "Order");
            var searchFields = netSuiteUtils.GetAllUsedForSearchFields(config, "Order");

            if (searchFields.Any(f => f.Equals("orderstatus", StringComparison.OrdinalIgnoreCase)))
            {
                searchFields = searchFields
                    .Select(f => f.Equals("orderstatus", StringComparison.OrdinalIgnoreCase)
                        ? "status"
                        : f)
                    .ToList();
            }


            var fieldsString = string.Join(", ", searchFields);

            var whereCondition = netSuiteSearchService.BuildAndWhereCondition(salesOrderSearchFields);

            var query = $"SELECT {fieldsString} FROM transaction {whereCondition} AND recordtype = 'salesorder'";
            dynamic json = await netSuiteApi.ExecuteQueryAsync<object>(config, query);
            
            List<NewWorkflowProp> workflowProps = netSuiteUtils.GetFieldsToShowInSearchResults(config, json, "Order");
            response.Data.AddRange(workflowProps);

            return Ok(response);
        }

        [HttpGet("NetSuite/GetSalesOrderFromWorkflowById")]
        public async Task<IActionResult> GetSalesOrderById([FromBody] NetsuiteSearchViewModel search)
        {
            try
            {
                var config = await netSuiteSearchService.GetNetSuiteConfigAsync(search.SelectedConfig, SiteId);

                var searchResult = await netSuiteApi.GetSalesOrderOrItemByIdAsync(config, search.SearchText);
                return Ok(searchResult);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }

        [HttpGet("NetSuite/GetSalesOrderItemFromWorkflowById")]
        public async Task<IActionResult> GetSalesOrderItemById([FromBody] dynamic data)
        {
            try
            {
                var response = new CustomActionWorkflowResponse();
                string jobId = Convert.ToString(data.jobId);
                var conversation = await netSuiteUtils.GetConversation(jobId);
                var config = await GetNetSuiteConfig(conversation);
                var orderId = Convert.ToString(data.id);

                var searchResult = await netSuiteApi.GetSalesOrderOrItemByIdAsync(config, orderId, true);

                List<NewWorkflowProp> workflowProps = netSuiteUtils.GetFieldsToShowInSearchResults(config, searchResult, "Order");
                response.Data.AddRange(workflowProps);

                return Ok(response);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }

        [HttpPost("NetSuite/CreateSupportCaseFromWorkflow")]
        public async Task<IActionResult> CreateSupportCaseFromWorkflowAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);

            await netSuiteWorkflowService.CreateNetSuiteSupportCase(config, conversation, data, "SupportCase");

            return Ok();
        }

        [HttpGet("NetSuite/GetTransactionsFromWorkflow")]
        public async Task<IActionResult> GetTransactionsFromWorkflowAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);

            var transactions = await netSuiteWorkflowService.GetNetSuiteTransactionsRecord(config, data, "Transaction");

            return Ok(transactions);
        }

        [HttpGet("NetSuite/GetProductsFromWorkflow")]
        public async Task<IActionResult> GetProductsFromWorkflowAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);

            var products = await netSuiteWorkflowService.GetNetSuiteProductsRecord(config, data, "Products");

            return Ok(products);
        }

        [HttpGet("NetSuite/GetReturnAuthorizationIDsFromWorkflow")]
        public async Task<IActionResult> GetReturnAuthorizationIDsFromWorkflowAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);

            var result = await netSuiteWorkflowService.GetNetSuiteReturnAuthorization(config, data, "returnAuthorization");

            if (result != null)
            {
                var ids = netSuiteUtils.ExtractIdsFromItem(result);
                return Ok(ids);
            }

            return Ok(new List<string>());

        }

        [HttpGet("NetSuite/GetReturnAuthorizationByIDFromWorkflow")]
        public async Task<IActionResult> GetReturnAuthorizationByIDFromWorkflowAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            string id = Convert.ToString(data.id);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);

            var result = await netSuiteWorkflowService.GetNetSuiteReturnAuthorization(config, data, "ReturnAuthorization", id);

            return Ok(result);
        }
        
        [HttpPost("NetSuite/CreateReturnAuthorizationFromWorkflow")]
        public async Task<IActionResult> CreateReturnAuthorizationFromWorkflowAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);

            var result = await netSuiteWorkflowService.CreateNetSuiteReturnAuthorization(config, conversation, data, "ReturnAuthorization");

            return Ok(result);
        }
        
        [HttpPost("NetSuite/UpdateReturnAuthorizationFromWorkflow")]
        public async Task<IActionResult> UpdateReturnAuthorizationFromWorkflowAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);

            var result = await netSuiteWorkflowService.CreateNetSuiteReturnAuthorization(config, conversation, data, "ReturnAuthorization", HttpMethod.Patch);

            return Ok(result);
        }

        [HttpDelete("NetSuite/DeleteReturnAuthorizationFromWorkFlow")]
        public async Task<IActionResult> DeleteReturnAuthorizationAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var id = Convert.ToString(data.id);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);

            dynamic result = await netSuiteWorkflowService.DeleteRecordAsync(config, data, "returnAuthorization", HttpMethod.Delete);

            return Ok(result);
        }

        [HttpGet("NetSuite/GetEstimateFromWorkflow")]
        public async Task<IActionResult> GetEstimateFromWorkflowAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            string id = Convert.ToString(data.id);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);

            var result = await netSuiteWorkflowService.GetNetSuiteEstimate(config, data, "Estimate", id);

            return Ok(result);
        }

        [HttpPost("NetSuite/CreateEstimateFromWorkflow")]
        public async Task<IActionResult> CreateEstimateFromWorkflowAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var id = Convert.ToString(data.id);
            var conversation = await netSuiteUtils.GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);

            dynamic estimate = await netSuiteWorkflowService.CreateNetSuiteEstimate(config, conversation, data, "Estimate", HttpMethod.Post);
            return Ok(estimate);
        }

    }

}
