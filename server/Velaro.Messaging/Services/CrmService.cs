using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services.CRM.NetSuite;

namespace Velaro.Messaging.Services
{
    public interface ICrmService
    {
        Task<List<CrmConfigDetail>> GetCrmsForTenant(int siteId);
        List<IntegrationLog> GetIntegrationLogsForTenant(int siteId, string IntegrationType);
    }

    public class CrmService(ReadOnlyMessagingContext context) : ICrmService
    {
        private readonly MessagingContext _context = context;
        private readonly INetSuiteService _netSuiteService = new NetSuiteService(context);

        public async Task<List<CrmConfigDetail>> GetCrmsForTenant(int siteId)
        {
            var crmList = new List<CrmConfigDetail>();
            var netSuiteList = await _netSuiteService.GetNetSuiteBasicConfig(siteId);
            crmList.AddRange(netSuiteList);
            return crmList;
        }
        
        public List<IntegrationLog> GetIntegrationLogsForTenant(int siteId, string integrationType)
        {
            var integrationLogs = _context.IntegrationLogs
                .Where(x => x.TenantId == siteId)
                .Where(x => x.Integration == integrationType)
                .ToList();
            return integrationLogs;
        }
    }
    
    public class CrmConfigDetail
    {
        public int Id { get; set; }
        public string DisplayName { get; set; }
        public string Type { get; set; }
    }

    public static class CrmType
    {
        public static string NetSuite { get; } = "NetSuite";
        public static string Salesforce { get; } = "Salesforce";
    }
    
    public class IntegrationLogDetail
    {
        public int Id { get; set; }
        public string Integration { get; set; }
        public string Message { get; set; }
        public string AdditionalInfo { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}