using MaxMind.GeoIP2;
using MaxMind.GeoIP2.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Velaro.Messaging.Services
{
    public interface IGeoLocationService
    {
        Task<string> GetCountryCodeAsync(string ipAddress);
        Task<GeoLocationCityResponse> GetCityAsync(string ipAddress);
    }

    public class GeoLocationService : IGeoLocationService, IDisposable
    {
        private readonly string _databasePath;
        private readonly string _databasePathCity;
        //### DISABLED ISP DB FOR NOW
        //private readonly string _databasePathISP;
        private readonly ILogger<GeoLocationService> _logger;
        private readonly HttpClient _httpClient;
        private DatabaseReader _reader;
        private DatabaseReader _readerCity;
        //### DISABLED ISP DB FOR NOW
        //private DatabaseReader _readerISP;

        public GeoLocationService(
            IConfiguration configuration,
            ILogger<GeoLocationService> logger,
            HttpClient httpClient)
        {
            // Ensure logger is available for diagnostic messages used during initialization
            _logger = logger;

            _databasePath = configuration["GeoIP:DatabasePath"]
                ?? GetDatabaseStreamFromFileSystem("GeoIP2-City.mmdb");

            _databasePathCity = configuration["GeoIP:DatabasePathCity"]
                ?? GetDatabaseStreamFromFileSystem("GeoIP2-City.mmdb");

            //### DISABLED ISP DB FOR NOW
            // _databasePathISP = configuration["GeoIP:DatabasePathISP"]
            //     ?? GetDatabaseStreamFromFileSystem("GeoIP2-ISP.mmdb");

            _httpClient = httpClient;
            _httpClient.Timeout = TimeSpan.FromSeconds(2);

            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                if (File.Exists(_databasePath))
                {
                    _reader = new DatabaseReader(_databasePath);
                    _logger.LogInformation("MaxMind GeoIP2 database loaded from {Path}", _databasePath);
                }
                else
                {
                    _logger.LogWarning("MaxMind database not found at {Path}. Will use HTTP API fallback.", _databasePath);
                }

                if (File.Exists(_databasePathCity))
                {
                    _readerCity = new DatabaseReader(_databasePathCity);
                    _logger.LogInformation("MaxMind GeoIP2 database loaded from {Path}", _databasePathCity);
                }
                else
                {
                    _logger.LogWarning("MaxMind database not found at {Path}. Will use HTTP API fallback.", _databasePathCity);
                }

                //### DISABLED ISP DB FOR NOW
                // if (File.Exists(_databasePathISP))
                // {
                //     _readerISP = new DatabaseReader(_databasePathISP);
                //     _logger.LogInformation("MaxMind GeoIP2 database loaded from {Path}", _databasePathISP);
                // }
                // else
                // {
                //     _logger.LogWarning("MaxMind database not found at {Path}. Will use HTTP API fallback.", _databasePathISP);
                // }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize MaxMind database. Will use HTTP API fallback.");
            }
        }

        public async Task<string> GetCountryCodeAsync(string ipAddress)
        {
            // Handle localhost/invalid/private IPs
            if (string.IsNullOrEmpty(ipAddress) ||
                ipAddress == "::1" ||
                ipAddress == "127.0.0.1" ||
                ipAddress.StartsWith("192.168.") ||
                ipAddress.StartsWith("10.") ||
                ipAddress.StartsWith("172.16."))
            {
                _logger.LogDebug("Skipping geo lookup for local/private IP: {IP}", ipAddress);
                return null;
            }

            // Try MaxMind first (primary method)
            var countryCode = await GetCountryCodeFromMaxMindAsync(ipAddress);
            if (countryCode != null)
            {
                return countryCode;
            }

            // Try MaxMind first (primary method)
            var cityResponse = await GetCityFromMaxMindAsync(ipAddress);
            if (cityResponse != null)
            {

            }

            // Fallback to HTTP API
            _logger.LogWarning("MaxMind lookup failed for {IP}, trying HTTP API fallback", ipAddress);
            countryCode = await GetCountryCodeFromHttpApiAsync(ipAddress);
            return countryCode;
        }
        public async Task<GeoLocationCityResponse> GetCityAsync(string ipAddress)
        {
            _logger.LogInformation("GetCityAsync called for IP: {IP}", ipAddress);

            // Handle localhost/invalid/private IPs
            if (string.IsNullOrEmpty(ipAddress) ||
                ipAddress == "::1" ||
                ipAddress == "127.0.0.1" ||
                ipAddress.StartsWith("192.168.") ||
                ipAddress.StartsWith("10.") ||
                ipAddress.StartsWith("172.16."))
            {
                _logger.LogDebug("Skipping geo lookup for local/private IP: {IP}", ipAddress);
                return null;
            }

            // Try MaxMind city first (primary method)
            _logger.LogInformation("Attempting MaxMind city lookup for IP: {IP}", ipAddress);
            var cityResponse = await GetCityFromMaxMindAsync(ipAddress);
            if (cityResponse != null)
            {
                _logger.LogInformation("MaxMind city lookup SUCCESS - IP: {IP}, CountryCode: {Code}, CountryName: {Name}",
                    ipAddress, cityResponse.CountryCode, cityResponse.CountryName);
                return cityResponse;
            }

            _logger.LogWarning("MaxMind city lookup FAILED for IP: {IP}, trying country-only fallback", ipAddress);

            // If city-level lookup failed, try country-level lookup from MaxMind as a partial fallback
            var countryCode = await GetCountryCodeFromMaxMindAsync(ipAddress);
            if (!string.IsNullOrEmpty(countryCode))
            {
                _logger.LogInformation("MaxMind country lookup SUCCESS - IP: {IP}, CountryCode: {Code}", ipAddress, countryCode);

                var countryName = GetCountryNameFromCode(countryCode);
                _logger.LogInformation("GetCountryNameFromCode returned: '{Name}' for code: '{Code}'", countryName, countryCode);

                var response = new GeoLocationCityResponse
                {
                    CountryCode = countryCode,
                    CountryName = GetCountryNameFromCode(countryCode)
                };
                _logger.LogInformation("Returning GeoLocationCityResponse - CountryCode: {Code}, CountryName: {Name}",
                    response.CountryCode, response.CountryName);
                return response;
            }

            // Try HTTP JSON-based city lookup (ipapi.co -> ipinfo.io)
            var httpCity = await GetCityFromHttpApiAsync(ipAddress);
            if (httpCity != null)
            {
                return httpCity;
            }

            // Fallback to HTTP country-code only lookup
            _logger.LogWarning("MaxMind and HTTP city lookups failed for {IP}, trying HTTP country-code fallback", ipAddress);
            countryCode = await GetCountryCodeFromHttpApiAsync(ipAddress);
            if (!string.IsNullOrEmpty(countryCode))
            {
                var countryName = GetCountryNameFromCode(countryCode);
                _logger.LogInformation("HTTP country lookup SUCCESS - IP: {IP}, CountryCode: {Code}, CountryName: {Name}",
                    ipAddress, countryCode, countryName);

                var response = new GeoLocationCityResponse
                {
                    CountryCode = countryCode,
                    CountryName = GetCountryNameFromCode(countryCode)
                };
                return response;
            }

            // All methods failed
            return null;
        }

        //### DISABLED ISP DB FOR NOW
        // public async Task<GeoLocationISPResponse> GetISPAsync(string ipAddress)
        // {
        //     // Handle localhost/invalid/private IPs
        //     if (string.IsNullOrEmpty(ipAddress) ||
        //         ipAddress == "::1" ||
        //         ipAddress == "127.0.0.1" ||
        //         ipAddress.StartsWith("192.168.") ||
        //         ipAddress.StartsWith("10.") ||
        //         ipAddress.StartsWith("172.16."))
        //     {
        //         _logger.LogDebug("Skipping geo lookup for local/private IP: {IP}", ipAddress);
        //         return null;
        //     }


        //     // Try MaxMind first (primary method)
        //     var response = await GetISPFromMaxMindAsync(ipAddress);
        //     if (response != null)
        //     {
        //         return response;
        //     }

        //     // Fallback to HTTP API
        //     //_logger.LogWarning("MaxMind lookup failed for {IP}, trying HTTP API fallback", ipAddress);
        //     //countryCode = await GetCountryCodeFromHttpApiAsync(ipAddress);
        //     return response;
        // }
        private async Task<string> GetCountryCodeFromMaxMindAsync(string ipAddress)
        {
            if (_reader == null)
            {
                return null; // Database not available
            }

            try
            {
                if (!IPAddress.TryParse(ipAddress, out var parsedIp))
                {
                    _logger.LogWarning("Invalid IP address format: {IP}", ipAddress);
                    return null;
                }

                // Run synchronous MaxMind lookup in Task to avoid blocking
                var response = await Task.Run(() => _reader.Country(parsedIp));
                var countryCode = response.Country.IsoCode;

                _logger.LogInformation("MaxMind lookup success: {IP} → {Country}", ipAddress, countryCode);
                return countryCode;
            }
            catch (AddressNotFoundException)
            {
                _logger.LogWarning("MaxMind: IP not found in database: {IP}", ipAddress);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "MaxMind lookup error for IP: {IP}", ipAddress);
                return null;
            }
        }

        private async Task<GeoLocationCityResponse> GetCityFromMaxMindAsync(string ipAddress)
        {
            if (_readerCity == null)
            {
                return null; // Database not available
            }

            try
            {
                if (!IPAddress.TryParse(ipAddress, out var parsedIp))
                {
                    _logger.LogWarning("Invalid IP address format: {IP}", ipAddress);
                    return null;
                }

                var response = await Task.Run(() => _readerCity.City(parsedIp));

                _logger.LogInformation("MaxMind lookup success: {IP} → {Country}", ipAddress, response.Country.IsoCode);

                return new GeoLocationCityResponse
                {
                    CountryName = response.Country.Name,
                    CountryCode = response.Country.IsoCode,
                    //Location = response.Location.MetroCode, // MetroCode is US-only; consider using another field if needed
                    PostalCode = response.Postal.Code,
                    CityName = response.City.Name,
                    Region = response.MostSpecificSubdivision.IsoCode,
                    Latitude = response.Location.Latitude,
                    Longitude = response.Location.Longitude
                };

            }
            catch (AddressNotFoundException)
            {
                _logger.LogWarning("MaxMind: IP not found in database: {IP}", ipAddress);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "MaxMind lookup error for IP: {IP}", ipAddress);
                return null;
            }
        }

        //### DISABLED ISP DB FOR NOW
        // private async Task<GeoLocationISPResponse> GetISPFromMaxMindAsync(string ipAddress)
        // {
        //     if (_readerISP == null)
        //     {
        //         return null; // Database not available
        //     }

        //     try
        //     {
        //         if (!IPAddress.TryParse(ipAddress, out var parsedIp))
        //         {
        //             _logger.LogWarning("Invalid IP address format: {IP}", ipAddress);
        //             return null;
        //         }

        //         var response = await Task.Run(() => _readerISP.Isp(parsedIp));

        //         _logger.LogInformation("MaxMind lookup success: {IP} → {Country}", ipAddress, response.Isp);

        //         return new GeoLocationISPResponse
        //         {
        //             Isp = response.Isp,
        //             Organization = response.Organization
        //         };

        //     }
        //     catch (AddressNotFoundException)
        //     {
        //         _logger.LogWarning("MaxMind: IP not found in database: {IP}", ipAddress);
        //         return null;
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, "MaxMind lookup error for IP: {IP}", ipAddress);
        //         return null;
        //     }
        // }

        private async Task<GeoLocationCityResponse> GetCityFromHttpApiAsync(string ipAddress)
        {
            // Primary HTTP JSON fallback: ipapi.co
            try
            {
                var json = await _httpClient.GetStringAsync($"https://ipapi.co/{ipAddress}/json/");
                if (!string.IsNullOrEmpty(json))
                {
                    using var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;

                    string countryName = null;
                    string countryCode = null;
                    string city = null;
                    string region = null;
                    string postal = null;
                    string latitude = null;
                    string longitude = null;

                    if (root.TryGetProperty("country_name", out var _el) && _el.ValueKind != JsonValueKind.Null) countryName = _el.GetString();
                    if (root.TryGetProperty("country_code", out _el) && _el.ValueKind != JsonValueKind.Null) countryCode = _el.GetString();
                    if (root.TryGetProperty("city", out _el) && _el.ValueKind != JsonValueKind.Null) city = _el.GetString();
                    if (root.TryGetProperty("region", out _el) && _el.ValueKind != JsonValueKind.Null) region = _el.GetString();
                    if (root.TryGetProperty("postal", out _el) && _el.ValueKind != JsonValueKind.Null) postal = _el.GetString();
                    if (root.TryGetProperty("latitude", out _el) && _el.ValueKind != JsonValueKind.Null) latitude = _el.GetRawText().Trim('"');
                    if (root.TryGetProperty("longitude", out _el) && _el.ValueKind != JsonValueKind.Null) longitude = _el.GetRawText().Trim('"');

                    double? lat = null;
                    double? lon = null;

                    if (!string.IsNullOrEmpty(latitude) && double.TryParse(latitude, out var latv)) lat = latv;
                    if (!string.IsNullOrEmpty(longitude) && double.TryParse(longitude, out var lonv)) lon = lonv;

                    if (!string.IsNullOrEmpty(countryCode) || !string.IsNullOrEmpty(city))
                    {
                        _logger.LogInformation("HTTP JSON lookup (ipapi.co) success: {IP} → {Country}/{City}", ipAddress, countryCode, city);
                        return new GeoLocationCityResponse
                        {
                            CountryName = countryName,
                            CountryCode = countryCode,
                            CityName = city,
                            PostalCode = postal,
                            Region = region,
                            Latitude = lat,
                            Longitude = lon
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "ipapi.co JSON lookup failed for {IP}", ipAddress);
            }

            // Secondary HTTP JSON fallback: ipinfo.io
            try
            {
                var json = await _httpClient.GetStringAsync($"https://ipinfo.io/{ipAddress}/json");
                if (!string.IsNullOrEmpty(json))
                {
                    using var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;

                    string city = null;
                    string region = null;
                    string country = null; // country code
                    string postal = null;
                    string loc = null; // "lat,lon"

                    if (root.TryGetProperty("city", out var _el2) && _el2.ValueKind != JsonValueKind.Null) city = _el2.GetString();
                    if (root.TryGetProperty("region", out _el2) && _el2.ValueKind != JsonValueKind.Null) region = _el2.GetString();
                    if (root.TryGetProperty("country", out _el2) && _el2.ValueKind != JsonValueKind.Null) country = _el2.GetString();
                    if (root.TryGetProperty("postal", out _el2) && _el2.ValueKind != JsonValueKind.Null) postal = _el2.GetString();
                    if (root.TryGetProperty("loc", out _el2) && _el2.ValueKind != JsonValueKind.Null) loc = _el2.GetString();

                    double? lat = null;
                    double? lon = null;
                    if (!string.IsNullOrEmpty(loc))
                    {
                        var parts = loc.Split(',');
                        if (parts.Length == 2)
                        {
                            if (double.TryParse(parts[0], out var latv)) lat = latv;
                            if (double.TryParse(parts[1], out var lonv)) lon = lonv;
                        }
                    }

                    if (!string.IsNullOrEmpty(country) || !string.IsNullOrEmpty(city))
                    {
                        _logger.LogInformation("HTTP JSON lookup (ipinfo.io) success: {IP} → {Country}/{City}", ipAddress, country, city);
                        return new GeoLocationCityResponse
                        {
                            CountryCode = country,
                            CityName = city,
                            PostalCode = postal,
                            Region = region,
                            Latitude = lat,
                            Longitude = lon
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "ipinfo.io JSON lookup failed for {IP}", ipAddress);
            }

            return null;
        }
        private async Task<string> GetCountryCodeFromHttpApiAsync(string ipAddress)
        {
            // Primary HTTP fallback: ipapi.co (100 requests/day free, no signup required)
            try
            {
                var response = await _httpClient.GetStringAsync($"https://ipapi.co/{ipAddress}/country_code/");
                var countryCode = response?.Trim();

                if (!string.IsNullOrEmpty(countryCode) && countryCode.Length == 2)
                {
                    _logger.LogInformation("HTTP API lookup (ipapi.co): {IP} → {Country}", ipAddress, countryCode);
                    return countryCode;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "ipapi.co lookup failed for {IP}", ipAddress);
            }

            // Secondary HTTP fallback: ipinfo.io (50k requests/month free)
            try
            {
                var response = await _httpClient.GetStringAsync($"https://ipinfo.io/{ipAddress}/country");
                var countryCode = response?.Trim();

                if (!string.IsNullOrEmpty(countryCode) && countryCode.Length == 2)
                {
                    _logger.LogInformation("HTTP API lookup (ipinfo.io): {IP} → {Country}", ipAddress, countryCode);
                    return countryCode;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "ipinfo.io lookup failed for {IP}", ipAddress);
            }

            // All methods failed
            _logger.LogError("All geolocation methods failed for IP: {IP}", ipAddress);
            return null;
        }

        private string GetDatabaseStreamFromFileSystem(string dbName)
        {
            var path = $@"C:\velaro\maxmind\{dbName}";

            if (!File.Exists(path))
            {
                _logger?.LogError("file {path} does not exist, Download Here: https://www.maxmind.com/en/accounts/123456/geoip/downloads", path);
                // Return the expected path so caller can decide how to handle missing file.
                return path;
            }

            _logger?.LogInformation("file path resolved: {Path}", path);
            return path;
        }

        private string GetCountryNameFromCode(string countryCode)
        {
            if (string.IsNullOrEmpty(countryCode))
            {
                return null;
            }

            // Map ISO 3166-1 alpha-2 country codes to country names
            // This matches the countries from MaxMind GeoIP2 database
            var countryMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "AF", "Afghanistan" },
                { "AL", "Albania" },
                { "DZ", "Algeria" },
                { "AR", "Argentina" },
                { "AU", "Australia" },
                { "AT", "Austria" },
                { "BD", "Bangladesh" },
                { "BE", "Belgium" },
                { "BR", "Brazil" },
                { "BG", "Bulgaria" },
                { "CA", "Canada" },
                { "CL", "Chile" },
                { "CN", "China" },
                { "CO", "Colombia" },
                { "CR", "Costa Rica" },
                { "HR", "Croatia" },
                { "CZ", "Czech Republic" },
                { "DK", "Denmark" },
                { "EC", "Ecuador" },
                { "EG", "Egypt" },
                { "FI", "Finland" },
                { "FR", "France" },
                { "DE", "Germany" },
                { "GR", "Greece" },
                { "HK", "Hong Kong" },
                { "HU", "Hungary" },
                { "IS", "Iceland" },
                { "IN", "India" },
                { "ID", "Indonesia" },
                { "IR", "Iran" },
                { "IQ", "Iraq" },
                { "IE", "Ireland" },
                { "IL", "Israel" },
                { "IT", "Italy" },
                { "JP", "Japan" },
                { "KE", "Kenya" },
                { "KR", "South Korea" },
                { "MY", "Malaysia" },
                { "MX", "Mexico" },
                { "NL", "Netherlands" },
                { "NZ", "New Zealand" },
                { "NG", "Nigeria" },
                { "NO", "Norway" },
                { "PK", "Pakistan" },
                { "PE", "Peru" },
                { "PH", "Philippines" },
                { "PL", "Poland" },
                { "PT", "Portugal" },
                { "RO", "Romania" },
                { "RU", "Russia" },
                { "SA", "Saudi Arabia" },
                { "SG", "Singapore" },
                { "ZA", "South Africa" },
                { "ES", "Spain" },
                { "SE", "Sweden" },
                { "CH", "Switzerland" },
                { "TW", "Taiwan" },
                { "TH", "Thailand" },
                { "TR", "Turkey" },
                { "UA", "Ukraine" },
                { "AE", "United Arab Emirates" },
                { "GB", "United Kingdom" },
                { "US", "United States" },
                { "VN", "Vietnam" }
            };

            return countryMap.TryGetValue(countryCode, out var countryName) ? countryName : null;
        }
        public void Dispose()
        {
            _reader?.Dispose();
            _readerCity?.Dispose();
            //### DISABLED ISP DB FOR NOW
            //_readerISP?.Dispose();
        }
    }
}