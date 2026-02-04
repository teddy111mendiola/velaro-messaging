using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Services
{
    public class DataDisclosureOptOutService(MessagingContext context)
    {
        public async Task<DataDisclosureOptOut> GetAsync(int siteId)
        {
            var dataDisclosureOptOut = await context.DataDisclosureOptOuts
                .Where(x => x.SiteId == siteId)
                .OrderByDescending(x => x.Date)
                .FirstOrDefaultAsync();
            return dataDisclosureOptOut;
        }

        public async Task AddAsync(DataDisclosureOptOut dataDisclosureOptOut)
        {
            await context.DataDisclosureOptOuts.AddAsync(dataDisclosureOptOut);
            await context.SaveChangesAsync();
        }
    }
}