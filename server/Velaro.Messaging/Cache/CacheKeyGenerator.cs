using System;
using System.Text;

namespace Velaro.Messaging.Cache
{
    public class CacheKeyGenerator(string prefix)
    {
        public string Generate(string key, params object[] values)
        {
            if (values == null)
            {
                throw new ArgumentNullException(nameof(values));
            }

            var tail = new StringBuilder();

            foreach (var value in values)
            {
                tail.AppendFormat("_{0}", value);
            }

            return $"{prefix}_{key}{tail}";
        }
    }
}