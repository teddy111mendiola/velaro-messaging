using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Cache
{
    public class AppCache(MemoryCache memoryCache, RedisCache redisCache)
    {
        private readonly ILoggingService _logger = new LoggingService<RedisCache>();

        public async Task<CacheResponse<T>> GetAsync<T>(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return new CacheResponse<T>(default, false);
            }

            if (!memoryCache.Exists(key))
            {
                return await redisCache.GetAsync<T>(key);
            }

            try
            {
                var localValue = (T)memoryCache.Get(key);
                return new CacheResponse<T>(localValue, true);
            }
            catch (Exception ex)
            {
                _logger.Exception(ex);
            }

            return await redisCache.GetAsync<T>(key);
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? memoryExpiry = null, TimeSpan? redisExpiry = null)
        {
            if (value == null)
            {
                return;
            }

            await redisCache.InvalidateAsync(key);

            memoryExpiry ??= TimeSpan.FromMinutes(20);
            var memoryExpiryInSeconds = (int)memoryExpiry.Value.TotalSeconds;
            memoryCache.Set(key, value, seconds: memoryExpiryInSeconds);

            redisExpiry ??= TimeSpan.FromMinutes(20);
            await redisCache.SetAsync(key, value, redisExpiry.Value);
        }

        public async Task InvalidateAsync(string key)
        {
            await InvalidateAsync([key]);
        }

        public async Task InvalidateAsync(List<string> keys)
        {
            if (keys == null)
            {
                throw new ArgumentNullException(nameof(keys));
            }

            foreach (var key in keys)
            {
                memoryCache.Remove(key);
            }

            await redisCache.InvalidateAsync(keys);
        }
    }

    public class CacheResponse<T>(T item, bool found)
    {
        public bool Found { get; set; } = found;
        public T Item { get; set; } = item;
    }
}