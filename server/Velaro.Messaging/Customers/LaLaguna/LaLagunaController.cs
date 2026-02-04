using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Controllers.CRMs;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Integrations.Common;
using Velaro.Messaging.Services.CRM.NetSuite;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Customers.LaLaguna
{
    public class LaLagunaController(INetSuiteApi netSuiteApi, MessagingContext context, HttpClient httpClient)
        : Controller //Change to client controllerbase once joe adds auth settings to post node in automation
    {
        private readonly IntegrationLogger _integrationLogger = new(context);
        private readonly string _integrationType = "NetSuite";
        private static readonly ILoggingService Logger = new LoggingService<NetSuiteAutomationController>();
        private static string url = "https://hook.us2.make.com/ppcew3p4td41vuf1g1fuocew4obkmrew";

        [HttpPost("Workflow/LaLaguna/CreateLead")]
        public async Task<IActionResult> CreateLeadAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            string email = data.email;
            var conversation = await GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);
            
            // Logger.Info("Checking for duplicate records when creating lead for phone number: " + conversation.Contact.Phone);
            // dynamic genericSearchResult = await ExecuteNetSuiteQuery(config, $"SELECT * FROM customer WHERE phone like '{conversation.Contact.Phone}'", limit: 1);
            // string resultsString = genericSearchResult.ToString();
            // Logger.Info("Generic search result when creating lead for phone number: " + conversation.Contact.Phone + " number of items found " + genericSearchResult.items.Count + " " + resultsString.Substring(0, 100));

            // if (genericSearchResult.items.Count == 0)
            // {
                var subsidiary = await GetNetSuiteSubsidiary(config);
                dynamic lead = await CreateNetSuiteLead(config, subsidiary, conversation, email);
            // }

            return Ok();
        }

        [HttpPost("Workflow/LaLaguna/CreateCustomer")]
        public async Task<IActionResult> CreateCustomerAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            string interestedProperty = data.interestedProperty;
            string email = data.email;
            var conversation = await GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);
            var subsidiary = await GetNetSuiteSubsidiary(config);

            // dynamic leadSearchResult = await ExecuteNetSuiteQuery(config, $"SELECT * FROM customer WHERE phone like '{conversation.Contact.Phone}' AND searchstage like 'Cliente Potencial'", limit: 1);
            // Logger.Info("Lead search result for phone number: " + conversation.Contact.Phone + " number of items found " + leadSearchResult.items.Count + " " + leadSearchResult);

            //Originally, La Laguna asked us to create both a lead and a customer
            //Now if a lead exist they want to upgrade it to a customer
            //Leaving this code here in case they change their minds again
            // if (leadSearchResult.items.Count == 0)
            // {
            //     dynamic lead = await CreateNetSuiteLead(config, subsidiary, conversation);
            // }

            // dynamic customerSearchResult = await ExecuteNetSuiteQuery(config, $"SELECT * FROM customer WHERE phone like '{conversation.Contact.Phone}' AND searchstage like 'Cliente'", limit: 1);
            // Logger.Info("Customer search result for phone number: " + conversation.Contact.Phone + " number of items found " + customerSearchResult.items.Count + " " + customerSearchResult);
            //
            // dynamic genericSearchResult = await ExecuteNetSuiteQuery(config, $"SELECT * FROM customer WHERE phone like '{conversation.Contact.Phone}'", limit: 1);
            // Logger.Info("Generic search result for phone number: " + conversation.Contact.Phone + " number of items found " + genericSearchResult.items.Count + " " + genericSearchResult);
            //
            var customer = await CreateNetSuiteCustomer(config, subsidiary, conversation, email);
            await CreateNetSuiteOpportunity(config, conversation, interestedProperty);

            // if (customerSearchResult.items.Count == 0)
            // {
            //     dynamic customer;
            //     //if we have a lead upgrade it to customer
            //     if (leadSearchResult.items.Count > 0)
            //     {
            //         Logger.Info("Found lead with id: " + leadSearchResult.items[0].id.ToString());
            //         var leadId = leadSearchResult.items[0].id.ToString();
            //         customer = await UpgradeNetSuiteLeadToCustomer(config, subsidiary, conversation, leadId, email);
            //     }
            //     else
            //     {
            //         customer = await CreateNetSuiteCustomer(config, subsidiary, conversation, email);
            //     }
            //
            //     await CreateNetSuiteOpportunity(config, conversation, customer?.ToString(), interestedProperty);
            // }
            // else
            // {
            //     Logger.Info("Found customer with id: " + customerSearchResult.items[0].id.ToString());
            //     await CreateNetSuiteOpportunity(config, conversation, customerSearchResult.items[0].id.ToString(), interestedProperty);
            // }
            return Ok();
        }

        private async Task<Conversation> GetConversation(string jobid)
        {
            return await context.Conversations
                .Include(x => x.Contact)
                .Include(x => x.Team)
                .Include(x => x.Attributes)
                .FirstOrDefaultAsync(x => x.AutomationJobId == jobid);
        }

        private async Task<NetSuiteConfig> GetNetSuiteConfig(Conversation conversation)
        {
            var config = await context.NetSuiteConfigs
                .Where(x => x.SiteId == conversation.SiteId)
                .Where(x => x.Team == conversation.Team)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                throw new Exception("NetSuite config missing");
            }

            return config;
        }

        private async Task<string> GetNetSuiteSubsidiary(NetSuiteConfig config)
        {
            var subsidiary = await context.NetSuiteMappings
                .Where(x => x.NetSuiteConfigId == config.Id)
                .Where(x => x.NetSuiteField == "subsidiary")
                .Select(x => x.DefaultValue)
                .FirstOrDefaultAsync();

            if (subsidiary == null)
            {
                await HandleMissingFieldError(config.SiteId,"subsidiary", "lead");
            }

            return subsidiary;
        }

        private async Task<dynamic> ExecuteNetSuiteQuery(NetSuiteConfig config, string query, int limit = 1)
        {
            return await netSuiteApi.ExecuteQueryAsync<object>(config, query, limit);
        }

        private async Task HandleMissingFieldError(int siteId, string field, string entity)
        {
            await _integrationLogger.LogExecutionMessageAsync(siteId, _integrationType, $"NetSuite {field} missing - create a row for {field} in the NetSuite {entity} and provide a default value");
            throw new Exception($"NetSuite {field} missing - create a row for {field} in the NetSuite {entity} and provide a default value");
        }
        
        private async Task<object>  CreateNetSuiteLead(NetSuiteConfig config, string subsidiary, Conversation conversation, string email)
        {
            Logger.Info("CreateNetSuiteLead: " + conversation.Contact.DisplayName + " email " + email);
            var fields = new List<Object>();
            var leadCreateFields = context.NetSuiteMappings
                .Where(x => x.NetSuiteConfigId == config.Id)
                .Where(x => x.RecordType == "Lead")
                .Where(x => x.Create)
                .Where(x => x.DefaultValue != null)
                .Select(x => new { name = x.NetSuiteField, value = x.DefaultValue })
                .ToList();
            
            if (conversation.Contact.DisplayName.Contains(' '))
            {
                var name = conversation.Contact.DisplayName.Split(" ");
                fields.Add(new { name = "firstname", value = name[0] });
                fields.Add(new { name = "lastname", value = name[1] });
            }
            else
            {
                fields.Add(new { name = "firstname", value = conversation.Contact.DisplayName });
                fields.Add(new { name = "lastname", value = conversation.Contact.DisplayName });
            }
            
            fields.Add(new { name = "isperson", value = "T" });
            fields.Add(new { name = "phone", value = conversation.Contact.Phone });
            fields.Add(new { name = "subsidiary", value = subsidiary });
            
            foreach (var field in leadCreateFields)
            {
                fields.Add(new { name = field.name, value = field.value });
            }
            
            if(email != null)
                fields.Add(new { name = "email", value = email });
            else if(conversation.Contact?.Email != null)
                fields.Add(new { name = "email", value = conversation.Contact?.Email });
            
            //This is logic specifically for La Laguna and uses a hardcoded netsuite field id
            var facebookReferral = conversation.Attributes.FirstOrDefault(x => x.Name == "facebook_referral")?.Value;
            if (facebookReferral != null)
            {
                dynamic referralData = JsonConvert.DeserializeObject(facebookReferral);
                if(referralData != null)
                    fields.Add(new { name = "custentitycustentity_ci_campana", value = referralData.headline});
            }

            var leadSource = await GetLeadSource(config, conversation);
            fields.Add(new { name = "leadsource", value = leadSource });
            
            // Laguna ask us to hard code cust form for now
            // var customForm = "53";
            // fields.Add(new { name = "customform", value = customForm });
            
            //End la laguna specific stuff
        
            try
            {
                return await LagunaMakeEndpoint(fields);
            }
            catch (Exception e)
            {
                Logger.Error($"Error creating NetSuite Lead {e}");
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
                return e;
            }
        }

        private async Task<object> LagunaMakeEndpoint(List<object> fields)
        {
            var json = JsonConvert.SerializeObject(new
            {
                fieldMappings = fields
            });

            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            
            //var headerValue = GetAuthHeaderValue(HttpMethod.Post, url, config);

            //request.Headers.Authorization = new AuthenticationHeaderValue("OAuth", headerValue);
            request.Headers.Add("Prefer", "transient");
            
            Logger.Info("Sending payload to NetSuite: " + json);
            var resp = await httpClient.SendAsync(request);
            var respContent = await resp.Content.ReadAsStringAsync();
            Logger.Info("Got response from NetSuite: " + respContent);
            // var searchResult =
            //     await netSuiteApi.RelayAsync(config, "create", new List<string> { "Lead" }, fields);
            return respContent;
        }

        private async Task<object>  CreateNetSuiteCustomer(NetSuiteConfig config, string subsidiary, Conversation conversation, string email)
        {
            Logger.Info("CreateNetSuiteCustomer: " + conversation.Contact.DisplayName + " email " + email);
            var fields = new List<Object>();
            
            var customerCreateFields = context.NetSuiteMappings
                .Where(x => x.NetSuiteConfigId == config.Id)
                .Where(x => x.RecordType == "Customer")
                .Where(x => x.Create)
                .Where(x => x.DefaultValue != null)
                .Select(x => new { name = x.NetSuiteField, value = x.DefaultValue })
                .ToList();

            if (conversation.Contact.DisplayName.Contains(' '))
            {
                var name = conversation.Contact.DisplayName.Split(" ");
                fields.Add(new { name = "firstname", value = name[0] });
                fields.Add(new { name = "lastname", value = name[1] });
            }
            else
            {
                fields.Add(new { name = "firstname", value = conversation.Contact.DisplayName });
                fields.Add(new { name = "lastname", value = conversation.Contact.DisplayName });
            }
            
            fields.Add(new { name = "isperson", value = "T" });
            fields.Add(new { name = "phone", value = conversation.Contact.Phone });
            fields.Add(new { name = "subsidiary", value = subsidiary });
            
            foreach (var field in customerCreateFields)
            {
                fields.Add(new { name = field.name, value = field.value });
            }
            
            if(email != null)
                fields.Add(new { name = "email", value = email });
            else if(conversation.Contact?.Email != null)
                fields.Add(new { name = "email", value = conversation.Contact?.Email });
            
            //This is logic specifically for La Laguna and uses a hardcoded netsuite field id
            var facebookReferral = conversation.Attributes.FirstOrDefault(x => x.Name == "facebook_referral")?.Value;
            if (facebookReferral != null)
            {
                dynamic referralData = JsonConvert.DeserializeObject(facebookReferral);
                if(referralData != null)
                    fields.Add(new { name = "custentitycustentity_ci_campana", value = referralData.headline});
            }
            
            var leadSource = await GetLeadSource(config, conversation);
            fields.Add(new { name = "leadsource", value = leadSource });
            
            //End la laguna specific stuff
        
            try
            {
                // var searchResult =
                //     await netSuiteApi.RelayAsync(config, "create", new List<string> { "Customer" }, fields);
                return await LagunaMakeEndpoint(fields);
                // return searchResult;
            }
            catch (Exception e)
            {
                Logger.Error($"Error creating NetSuite Customer {e}");
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
                return e;
            }
        }
        
        private async Task<object>  UpgradeNetSuiteLeadToCustomer(NetSuiteConfig config, string subsidiary, Conversation conversation, string leadId, string email)
        {
            Logger.Info("UpgradeNetSuiteLeadToCustomer: " + conversation.Contact.DisplayName + " " + email);
            
            var customerCreateFields = context.NetSuiteMappings
                .Where(x => x.NetSuiteConfigId == config.Id)
                .Where(x => x.RecordType == "Customer")
                .Where(x => x.Create)
                .Where(x => x.DefaultValue != null)
                .Select(x => new { name = x.NetSuiteField, value = x.DefaultValue })
                .ToList();
            
            
            var fields = new List<Object>();
            if (conversation.Contact.DisplayName.Contains(' '))
            {
                var name = conversation.Contact.DisplayName.Split(" ");
                fields.Add(new { name = "firstname", value = name[0] });
                fields.Add(new { name = "lastname", value = name[1] });
            }
            else
            {
                fields.Add(new { name = "firstname", value = conversation.Contact.DisplayName });
                fields.Add(new { name = "lastname", value = conversation.Contact.DisplayName });
            }
            
            fields.Add(new { name = "isperson", value = "T" });
            fields.Add(new { name = "phone", value = conversation.Contact.Phone });
            fields.Add(new { name = "subsidiary", value = subsidiary });
            
            foreach (var field in customerCreateFields)
            {
                fields.Add(new { name = field.name, value = field.value });
            }
            
            if(email != null)
                fields.Add(new { name = "email", value = email });
            else if(conversation.Contact?.Email != null)
                fields.Add(new { name = "email", value = conversation.Contact?.Email });
            
            //This is logic specifically for La Laguna and uses a hardcoded netsuite field id
            var facebookReferral = conversation.Attributes.FirstOrDefault(x => x.Name == "facebook_referral")?.Value;
            if (facebookReferral != null)
            {
                dynamic referralData = JsonConvert.DeserializeObject(facebookReferral);
                if(referralData != null)
                    fields.Add(new { name = "custentitycustentity_ci_campana", value = referralData.headline});
            }
            
            var leadSource = await GetLeadSource(config, conversation);
            fields.Add(new { name = "leadsource", value = leadSource });
            
            // var entityStatus = await GetCustomerEntityStatus(config, conversation);
            // fields.Add(new { name = "entitystatus", value = entityStatus });
            //End la laguna specific stuff
        
            try
            {
                // var searchResult =
                //     await netSuiteApi.RelayAsync(config, "update", new List<string> { "Customer" }, fields, leadId);
                // return searchResult;
                return await LagunaMakeEndpoint(fields);
            }
            catch (Exception e)
            {
                Logger.Error($"Error creating NetSuite Customer {e}");
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
                return e;
            }
        }
        
        private async Task CreateNetSuiteOpportunity(NetSuiteConfig config, Conversation conversation, string interestedProperty)
        {
            Logger.Info("CreateNetSuiteOpportunity: " + conversation.Contact.DisplayName + " interested property " + interestedProperty);

            var opportunityCreateFields = context.NetSuiteMappings
                .Where(x => x.NetSuiteConfigId == config.Id)
                .Where(x => x.RecordType == "Opportunity")
                .Where(x => x.Create)
                .Where(x => x.DefaultValue != null)
                .Select(x => new { name = x.NetSuiteField, value = x.DefaultValue })
                .ToList();
            
            //These are the current, hardcoded items from la laguna
            //These can be configured and setup in the netsuite mappings table, but in case they aren't I am defaulting them here
            var lagunaReqFields = new List<(string, string)>
            {
                ("customform", "115"), 
                ("custbody_crowd_nom_comercial_proyecto", "125"), 
                ("department", "13"), 
                ("custbody_crowd_status_ullsa", "7"),
                //("subsidiary", "23")
            };
            
            lagunaReqFields.RemoveAll(x => opportunityCreateFields.Any(y => y.name == x.Item1));
        
            var fields = new List<Object>();
            //fields.Add(new { name = "entity", value = entityId });
            fields.Add(new { name = "tranid", value = conversation.Contact?.Phone });

            //Add everything from the netsuite mappings table
            if(opportunityCreateFields.Any())
                foreach (var field in opportunityCreateFields)
                {
                    fields.Add(new { name = field.name, value = field.value });
                }
            
            //Add the hardcoded fields (if not found in the mappings table)
            if(lagunaReqFields.Any())
                foreach (var field in lagunaReqFields)
                {
                    fields.Add(new { name = field.Item1, value = field.Item2 });
                }
            
            fields.Add(new { name = "memo", value = interestedProperty });
            fields.Add(new { name = "custbody_ci_proyectodeinteres", value = interestedProperty });
        
            try
            {
                // var searchResult =
                //     await netSuiteApi.RelayAsync(config, "create", new List<string> { "Opportunity" }, fields);
                await LagunaMakeEndpoint(fields);
            }
            catch (Exception e)
            {
                Logger.Error($"Error creating NetSuite Opportunity {e}");
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
            }
        }

        private async Task<string> GetLeadSource(NetSuiteConfig config, Conversation conversation)
        {

            var leadSources = await netSuiteApi.RelayAsync(config, "getList", new List<string>
            {
                "Lead",
            }, new List<object> { new { recordType = "Lead", netSuiteField = "leadsource" } });
            
            if(leadSources == null)
                throw new Exception("Unable to retrieve list of Lead Sources from NetSuite");
            
            dynamic leadSourceJson = JsonConvert.DeserializeObject(leadSources?.ToString() ?? throw new Exception("Unable to retrieve list of Lead Sources from NetSuite"));
            
            if(leadSourceJson == null)
                throw new Exception("Unable to retrieve list of Lead Sources from NetSuite");
            
            List<NetSuiteRelayItem> leadSourceList = JsonConvert.DeserializeObject<List<NetSuiteRelayItem>>(leadSourceJson.Lead.leadsource.ToString());
            var leadSourceType = GetLeadSourceType(conversation);
            var leadSource = leadSourceList.FirstOrDefault(x => string.Equals(x.Text, leadSourceType, StringComparison.OrdinalIgnoreCase))?.Value;
            
            Logger.Info("NetSuite Lead Source: " + leadSource);
            
            if(leadSourceType == "WhatsApp" && string.IsNullOrEmpty(leadSource))
            {
                leadSource = leadSourceList.FirstOrDefault(x => string.Equals(x.Text, "WhatsApp WhatsApp", StringComparison.OrdinalIgnoreCase))?.Value;
            }
            
            if(string.IsNullOrEmpty(leadSource))
                throw new Exception("Unable to find " + leadSource + " in lead source list from NetSuite" + leadSourceList);
            
            return leadSource;
        }

        private string GetLeadSourceType(Conversation conversation)
        {
            var referralData = conversation.Attributes.FirstOrDefault(x => x.Name == "facebook_referral")?.Value;
            if(referralData != null)
                return "Facebook";
            if(conversation.Source == ConversationSource.WhatsApp)
                return "WhatsApp";
            return "Web Chat";
        }
        
        private async Task<object> GetCustomerEntityStatus(NetSuiteConfig config, Conversation conversation)
        {

            var customerEntityStatuses = await netSuiteApi.RelayAsync(config, "getList", new List<string>
            {
                "Customer",
            }, new List<object> { new { recordType = "Customer", netSuiteField = "entitystatus" } });
            
            if(customerEntityStatuses == null)
                throw new Exception("Unable to retrieve list of Lead Sources from NetSuite");
            
            dynamic customerEntityStatusJson = JsonConvert.DeserializeObject(customerEntityStatuses?.ToString() ?? throw new Exception("Unable to retrieve list of Lead Sources from NetSuite"));
            
            if(customerEntityStatusJson == null)
                throw new Exception("Unable to retrieve list of Lead Sources from NetSuite");
            
            List<NetSuiteRelayItem> customerEntityStatusList = JsonConvert.DeserializeObject<List<NetSuiteRelayItem>>(customerEntityStatusJson.Customer.entitystatus.ToString());
            //var leadSourceType = GetLeadSourceType(conversation);
            var entityStatus = customerEntityStatusList.FirstOrDefault(x => x.Text == "CUSTOMER-Pending")?.Value;
            if (string.IsNullOrEmpty(entityStatus)) //If we cant find customer pending, just use the first one
            {
                entityStatus = customerEntityStatusList.FirstOrDefault()?.Value;
            }
            return entityStatus;
        }
        private class NetSuiteRelayItem
        {
            public string Value { get; set; }
            public string Text { get; set; }
        }
    }
}
