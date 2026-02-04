#nullable disable
using System;
using Microsoft.AspNetCore.WebUtilities;

namespace Velaro.Messaging.Utilities;

    public static class UrlBuilder
    {
        public static string Build(string baseUrl, string path)
        {
            var baseUri = new Uri(baseUrl);
            return new Uri(baseUri, path).ToString();
        }

        public static string WithParam(this string url, string key, object value)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));
            return QueryHelpers.AddQueryString(url, key, value.ToString());
        }

        public static string WithOptionalParam(this string url, string key, object value)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString())) return url;
            return QueryHelpers.AddQueryString(url, key, value.ToString());
        }
    }
