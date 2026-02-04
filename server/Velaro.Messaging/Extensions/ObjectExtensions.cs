#nullable disable

using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using StackExchange.Redis;

namespace Velaro.Messaging.Extensions
{
    public static class ObjectExtensions
    {
        public static string ToJson(this object obj)
        {
            return JsonConvert.SerializeObject(obj);
        }

        public static T FromHashEntry<T>(this HashEntry hashEntry)
        {
            return FromJson<T>(hashEntry.Value.ToString());
        }

        public static T FromRedisValue<T>(this RedisValue value)
        {
            return FromJson<T>(value.ToString());
        }

        private static T FromJson<T>(string value)
        {
            return JsonConvert.DeserializeObject<T>(value);
        }

        public static T As<T>(this object obj)
        {
            var settings = new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };

            return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(obj, settings), settings);
        }
    }
}