using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.v10Config;

namespace Velaro.Messaging.Services;

public interface ISiteService
{
    Task<Site> GetByIdAsync(int siteId);
}

public class SiteService(ConfigContext context): ISiteService
{
    public async Task<Site> GetByIdAsync(int siteId)
    {
        try
        {
            return await context.Sites.SingleOrDefaultAsync(x => x.SiteId == siteId);
        }
        catch (Exception e)
        {
            throw new Exception("failed to get site by id", e);
        }
    }
}