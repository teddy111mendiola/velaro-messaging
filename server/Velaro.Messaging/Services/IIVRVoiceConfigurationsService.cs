using System;
using Microsoft.Extensions.Caching.Memory;
using Velaro.Messaging.Data.Context;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services
{
    public interface IIVRVoiceConfigurationsService
    {
        void ClearCache(int? siteId = null);
    }

    public class IVRVoiceConfigurationsService : IIVRVoiceConfigurationsService
    {

        private readonly IMemoryCache _cache;
        private static readonly ILoggingService Logger = new LoggingService<IVRVoiceConfigurationsService>();

        public IVRVoiceConfigurationsService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public void ClearCache(int? siteId = null)
        {
            if (siteId.HasValue)
            {
                _cache.Remove($"ivrVoiceConfiguration_rules_{siteId}");
                Logger.Info($"Cleared ivrVoiceConfiguration cache for siteId={siteId}");
            }
            else
            {
                _cache.Remove("ivrVoiceConfiguration_rules_global");
                Logger.Info("Cleared global ivrVoiceConfiguration cache");
            }
        }
    }
}
