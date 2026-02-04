using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Services.CRM.NetSuite
{
    public interface INetSuiteService
    {
        Task<List<CrmConfigDetail>> GetNetSuiteBasicConfig(int siteId);
    }

    public class NetSuiteService(ReadOnlyMessagingContext context) : INetSuiteService
    {
        private readonly MessagingContext _context = context;

        public async Task<List<CrmConfigDetail>> GetNetSuiteBasicConfig(int siteId)
        {
            var netSuiteConfigs = await _context.NetSuiteConfigs
                .Where(x => x.SiteId == siteId)
                .Select(x => new CrmConfigDetail
                {
                    Id = x.Id,
                    DisplayName = x.DisplayName,
                    Type = CrmType.NetSuite
                })
                .ToListAsync();
            
            return netSuiteConfigs;
        }
    }

    
}