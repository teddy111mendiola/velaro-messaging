using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services
{
    public interface ISiteSettingsService
    {
        public Task<SiteSettings> GetAsync(int siteId);
        public Task<SiteSettings> UpdateAsync(SiteSettingsViewModel viewModel);
        public Task<DateTime> ConvertToSiteTime(int siteId, DateTime utcTime);
    }

    public class SiteSettingsService(MessagingContext context) : ISiteSettingsService
    {
        private static readonly ILoggingService Logger = new LoggingService<SiteSettingsService>();

        public async Task<SiteSettings> GetAsync(int siteId)
        {
            var siteSettings = await context.SiteSettings.FirstOrDefaultAsync(x => x.SiteId == siteId);
            if (siteSettings != null)
            {
                return siteSettings;
            }

            siteSettings = new SiteSettings
            {
                SiteId = siteId
            };
            await AddAsync(siteSettings);
            await context.SaveChangesAsync();

            return siteSettings;
        }

        public async Task<SiteSettings> UpdateAsync(SiteSettingsViewModel viewModel)
        {
            var siteSettings = await context.SiteSettings.FirstOrDefaultAsync(x => x.SiteId == viewModel.SiteId);
            if (siteSettings == null)
            {
                siteSettings = new SiteSettings
                {
                    SiteId = viewModel.SiteId
                };
                await AddAsync(siteSettings);
            }

            siteSettings.Timezone = viewModel.Timezone;
            siteSettings.BlockPersonalEmails = viewModel.BlockPersonalEmails;
            siteSettings.EnableContactSentimentAgents = viewModel.EnableContactSentimentAgents;
            siteSettings.EnableContactSentimentBots = viewModel.EnableContactSentimentBots;
            await context.SaveChangesAsync();

            return siteSettings;
        }

        //apparently there's no built in way to do identity insert in EF Core, so we have to do it manually
        private async Task AddAsync(SiteSettings siteSettings)
        {
            var strategy = context.Database.CreateExecutionStrategy();

            await strategy.Execute(
                async () =>
                {
                    await using var transaction = await context.Database.BeginTransactionAsync();
                    await context.Database.ExecuteSqlAsync(
                        FormattableStringFactory.Create("SET IDENTITY_INSERT SiteSettings ON;"));
                    await context.SiteSettings.AddAsync(siteSettings);
                    await context.SaveChangesAsync();
                    await context.Database.ExecuteSqlAsync(
                        FormattableStringFactory.Create("SET IDENTITY_INSERT SiteSettings OFF;"));
                    await transaction.CommitAsync();
                });
            
            context.SiteSettings.Add(siteSettings);
            await context.SaveChangesAsync();
            
        }
        

        //convert date to site timezone
        public async Task<DateTime> ConvertToSiteTime(int siteId, DateTime utcTime)
        {
            var settings = await GetAsync(siteId);
            return TimeZoneInfo.ConvertTimeFromUtc(utcTime,
                TimeZoneInfo.FindSystemTimeZoneById(settings.TimezoneOrDefault));
        }
    }

    public class SiteSettingsViewModel
    {
        public int SiteId { get; set; }
        public string Timezone { get; set; }
        public bool DataDisclosureOptOut { get; set; }
        public bool BlockPersonalEmails { get; set; }
        public bool EnableContactSentimentAgents { get; set; }
        public bool EnableContactSentimentBots { get; set; }

        public SiteSettingsViewModel()
        {
        }

        public SiteSettingsViewModel(SiteSettings siteSettings, bool dataDisclosureOptOut)
        {
            SiteId = siteSettings.SiteId;
            Timezone = siteSettings.Timezone;
            DataDisclosureOptOut = dataDisclosureOptOut;
            BlockPersonalEmails = siteSettings.BlockPersonalEmails;
            EnableContactSentimentAgents = siteSettings.EnableContactSentimentAgents;
            EnableContactSentimentBots = siteSettings.EnableContactSentimentBots;
        }
    }
}