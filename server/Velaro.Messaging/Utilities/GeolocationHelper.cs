using System;
using System.Globalization;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Utilities
{
    /// <summary>
    /// Helper class for geolocation-related utilities
    /// </summary>
    public static class GeolocationHelper
    {
        /// <summary>
        /// Converts a country code (e.g., "US") to its English country name (e.g., "United States")
        /// </summary>
        /// <param name="countryCode">The ISO 3166-1 alpha-2 country code</param>
        /// <returns>The English name of the country, or an empty string if the code is invalid</returns>
        public static string GetCountryNameFromCode(string countryCode, string fallbackCountryName = null, ILoggingService logger = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(countryCode))
                {
                    logger?.Warn(string.Format("Country code is null/empty, using fallback: {0}", fallbackCountryName));
                    return fallbackCountryName ?? string.Empty;
                }

                var regionInfo = new RegionInfo(countryCode);
                return regionInfo.EnglishName;
            }
            catch (Exception ex)
            {
                logger?.Error($"Failed to convert country code '{countryCode}', using fallback: {fallbackCountryName}. Exception: {ex.Message}");
                return fallbackCountryName ?? string.Empty;
            }
        }
    }
}
