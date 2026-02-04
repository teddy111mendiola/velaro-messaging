using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services.CRM.NetSuite;

namespace Velaro.Messaging.Controllers.CRMs
{
    public class NetSuiteSearchController(
        INetSuiteApi netSuiteApi,
        MessagingContext context,
        INetSuiteSearchService netSuiteSearchService,
        INetSuiteUtils netSuiteUtils, 
        INetSuiteWorkflowService netSuiteWorkflowService)
        : ClientControllerBase
    {
        private MessagingContext _context = context;

        [HttpPost("NetSuite/Search")]
        public async Task<IActionResult> SearchAsync([FromBody] NetsuiteSearchViewModel search)
        {
            var config = await netSuiteSearchService.GetNetSuiteConfigAsync(search.SelectedConfig, SiteId);

            var searchFieldType = (search.SearchFieldType == null || !search.SearchFieldType.Any())
                      ? new List<string> { "email" }
                      : search.SearchFieldType;
            var searchResults = new Dictionary<string, object>();
            dynamic json;
            string query;
            foreach (var type in search.SearchRecordType)
            {
                var recordType = netSuiteUtils.GetMappedRecordType(type);
                var metadata = await netSuiteApi.RelayAsync(config, "fields", new List<string> { recordType }, null);
                var whereCondition = netSuiteSearchService.BuildOrWhereCondition(JsonConvert.SerializeObject(metadata), searchFieldType, search.SearchText);
                var searchFields = netSuiteUtils.GetAllUsedForSearchFields(config, recordType);
                var fieldsString = string.Join(", ", searchFields);

                if (recordType.ToLower() == "salesorder")
                {
                    query = $"SELECT {fieldsString} FROM transaction {whereCondition} AND recordtype = '{recordType}'";
                    recordType = "Order";
                }
                else if (recordType.ToLower() == "lead" || recordType.ToLower() == "prospect")
                {
                    query = $"SELECT {fieldsString} FROM customer {whereCondition} AND searchstage = '{recordType}'";
                }
                else
                {
                    query = $"SELECT {fieldsString} FROM {recordType} {whereCondition}";
                }

                json = await netSuiteApi.ExecuteQueryAsync<object>(config, query);
                searchResults.Add(recordType, json.items);
            }

            return Ok(searchResults);
        }

        [HttpPost("NetSuite/AutoSearch")]
        public async Task<IActionResult> AutoSearchAsync([FromBody] dynamic search)
        {
            int selectedConfig = search.selectedConfig ?? 0;
            string searchRecordTypes = Convert.ToString(search.searchRecordType) ?? "";
            var config = await netSuiteSearchService.GetNetSuiteConfigAsync(selectedConfig, SiteId);

            var searchResults = new Dictionary<string, object>();
            dynamic json;
            var contact = search.contact;
            var objData = new Dictionary<string, object>();

            if (contact is JObject contactObj)
            {
                foreach (var prop in contactObj.Properties())
                {
                    objData[prop.Name.ToLower()] = prop.Value?.ToString();
                }
            }

            var searchFields = new List<string>();

            var recordTypes = searchRecordTypes.Split(',')
                                               .Select(recordType => recordType.Trim())
                                               .ToList();

            foreach (var recordType in recordTypes)
            {
                var mappedRecordType = netSuiteUtils.GetMappedRecordType(recordType);

                if (recordType == "Account")
                {
                    searchFields = new List<string> { "fullname", "acctnumber" };
                }
                else

                {
                    searchFields = (List<string>)netSuiteSearchService.GetNetSuiteSearchFields(config, mappedRecordType);
                }

                searchFields = searchFields.Union(searchFields).ToList();

                var conditions = new List<string>();

                foreach (var field in searchFields)
                {
                    var mappedField = (field == "firstname" || field == "fullname") ? "name" : field;

                    if (objData.TryGetValue(mappedField.ToLower(), out object value) && value != null)
                    {
                        var safeValue = value.ToString().Replace("'", "''");

                        if (mappedField.ToLower() == "name")
                        {
                            if (recordType == "Account")
                                conditions.Add($"fullname like '%{safeValue}%'");
                            else
                                conditions.Add($"firstname like '%{safeValue}%' or lastname like '%{safeValue}%'");
                        }
                        else
                        {
                            conditions.Add($"{mappedField} like '%{safeValue}%'");
                        }
                    }
                }

                var whereCondition = conditions.Any() ? "WHERE " + string.Join(" AND ", conditions) : string.Empty;

                if (string.IsNullOrEmpty(whereCondition)) continue;

                string query = $"SELECT * FROM {mappedRecordType} {whereCondition}";

                json = await netSuiteApi.ExecuteQueryAsync<object>(config, query);
                searchResults.Add(mappedRecordType, json.items);
            }

            return Ok(searchResults);
        }

        [HttpPost("NetSuite/Search/Fields/{id}")]
        public async Task<IActionResult> GetSearchFieldsAsync([FromBody] NetsuiteSearchViewModel search, int id)
        {
            var config = await netSuiteSearchService.GetNetSuiteConfigAsync(search.SelectedConfig, SiteId);

            var searchFields = new List<string>();
            foreach (var type in search.SearchRecordType)
            {
                var recordType = type == "Order" ? type : netSuiteUtils.GetMappedRecordType(type);
                var searchField = netSuiteSearchService.GetNetSuiteSearchFields(config, recordType);
                searchFields = searchFields.Union(searchField).ToList();
            }

            return Ok(searchFields);
        }

        [HttpPost("NetSuite/Search/ShowInSearch")]
        public async Task<IActionResult> GetShowInSearch([FromBody] NetsuiteSearchViewModel search)
        {
            var config = await netSuiteSearchService.GetNetSuiteConfigAsync(search.SelectedConfig, SiteId);

            var searchResults = netSuiteSearchService.GetNetSuiteShowInSearchResults(config, search.SearchRecordType);
            return Ok(searchResults);
        }

        [HttpPost("NetSuite/Search/ShowOnSelect")]
        public async Task<IActionResult> GetShowOnSelect([FromBody] NetsuiteSearchViewModel search)
        {
            var config = await netSuiteSearchService.GetNetSuiteConfigAsync(search.SelectedConfig, SiteId);

            var searchResults = netSuiteSearchService.GetNetSuiteShowOnSelectResults(config, search.SearchRecordType);
            return Ok(searchResults);
        }

        [HttpPost("NetSuite/Search/ShowOnCreate")]
        public async Task<IActionResult> GetShowOnCreate([FromBody] NetsuiteSearchViewModel search)
        {
            var config = await netSuiteSearchService.GetNetSuiteConfigAsync(search.SelectedConfig, SiteId);
            if (config == null)
            {
                throw new Exception("NetSuite config missing");
            }

            var searchResults = new List<NetsuiteCreationViewModel>();
            foreach (var type in search.SearchRecordType)
            {
                var recordType = type == "Order" ? type : netSuiteUtils.GetMappedRecordType(type);
                var showInSearch = netSuiteSearchService.GetNetSuiteMappings(recordType, SiteId);
                        
                foreach (var result in showInSearch)
                {
                    var creationModel = await netSuiteSearchService.CreateNetsuiteCreationViewModelAsync(result, config, search.EntityId);
                    searchResults.Add(creationModel);
                }
            }

            return Ok(searchResults);
        }

        
        [HttpGet("Netsuite/Search/GetCreateFields/{recordType}/{configId}")]
        public async Task<IActionResult> GetCreateFieldsByRecordTypeAsync(string recordType, int configId)
        {
            var config = await context.NetSuiteConfigs
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == configId)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                throw new Exception("NetSuite config missing");
            }

            var createFields = context.NetSuiteMappings
                .Where(x => x.NetSuiteConfigId == config.Id)
                .Where(x => x.RecordType == recordType)
                .Where(x => x.Create)
                .Where(x => x.DefaultValue != null)
                .Select(x => new { name = x.NetSuiteField, value = x.DefaultValue })
                .ToList();

            return Ok(createFields);
        }

    }
    public class NetsuiteSearchViewModel
    {
        public int SelectedConfig { get; set; }
        public string SearchText { get; set; }
        public List<string> SearchRecordType { get; set; }
        public List<string> SearchFieldType { get; set; }
        public string EntityId { get; set; }
        public string JobId { get; set; }
    }
    
    public class NetsuiteCreationViewModel
    {
        public string NetSuiteField { get; set; }
        public string Value{ get; set; }
        public dynamic ListItems { get; set; }
    }
    
    public class NetsuiteLinkedToViewModel
    {
        public string Table { get; set; }
        public string Column{ get; set; }
    }
}
