using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Cache;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services
{
    public class RuleService(MessagingContext context, AppCache cache)
    {
        private static readonly ILoggingService Logger = new LoggingService<BotProfileService>();
        private readonly CacheKeyGenerator _generator = new("WorkflowRules");

        public async Task<Rule> AddAsync(Rule rule)
        {
            if (rule == null)
            {
                throw new ArgumentNullException(nameof(rule));
            }

            try
            {
                await context.AddAsync(rule);
                await context.SaveChangesAsync();
                await cache.InvalidateAsync(BySiteKey(rule.SiteId));

                return rule;
            }
            catch (Exception e)
            {
                Logger.Exception(new Exception("Failed to add new workflow rule", e));
                throw;
            }
        }

        public async Task UpdateAsync(Rule update)
        {
            if (update == null)
            {
                throw new ArgumentNullException(nameof(update));
            }

            try
            {
                var existing = await context.WorkflowRules
                    .Where(x => x.Id == update.Id)
                    .FirstOrDefaultAsync();

                if (existing == null)
                {
                    throw new Exception($"Workflow rule with id {update.Id} not found");
                }

                context.Entry(existing).State = EntityState.Modified;
                context.Entry(existing).CurrentValues.SetValues(update);
                await context.SaveChangesAsync();
                await cache.InvalidateAsync(BySiteKey(update.SiteId));
            }
            catch (Exception e)
            {
                Logger.Exception(new Exception("Failed to update workflow rule", e));
                throw;
            }
        }

        public async Task DeleteAsync(int siteId, int id)
        {
            try
            {
                var rule = await context.WorkflowRules.FirstOrDefaultAsync(x => x.Id == id);
                if (rule != null)
                {
                    context.WorkflowRules.Remove(rule);
                    await context.SaveChangesAsync();
                }

                await cache.InvalidateAsync(BySiteKey(siteId));
            }
            catch (Exception e)
            {
                throw new Exception("Failed to delete workflow rule", e);
            }
        }

        public async Task<List<Rule>> GetForSiteAsync(int siteId)
        {
            var key = BySiteKey(siteId);
            var cacheResult = await cache.GetAsync<List<Rule>>(key);
            if (cacheResult.Found)
            {
                return cacheResult.Item;
            }

            var rules = await context.WorkflowRules
                .Where(x => x.SiteId == siteId).ToListAsync();

            await cache.SetAsync(key, rules, TimeSpan.FromDays(1), TimeSpan.FromDays(1));

            return rules;
        }

        public async Task<List<Rule>> GetForTriggerAsync(int siteId, string trigger)
        {
            var siteRules = await GetForSiteAsync(siteId);
            return siteRules
                .Where(x => x.Trigger == trigger)
                .OrderBy(x => x.Priority)
                .ToList();
        }

        private string BySiteKey(int siteId)
        {
            return _generator.Generate("BySite", siteId);
        }
    }
}