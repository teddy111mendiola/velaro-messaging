using System;
using System.Runtime.Caching;

namespace Velaro.Messaging.Cache
{
    public class MemoryCache
    {
        private readonly ObjectCache _cache = System.Runtime.Caching.MemoryCache.Default;

        public bool Exists(string cacheKeyName)
        {
            return _cache.Contains(cacheKeyName);
        }

        public object Get(string cacheKeyName)
        {
            return _cache[cacheKeyName] is not CacheItem result ? null : result.Item;
        }

        public void Set(string key, object obj, bool removable = true, int seconds = 300,
            bool slideExpiration = false)
        {
            var policy = new CacheItemPolicy
            {
                Priority = removable ? CacheItemPriority.Default : CacheItemPriority.NotRemovable,
            };
            if (slideExpiration)
            {
                policy.SlidingExpiration = TimeSpan.FromSeconds(seconds);
            }
            else
            {
                policy.AbsoluteExpiration = DateTimeOffset.Now.AddSeconds(seconds);
            }

            _cache.Set(key, new CacheItem(obj), policy);
        }

        public void Remove(string cacheKeyName)
        {
            if (_cache.Contains(cacheKeyName))
            {
                _cache.Remove(cacheKeyName);
            }
        }

        //simple wrapper item to allow for caching nulls
        private class CacheItem(object item)
        {
            public object Item { get; set; } = item;
        }
    }
}