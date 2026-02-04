using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Controllers.CRMs;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Services.CRM.NetSuite
{
    public interface INetSuiteSearchService
    {
        string BuildOrWhereCondition(string metadata, List<string> searchFieldTypes, string searchText);
        string BuildAndWhereCondition(Dictionary<string, object> fields);
        List<string> GetNetSuiteSearchFields(NetSuiteConfig config, string recordType);
        Dictionary<string, List<string>> GetNetSuiteShowInSearchResults(NetSuiteConfig config, IEnumerable<string> searchRecordTypes);
        Dictionary<string, List<string>> GetNetSuiteShowOnSelectResults(NetSuiteConfig config, IEnumerable<string> searchRecordTypes);
        Task<NetSuiteConfig> GetNetSuiteConfigAsync(int selectedConfig, int siteId);
        List<NetSuiteMapping> GetNetSuiteMappings(string recordType, int siteId);
        Task<NetsuiteCreationViewModel> CreateNetsuiteCreationViewModelAsync(
            NetSuiteMapping result, NetSuiteConfig config, string entityId);
    }
    public class NetSuiteSearchService(INetSuiteApi netSuiteApi, MessagingContext context, INetSuiteUtils netSuiteUtils)
        : INetSuiteSearchService
    {
        public string BuildOrWhereCondition(string metadata, List<string> searchFieldTypes, string searchText)
        {
            if (string.IsNullOrWhiteSpace(metadata) || searchFieldTypes == null || searchFieldTypes.Count == 0 || string.IsNullOrWhiteSpace(searchText))
                return string.Empty;

            var conditions = searchFieldTypes
                .Where(field => metadata.Contains(field))
                .Select(field => $"{field} LIKE '%{searchText}%'");

            return conditions.Any() ? $"WHERE {string.Join(" OR ", conditions)}" : string.Empty;
        }

        
        public string BuildAndWhereCondition(Dictionary<string, object> fields)
        {
            if (fields == null || fields.Count == 0)
                return string.Empty;

            var conditions = fields
                .Select(field => $"{field.Key} = '{field.Value}'");

            return $"WHERE {string.Join(" AND ", conditions)}";
        }


        public List<string> GetNetSuiteSearchFields(NetSuiteConfig config, string recordType)
        {
            return context.NetSuiteMappings
                .Where(x => x.NetSuiteConfigId == config.Id && x.RecordType == recordType && x.UsedForSearching)
                .Select(x => x.NetSuiteField)
                .ToList();
        }

        public Dictionary<string, List<string>> GetNetSuiteShowInSearchResults(NetSuiteConfig config, IEnumerable<string> searchRecordTypes)
        {
            var result = new Dictionary<string, List<string>>();
            foreach (var type in searchRecordTypes)
            {
                var recordType = type == "Order" ? type : netSuiteUtils.GetMappedRecordType(type);
                var showResults = context.NetSuiteMappings
                    .Where(x => x.NetSuiteConfigId == config.Id && x.RecordType == recordType && x.ShowInSearch == true)
                    .Select(x => x.NetSuiteField)
                    .ToList();
                result.Add(recordType, showResults);
            }
            return result;
        }

        public Dictionary<string, List<string>> GetNetSuiteShowOnSelectResults(NetSuiteConfig config, IEnumerable<string> searchRecordTypes)
        {
            var result = new Dictionary<string, List<string>>();
            foreach (var type in searchRecordTypes)
            {
                var recordType = type == "Order" ? type : netSuiteUtils.GetMappedRecordType(type);
                var showResults = context.NetSuiteMappings
                    .Where(x => x.NetSuiteConfigId == config.Id && x.RecordType == recordType && x.ShowWhenSelected == true)
                    .Select(x => x.NetSuiteField)
                    .ToList();
                result.Add(recordType, showResults);
            }
            return result;
        }

        public async Task<NetSuiteConfig> GetNetSuiteConfigAsync(int selectedConfig, int siteId)
        {
            return await context.NetSuiteConfigs
                .Where(x => x.SiteId == siteId && x.Id == selectedConfig)
                .FirstOrDefaultAsync();
        }

        public List<NetSuiteMapping> GetNetSuiteMappings(string recordType, int siteId)
        {
            return context.NetSuiteMappings
                .Where(x => x.SiteId == siteId && x.RecordType == recordType && x.Create)
                .ToList();
        }

        public async Task<NetsuiteCreationViewModel> CreateNetsuiteCreationViewModelAsync(
            NetSuiteMapping result, NetSuiteConfig config, string entityId)
        {
            var creationModel = new NetsuiteCreationViewModel();

            if (string.Equals(result.Control, "List", StringComparison.OrdinalIgnoreCase))
            {
                var listItems = await netSuiteApi.RelayAsync(config, "getList", new List<string>
                {
                    result.RecordType
                }, new List<object> { new { recordType = result.RecordType, netSuiteField = result.NetSuiteField } });
                creationModel.ListItems = listItems;
            }

            if (string.IsNullOrEmpty(result.LinkedTo))
            {
                creationModel.NetSuiteField = result.NetSuiteField;
                creationModel.Value = result.DefaultValue;
                return creationModel;
            }

            var linkedTo = JsonConvert.DeserializeObject<NetsuiteLinkedToViewModel>(result.LinkedTo);
            switch (linkedTo?.Table)
            {
                case "Contacts":
                    var theContact = await context.Contacts.FirstOrDefaultAsync(x => x.Id.ToString() == entityId);
                    var theContactValues = DictionaryFromType(theContact);
                    creationModel.NetSuiteField = result.NetSuiteField;
                    creationModel.Value = theContactValues[linkedTo.Column];
                    return creationModel;
            }

            return creationModel;
        }

        private static Dictionary<string, string> DictionaryFromType(object atype)
        {
            if (atype == null) return new Dictionary<string, string>();
            var t = atype.GetType();
            var props = t.GetProperties();
            var dict = new Dictionary<string, string>();
            foreach (var prp in props)
            {
                var value = prp.GetValue(atype, new object[]{});
                dict.Add(prp.Name, value?.ToString());
            }
            return dict;
        }
    }
}
