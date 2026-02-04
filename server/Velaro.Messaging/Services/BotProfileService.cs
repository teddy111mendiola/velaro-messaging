using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Services
{
    public class BotProfileService(MessagingContext context, Lazy<ISiteService> siteService)
    {
        public async Task<BotProfile> GetRandomAsync(int siteId)
        {
            var botCount = await context.BotProfiles.CountAsync(x => x.SiteId == siteId);
            if (botCount > 0)
            {
                var randomIndex = new Random().Next(botCount);
                var bot = await context.BotProfiles
                    .Where(x => x.SiteId == siteId)
                    .Skip(randomIndex)
                    .FirstOrDefaultAsync();
                return bot;
            }

            //save a default profile
            var site = await siteService.Value.GetByIdAsync(siteId);
            var companyName = site.CompanyName;

            var newBot = new BotProfile()
            {
                Name = $"{companyName} Bot",
                SiteId = siteId
            };
            context.Add(newBot);
            await context.SaveChangesAsync();

            return newBot;
        }
        
        public async Task<BotProfile> UpsertAsync(BotProfile profile)
        {
            ArgumentNullException.ThrowIfNull(profile);
            
            if (profile.Id == 0)
            {
                await context.AddAsync(profile);
            }
            else
            {
                context.Update(profile);
            }

            try
            {
                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception("failed to upsert bot profile", e);
            }

            return profile;
        }
    }
}