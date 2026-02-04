using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StackExchange.Redis;
using Velaro.Messaging.Extensions;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Cache
{
    public class RedisCache
    {
        private readonly RedisChannel _invalidationChannel = new("Invalidate", RedisChannel.PatternMode.Literal);

        private readonly string _serverKey = Guid.NewGuid().ToString();
        private readonly ISubscriber _subscriber;
        private readonly IConnectionMultiplexer _connection;
        private readonly MemoryCache _memoryCache;
        private readonly ILoggingService _logger = new LoggingService<RedisCache>();

        public RedisCache(IConnectionMultiplexer connection, MemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
            _connection = connection;
            _subscriber = _connection.GetSubscriber();
            _subscriber.Subscribe(_invalidationChannel, InvalidateMemoryCache, CommandFlags.FireAndForget);
        }

        public async Task<bool> ExistsAsync(string key)
        {
            if (_connection == null)
            {
                return false;
            }

            try
            {
                return await _connection.GetDatabase().KeyExistsAsync(key);
            }
            catch (Exception ex)
            {
                _logger.Exception(ex);
            }

            return false;
        }

        public async Task<CacheResponse<T>> GetAsync<T>(string key)
        {
            if (_connection == null)
            {
                return new CacheResponse<T>(default, false);
            }

            try
            {
                var entry = await _connection.GetDatabase().StringGetAsync(key);
                if (!entry.HasValue || string.IsNullOrWhiteSpace(entry.ToString()))
                {
                    return new CacheResponse<T>(default, false);
                }

                try
                {
                    var item = entry.FromRedisValue<T>();
                    return new CacheResponse<T>(item, true);
                }
                catch (Exception)
                {
                    // if the type changed between deployments then deserializing the object will throw an error
                    // in that scenario just clear the key, the resulting read from the db will reset the value
                    await _connection.GetDatabase().KeyExpireAsync(key, DateTime.UtcNow);
                }
            }
            catch (Exception ex)
            {
                _logger.Exception(ex);
            }

            return new CacheResponse<T>(default(T), false);
        }

        public async Task SetAsync(string key, object cacheItem, TimeSpan? when)
        {
            if (_connection == null)
            {
                return;
            }

            try
            {
                await _connection.GetDatabase().StringSetAsync(key, cacheItem.ToJson(), when);
            }
            catch (Exception ex)
            {
                // don't rethrow here, we don't want a redis outage to cause insert/updates to fail in the app
                var data = new Dictionary<object, object>
                {
                    { "key", key },
                    { "when", when },
                };
                _logger.Exception(ex, data);
            }
        }

        public async Task InvalidateAsync(string key)
        {
            await InvalidateAsync([key]);
        }

        public async Task InvalidateAsync(List<string> keys)
        {
            if (keys == null)
            {
                return;
            }

            if (_connection == null)
            {
                return;
            }

            try
            {
                var batch = _connection.GetDatabase().CreateBatch();

                foreach (var key in keys)
                {
                    await batch.KeyDeleteAsync(key, CommandFlags.FireAndForget);
                }

                batch.Execute();
                await _subscriber.PublishAsync(_invalidationChannel,
                    new InvalidationMessage(_serverKey, keys).ToJson());
            }
            catch (Exception ex)
            {
                _logger.Exception(ex);
            }
        }

        private void InvalidateMemoryCache(RedisChannel channel, RedisValue message)
        {
            var invalidationMessage = message.FromRedisValue<InvalidationMessage>();
            // bail out if from this server
            if (invalidationMessage.ServerKey == _serverKey)
            {
                return;
            }

            foreach (var key in invalidationMessage.Keys)
            {
                _memoryCache.Remove(key);
            }
        }
    }

    public class InvalidationMessage(string serverKey, List<string> keys)
    {
        public List<string> Keys { get; private set; } = keys;
        public string ServerKey { get; private set; } = serverKey;
    }
}