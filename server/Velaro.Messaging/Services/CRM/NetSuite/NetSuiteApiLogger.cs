using System;
using System.Collections.Generic;
using System.Net.Http;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services.CRM.NetSuite
{
    /// <summary>
    /// Structured logger for NetSuite API operations.
    /// All logs are designed to be queryable in Azure App Insights by ConfigId, IntegrationName, CustomerId, etc.
    /// </summary>
    public class NetSuiteApiLogger
    {
        private static readonly ILoggingService Logger = new LoggingService<NetSuiteApiLogger>();

        /// <summary>
        /// Logs a NetSuite API request with full context for Azure App Insights queries.
        /// </summary>
        public static void LogRequest(
            NetSuiteConfig config,
            string endpoint,
            HttpMethod method,
            string recordType = "",
            object payload = null)
        {
            var logData = new Dictionary<string, object>
            {
                ["EventType"] = "NetSuiteApiRequest",
                ["ConfigId"] = config.Id,
                ["IntegrationName"] = config.DisplayName ?? "NetSuite",
                ["CustomerId"] = config.SiteId,
                ["Endpoint"] = endpoint,
                ["Method"] = method.ToString(),
                ["RecordType"] = recordType ?? "N/A",
                ["Timestamp"] = DateTimeOffset.UtcNow.ToString("o"),
                ["Company"] = config.Company
            };

            if (payload != null)
            {
                try
                {
                    logData["Payload"] = JsonConvert.SerializeObject(payload);
                }
                catch
                {
                    logData["Payload"] = payload.ToString();
                }
            }

            Logger.Info($"[NetSuite Request] {JsonConvert.SerializeObject(logData)}");
        }

        /// <summary>
        /// Logs a successful NetSuite API response.
        /// </summary>
        public static void LogSuccess(
            NetSuiteConfig config,
            string endpoint,
            HttpMethod method,
            string recordType,
            object response = null,
            int? statusCode = null)
        {
            var logData = new Dictionary<string, object>
            {
                ["EventType"] = "NetSuiteApiSuccess",
                ["ConfigId"] = config.Id,
                ["IntegrationName"] = config.DisplayName ?? "NetSuite",
                ["CustomerId"] = config.SiteId,
                ["Endpoint"] = endpoint,
                ["Method"] = method.ToString(),
                ["RecordType"] = recordType ?? "N/A",
                ["Result"] = "Success",
                ["Timestamp"] = DateTimeOffset.UtcNow.ToString("o"),
                ["Company"] = config.Company
            };

            if (statusCode.HasValue)
            {
                logData["StatusCode"] = statusCode.Value;
            }

            if (response != null)
            {
                try
                {
                    var responseStr = response is string str ? str : JsonConvert.SerializeObject(response);
                    logData["Response"] = responseStr.Length > 5000
                        ? responseStr.Substring(0, 5000) + "... (truncated)"
                        : responseStr;
                }
                catch
                {
                    logData["Response"] = response.ToString();
                }
            }

            Logger.Info($"[NetSuite Success] {JsonConvert.SerializeObject(logData)}");
        }

        /// <summary>
        /// Logs a failed NetSuite API call with error details.
        /// </summary>
        public static void LogError(
            NetSuiteConfig config,
            string endpoint,
            HttpMethod method,
            string recordType,
            Exception exception,
            object payload = null,
            int? statusCode = null,
            string errorResponse = null)
        {
            var logData = new Dictionary<string, object>
            {
                ["EventType"] = "NetSuiteApiError",
                ["ConfigId"] = config.Id,
                ["IntegrationName"] = config.DisplayName ?? "NetSuite",
                ["CustomerId"] = config.SiteId,
                ["Endpoint"] = endpoint,
                ["Method"] = method.ToString(),
                ["RecordType"] = recordType ?? "N/A",
                ["Result"] = "Error",
                ["Timestamp"] = DateTimeOffset.UtcNow.ToString("o"),
                ["Company"] = config.Company,
                ["ErrorMessage"] = exception.Message,
                ["ErrorType"] = exception.GetType().Name
            };

            if (statusCode.HasValue)
            {
                logData["StatusCode"] = statusCode.Value;
            }

            if (errorResponse != null)
            {
                logData["ErrorResponse"] = errorResponse.Length > 5000
                    ? errorResponse.Substring(0, 5000) + "... (truncated)"
                    : errorResponse;
            }

            if (payload != null)
            {
                try
                {
                    logData["Payload"] = JsonConvert.SerializeObject(payload);
                }
                catch
                {
                    logData["Payload"] = payload.ToString();
                }
            }

            if (exception.StackTrace != null)
            {
                logData["StackTrace"] = exception.StackTrace;
            }

            Logger.Error($"[NetSuite Error] {JsonConvert.SerializeObject(logData)}");
        }

        /// <summary>
        /// Logs a NetSuite query operation.
        /// </summary>
        public static void LogQuery(
            NetSuiteConfig config,
            string query,
            int? limit = null)
        {
            var logData = new Dictionary<string, object>
            {
                ["EventType"] = "NetSuiteQuery",
                ["ConfigId"] = config.Id,
                ["IntegrationName"] = config.DisplayName ?? "NetSuite",
                ["CustomerId"] = config.SiteId,
                ["Endpoint"] = "query/v1/suiteql",
                ["Method"] = "POST",
                ["RecordType"] = "Query",
                ["Query"] = query,
                ["Timestamp"] = DateTimeOffset.UtcNow.ToString("o"),
                ["Company"] = config.Company
            };

            if (limit.HasValue)
            {
                logData["Limit"] = limit.Value;
            }

            Logger.Info($"[NetSuite Query] {JsonConvert.SerializeObject(logData)}");
        }

        /// <summary>
        /// Logs a NetSuite query result.
        /// </summary>
        public static void LogQueryResult(
            NetSuiteConfig config,
            string query,
            int resultCount,
            bool success = true,
            string error = null)
        {
            var logData = new Dictionary<string, object>
            {
                ["EventType"] = "NetSuiteQueryResult",
                ["ConfigId"] = config.Id,
                ["IntegrationName"] = config.DisplayName ?? "NetSuite",
                ["CustomerId"] = config.SiteId,
                ["RecordType"] = "Query",
                ["Query"] = query,
                ["ResultCount"] = resultCount,
                ["Result"] = success ? "Success" : "Error",
                ["Timestamp"] = DateTimeOffset.UtcNow.ToString("o")
            };

            if (error != null)
            {
                logData["Error"] = error;
            }

            if (success)
            {
                Logger.Info($"[NetSuite Query Result] {JsonConvert.SerializeObject(logData)}");
            }
            else
            {
                Logger.Error($"[NetSuite Query Error] {JsonConvert.SerializeObject(logData)}");
            }
        }
    }
}
