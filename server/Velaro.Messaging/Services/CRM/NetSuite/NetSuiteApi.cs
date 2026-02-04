using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Integrations.Common;
using Velaro.Shared;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services.CRM.NetSuite
{
    public interface INetSuiteApi
    {
        Task<object> GetMetadataAsync(NetSuiteConfig config, string metadataType);
        Task<object> SearchAsync(NetSuiteConfig config);
        Task<object> GetCustomerByCompanyAsync(NetSuiteConfig config, string companyName);
        Task<List<NetSuiteCustomerItem>> GetCustomerRecordsByPhoneAsync(NetSuiteConfig config, string phoneNumber);
        Task<object> CreateCustomerAsync(NetSuiteConfig config, string companyName, string subsidiaryId);
        Task<object> GetSubsidiaryListAsync(NetSuiteConfig config);
        Task<T> ExecuteQueryAsync<T>(NetSuiteConfig config, string query, int? limit = 100);
        Task<object> RelayAsync(NetSuiteConfig config, string relayType, List<string> recordType, List<object> fields, string id= null, IFormFile file = null);
        Task<object> CreateMappingAsync(NetSuiteConfig config, List<NetSuiteMapping> map);
        Task<object> GetSalesOrderOrItemByIdAsync(NetSuiteConfig config, string orderID, bool isGetItem = false);
        Task<object> ExecuteRestAsync(NetSuiteConfig config, Dictionary<string, object> payload, string recordType, HttpMethod payloadType = null);
        Task<List<NetSuiteCustomerItem>> GetCustomerDuplicateByNameOrCompanyname(NetSuiteConfig config, bool isPerson, string companyname = "", string firstname = "", string lastname = "");
        Task<List<NetSuiteCustomerItem>> GetCustomerDuplicateByUsedSearchFields(NetSuiteConfig config, Dictionary<string, string> fields, string recordType = "");
    }

    public class NetSuiteApi(HttpClient httpClient, MessagingContext context, INetSuiteUtils netSuiteUtils)
        : INetSuiteApi
    {
        private readonly IntegrationLogger _integrationLogger = new(context);
        private readonly string _integrationType = "NetSuite";
        private static readonly ILoggingService Logger = new LoggingService<NetSuiteApi>();

        public async Task<object> GetMetadataAsync(NetSuiteConfig config, string metadataType)
        {
            var url = $"{GetRestServicesUrl(config)}/record/v1/metadata-catalog/{metadataType.ToLower()}";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            var headerValue = GetAuthHeaderValue(HttpMethod.Get, url, config);

            request.Headers.Authorization = new AuthenticationHeaderValue("OAuth", headerValue);
            //request.Headers.Add("Prefer", "transient");
            request.Headers.Add("accept", "application/schema+json");

            NetSuiteApiLogger.LogRequest(config, url, HttpMethod.Get, metadataType);

            var resp = await httpClient.SendAsync(request);
            var respContent = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                var ex = new Exception(respContent);
                NetSuiteApiLogger.LogError(config, url, HttpMethod.Get, metadataType, ex, null, (int)resp.StatusCode, respContent);
                throw ex;
            }

            NetSuiteApiLogger.LogSuccess(config, url, HttpMethod.Get, metadataType, respContent, (int)resp.StatusCode);
            return JsonConvert.DeserializeObject(respContent);
        }

        public async Task<object> SearchAsync(NetSuiteConfig config)
        {
            return await ExecuteQueryAsync<object>(config, "SELECT * FROM customer", limit: 20);
        }
        public async Task<object> GetCustomerByCompanyAsync(NetSuiteConfig config, string companyName)
        {
            return await ExecuteQueryAsync<object>(config, $"SELECT * FROM customer WHERE companyname like '{companyName}'", limit: 20);
        }
        
        public async Task<List<NetSuiteCustomerItem>> GetCustomerRecordsByPhoneAsync(NetSuiteConfig config, string phoneNumber)
        {
            var apiResult = await ExecuteQueryAsync<NetSuiteApiResult>(config, $"SELECT * FROM customer WHERE phone like '%{phoneNumber}%'", limit: 20);
            return apiResult.Items;
        }
        
        public async Task<object> GetSubsidiaryListAsync(NetSuiteConfig config)
        {
            return await ExecuteQueryAsync<object>(config, $"SELECT * FROM subsidiary WHERE isinactive = 'F'", limit: 20);
        }
 
        public async Task<object> CreateCustomerAsync(NetSuiteConfig config, string companyName, string subsidiaryId)
        {
            var url = $"{GetRestServicesUrl(config)}/record/v1/customer";

            var payload = new
            {
                // entityid = "New Customer",
                companyname = companyName,
                subsidiary = new { id = subsidiaryId }
            };

            var json = JsonConvert.SerializeObject(payload);

            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            var headerValue = GetAuthHeaderValue(HttpMethod.Post, url, config);

            request.Headers.Authorization = new AuthenticationHeaderValue("OAuth", headerValue);
            request.Headers.Add("Prefer", "transient");

            NetSuiteApiLogger.LogRequest(config, url, HttpMethod.Post, "customer", payload);

            var resp = await httpClient.SendAsync(request);
            var respContent = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                var ex = new Exception(respContent);
                NetSuiteApiLogger.LogError(config, url, HttpMethod.Post, "customer", ex, payload, (int)resp.StatusCode, respContent);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, respContent);
                throw ex;
            }

            NetSuiteApiLogger.LogSuccess(config, url, HttpMethod.Post, "customer", respContent, (int)resp.StatusCode);
            return JsonConvert.DeserializeObject(respContent);
        }

        public async Task UploadTranscriptAsync(NetSuiteConfig config)
        {
            // todo: how does this work? does each netsuite customer get their own copy of this script?
            var url = "https://tstdrv923779.restlets.api.netsuite.com/app/site/hosting/restlet.nl?script=247&deploy=1";

            // var content = new MultipartFormDataContent();

            // var bytes = Encoding.UTF8.GetBytes("foobar");
            // content.Add(new StreamContent(new MemoryStream(bytes)), "testname", "testfilename");
            // content.Add(new StringContent("customer"), "\"recordtype\"");
            // content.Add(new StringContent("22551"), "\"recordId\"");

            var json = JsonConvert.SerializeObject(new {recordtype = "foo", recordId = "bar"});

            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            var headerValue = GetAuthHeaderValue(HttpMethod.Post, url, config);

            request.Headers.Authorization = new AuthenticationHeaderValue("OAuth", headerValue);
            // request.Headers.Add("Prefer", "transient");


            var resp = await httpClient.SendAsync(request);
            var respContent = await resp.Content.ReadAsStringAsync();
        }

        public async Task<T> ExecuteQueryAsync<T>(NetSuiteConfig config, string query, int? limit = 100)
        {
            var url = $"{GetRestServicesUrl(config)}/query/v1/suiteql?limit={limit}";
            //var url = $"{GetRestServicesUrl(config)}/query/v1/suiteql";

            var json = JsonConvert.SerializeObject(new
            {
                q = query
            });

            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            var headerValue = GetAuthHeaderValue(HttpMethod.Post, url, config);

            request.Headers.Authorization = new AuthenticationHeaderValue("OAuth", headerValue);
            request.Headers.Add("Prefer", "transient");

            NetSuiteApiLogger.LogQuery(config, query, limit);

            var resp = await httpClient.SendAsync(request);
            var respContent = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                var ex = new Exception(respContent);
                NetSuiteApiLogger.LogError(config, url, HttpMethod.Post, "Query", ex, new { query }, (int)resp.StatusCode, respContent);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, respContent);
                throw ex;
            }

            var result = JsonConvert.DeserializeObject<T>(respContent);

            // Try to get result count if it's a NetSuiteApiResult
            var resultCount = 0;
            try
            {
                if (result is NetSuiteApiResult apiResult && apiResult.Items != null)
                {
                    resultCount = apiResult.Items.Count;
                }
            }
            catch { /* Ignore if we can't determine count */ }

            NetSuiteApiLogger.LogQueryResult(config, query, resultCount, true);

            return result;
        }
        
        public async Task<object> GetCustomerListAsync(NetSuiteConfig config)
        {
            var url = $"{GetRestServicesUrl(config)}/record/v1/metadata-catalog/customer";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            var headerValue = GetAuthHeaderValue(HttpMethod.Get, url, config);

            request.Headers.Authorization = new AuthenticationHeaderValue("OAuth", headerValue);
            request.Headers.Add("Prefer", "transient");
            
            var resp = await httpClient.SendAsync(request);
            var respContent = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, respContent);
                throw new Exception(respContent);
            }
            
            return JsonConvert.DeserializeObject(respContent);
        }
        
        public async Task<object> SetCustomerTranscriptURLAsync(NetSuiteConfig config, string companyId, string transcriptURL)
        {
            var url = $"{GetRestServicesUrl(config)}/record/v1/customer/{companyId}";
            var request = new HttpRequestMessage(HttpMethod.Patch, url);
            var headerValue = GetAuthHeaderValue(HttpMethod.Patch, url, config);

            request.Headers.Authorization = new AuthenticationHeaderValue("OAuth", headerValue);
            request.Headers.Add("Prefer", "transient");
            request.Content = new StringContent(
                JsonConvert.SerializeObject(new { custentity_transcripturl = transcriptURL }),
                Encoding.UTF8, "application/json");
            
            var resp = await httpClient.SendAsync(request);
            var respContent = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, respContent);
                throw new Exception(respContent);
            }
            
            return JsonConvert.DeserializeObject(respContent);
        }
        
        public async Task<object> SetCustomerTranscriptAsync(NetSuiteConfig config, string companyId, string transcript)
        {
            var url = $"{GetRestServicesUrl(config)}/record/v1/customer/{companyId}";
            var request = new HttpRequestMessage(HttpMethod.Patch, url);
            var headerValue = GetAuthHeaderValue(HttpMethod.Patch, url, config);

            request.Headers.Authorization = new AuthenticationHeaderValue("OAuth", headerValue);
            request.Headers.Add("Prefer", "transient");
            request.Content = new StringContent(
                JsonConvert.SerializeObject(new { custentity_transcript = transcript }),
                Encoding.UTF8, "application/json");
            
            var resp = await httpClient.SendAsync(request);
            var respContent = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, respContent);
                throw new Exception(respContent);
            }
            
            return JsonConvert.DeserializeObject(respContent);
        }
        
        public async Task<object> DeleteCustomerAsync(NetSuiteConfig config, string customerId)
        {
            var url = $"{GetRestServicesUrl(config)}/record/v1/customer/{customerId}";
            var request = new HttpRequestMessage(HttpMethod.Delete, url);
            var headerValue = GetAuthHeaderValue(HttpMethod.Delete, url, config);

            request.Headers.Authorization = new AuthenticationHeaderValue("OAuth", headerValue);
            request.Headers.Add("Prefer", "transient");
            
            var resp = await httpClient.SendAsync(request);
            var respContent = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, respContent);
                throw new Exception(respContent);
            }
            
            return JsonConvert.DeserializeObject(respContent);
        }
        
        public async Task<object> RelayAsync(NetSuiteConfig config, string relayType, List<string> recordType, List<dynamic> fields, string id= null, IFormFile file = null)
        {
            Logger.Info("Relaying to NetSuite: " + relayType);
            var url = config.RestletUrl;
            var json = "";
            if (relayType == "fields")
            {
                var recordTypes = new List<object>();
                foreach (var record in recordType)
                {
                    recordTypes.Add(netSuiteUtils.GetMappedRecordType(record));
                }
                json = JsonConvert.SerializeObject(new
                {
                    type = relayType,
                    recordtypes = recordTypes
                });    
            }
            else if (relayType == "getList")
            {
                var lookups = new List<object>();
                foreach (var field in fields)
                {
                    var lookup = new
                    {
                        recordType = netSuiteUtils.GetMappedRecordType(field.recordType.ToString()),
                        field = field.netSuiteField
                    };
                    lookups.Add(lookup);
                }
                json = JsonConvert.SerializeObject(new
                {
                    type = relayType,
                    lookups = lookups
                });    
            }
            else if (relayType == "update")
            {
                json = JsonConvert.SerializeObject(new
                {
                    type = relayType,
                    recordtype = recordType.First().ToLower(),
                    id = id,
                    fieldMappings = fields
                });
            }
            else if (relayType == "uploadFile" && file != null)
            {
                byte[] fileBytes;
                using (var memoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    fileBytes = memoryStream.ToArray();
                }

                var base64File = Convert.ToBase64String(fileBytes);

                json = JsonConvert.SerializeObject(new
                {
                    type = relayType,
                    recordtype = recordType.First().ToLower(),
                    recordId = 53366,
                    filename = file.FileName,
                    fileContent = base64File,
                    fieldMappings = fields
                });
            }
            else
            {
                json = JsonConvert.SerializeObject(new
                {
                    type = relayType,
                    recordtype = recordType.First().ToLower(),
                    fieldMappings = fields
                });
            }

            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            
            var headerValue = GetAuthHeaderValue(HttpMethod.Post, url, config);

            request.Headers.Authorization = new AuthenticationHeaderValue("OAuth", headerValue);
            request.Headers.Add("Prefer", "transient");

            Logger.Info("Sending payload to NetSuite: " + json);
            NetSuiteApiLogger.LogRequest(config, url, HttpMethod.Post, recordType?.FirstOrDefault() ?? relayType, json);

            var resp = await httpClient.SendAsync(request);
            var respContent = await resp.Content.ReadAsStringAsync();
            Logger.Info("Got response from NetSuite: " + respContent);

            if (!resp.IsSuccessStatusCode)
            {
                var ex = new Exception(respContent);
                NetSuiteApiLogger.LogError(config, url, HttpMethod.Post, recordType?.FirstOrDefault() ?? relayType, ex, json, (int)resp.StatusCode, respContent);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, respContent);
                throw ex;
            }

            NetSuiteApiLogger.LogSuccess(config, url, HttpMethod.Post, recordType?.FirstOrDefault() ?? relayType, respContent, (int)resp.StatusCode);
            return JsonConvert.DeserializeObject(respContent);
        }
        
        public async Task<object> CreateMappingAsync(NetSuiteConfig config, List<NetSuiteMapping> map)
        {
            // var url = $"{GetRestServicesUrl(config)}/record/v1/customer/{customerId}";
            // var request = new HttpRequestMessage(HttpMethod.Delete, url);
            // var headerValue = GetAuthHeaderValue(HttpMethod.Delete, url, config);
            //
            // request.Headers.Authorization = new AuthenticationHeaderValue("OAuth", headerValue);
            // request.Headers.Add("Prefer", "transient");
            //
            // var resp = await _httpClient.SendAsync(request);
            // var respContent = await resp.Content.ReadAsStringAsync();
            //
            // if (!resp.IsSuccessStatusCode)
            // {
            //     throw new Exception(respContent);
            // }
            //
            throw new Exception();
        }

        private string GetAuthHeaderValue(HttpMethod httpMethod, string url, NetSuiteConfig config)
        {
            var nonce = OAuth1Service.GetNonce();
            var timestamp = OAuth1Service.GetTimeStamp();
            var consumerKey = AppSettings.NetSuiteConsumerKey;
            var consumerSecret = AppSettings.NetSuiteConsumerSecret;

            var commonParams = new List<(string, string)>
            {
                ("oauth_consumer_key", consumerKey),
                ("oauth_token", config.Token),
                ("oauth_signature_method", "HMAC-SHA256"),
                ("oauth_timestamp", timestamp),
                ("oauth_nonce", nonce),
                ("oauth_version", "1.0"),
            };

            var signatureBaseStringParams = new List<(string, string)>(commonParams);
            var queryParams = GetQueryParams(url);

            foreach (var queryParam in queryParams)
            {
                signatureBaseStringParams.Add((queryParam.Key, queryParam.Value));
            }
            // content.Add(new StringContent("customer"), "recordtype");
            // content.Add(new StringContent("22551"), "recordId");
            
            // signatureBaseStringParams.Add(("recordtype", "customer"));
            // signatureBaseStringParams.Add(("recordId", "22551"));
            var headerParams = new List<(string, string)>(commonParams)
            {
                ("realm", config.Company.ToUpper())
            };

            var signatureBaseString = OAuth1Service.GetSignatureBaseString(httpMethod.ToString(), url, signatureBaseStringParams);
            var signature = OAuth1Service.GetSignature(signatureBaseString, consumerSecret, config.TokenSecret);
            return OAuth1Service.GetOAuthHeaderValue(headerParams, signature);
        }

        private Dictionary<string, StringValues> GetQueryParams(string url)
        {
            var parts = url.Split("?");

            if (parts.Length == 1)
            {
                return new Dictionary<string, StringValues>();
            }

            return QueryHelpers.ParseQuery(parts[1]);
        }

        private string GetBaseUrl(NetSuiteConfig config)
        {
            var companyUrl = config.Company.ToLower().Replace("_", "-");
            return $"https://{companyUrl}.suitetalk.api.netsuite.com";
        }

        private string GetRestServicesUrl(NetSuiteConfig config)
        {
            return $"{GetBaseUrl(config)}/services/rest";
        }

        public async Task<object> CreateSalesOrderAsync(NetSuiteConfig config, object payload)
        {
            var url = $"{GetRestServicesUrl(config)}/record/v1/salesorder";

            var json = JsonConvert.SerializeObject(payload);
            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            var headerValue = GetAuthHeaderValue(HttpMethod.Post, url, config);
            request.Headers.Authorization = new AuthenticationHeaderValue("OAuth", headerValue);
            request.Headers.Add("accept", "application/json");

            var response = await httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            Logger.Info("Sales order created: " + responseContent);

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Error creating sales order: {responseContent}");
            
            return JsonConvert.DeserializeObject(responseContent);
        }

        public async Task<object> GetSalesOrderOrItemByIdAsync(NetSuiteConfig config, string orderID, bool isGetItem = false)
        {
            var url = $"{GetRestServicesUrl(config)}/record/v1/salesorder/{orderID}";

            if (isGetItem)
                url = $"{GetRestServicesUrl(config)}/record/v1/salesorder/{orderID}/item/1";

            var request = new HttpRequestMessage(HttpMethod.Get, url);
            var headerValue = GetAuthHeaderValue(HttpMethod.Get, url, config);

            request.Headers.Authorization = new AuthenticationHeaderValue("OAuth", headerValue);

            if (!isGetItem)
            {
                request.Headers.Add("accept", "application/schema+json");
            }
            else
            {
                request.Headers.Accept.Clear();
                request.Headers.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json"));
            }

            var resp = await httpClient.SendAsync(request);
            var respContent = await resp.Content.ReadAsStringAsync();

            Logger.Info("Got response from NetSuite: " + respContent);
            if (!resp.IsSuccessStatusCode)
                throw new Exception(respContent);

            return JsonConvert.DeserializeObject(respContent);
        }

        public async Task<object> ExecuteRestAsync(NetSuiteConfig config, Dictionary<string, object> payload, string recordType, HttpMethod payloadType = null)
        {
            if (string.Equals(recordType, "lead", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(recordType, "prospect", StringComparison.OrdinalIgnoreCase))
            {
                payload.Add("searchstage", recordType);
                recordType = "customer";
            }
            var url = $"{GetRestServicesUrl(config)}/record/v1/{recordType}";
            payloadType ??= HttpMethod.Post;
            if (payloadType == HttpMethod.Patch)
            {
                url += $"/{payload["id"]}";
                // payload.Remove("id");
            }

            var json = JsonConvert.SerializeObject(payload);
            var request = new HttpRequestMessage(payloadType, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };


            var headerValue = GetAuthHeaderValue(payloadType, url, config);
            request.Headers.Authorization = new AuthenticationHeaderValue("OAuth", headerValue);
            request.Headers.Add("accept", "application/json");

            NetSuiteApiLogger.LogRequest(config, url, payloadType, recordType, payload);

            var response = await httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();
            
            if (payloadType == HttpMethod.Post)
                Logger.Info($"{recordType} created: " + responseContent);

            if (!response.IsSuccessStatusCode)
            {
                var ex = new Exception($"Error fetching/creating {recordType}: {responseContent}");
                NetSuiteApiLogger.LogError(config, url, payloadType, recordType, ex, payload, (int)response.StatusCode, responseContent);
                throw ex;
            }

            NetSuiteApiLogger.LogSuccess(config, url, payloadType, recordType, responseContent, (int)response.StatusCode);
            return JsonConvert.DeserializeObject(responseContent);
        }

        public async Task<List<NetSuiteCustomerItem>> GetCustomerDuplicateByNameOrCompanyname(NetSuiteConfig config, bool isPerson, string companyname = "", string firstname = "", string lastname = "")
        {
            var query = string.Empty;
            if (isPerson)
                query = $"SELECT * FROM customer WHERE firstname = '{firstname}' and lastname = '{lastname}'";
            else
                query = $"SELECT * FROM customer WHERE companyname = '{companyname}'";

            var apiResult = await ExecuteQueryAsync<NetSuiteApiResult>(config, query, limit: 20);
            return apiResult.Items;
        }

        public async Task<List<NetSuiteCustomerItem>> GetCustomerDuplicateByUsedSearchFields(NetSuiteConfig config, Dictionary<string, string> fields, string recordType = "")
        {
            if (fields == null || !fields.Any())
                return new List<NetSuiteCustomerItem>();

            var conditions = new List<string>();

            foreach (var field in fields)
            {
                var key = field.Key;
                var value = field.Value.Replace("'", "''"); // basic escaping

                if (key.Equals("phone", StringComparison.OrdinalIgnoreCase))
                    conditions.Add($"{key} LIKE '%{value}%'");
                else
                    conditions.Add($"{key} = '{value}'");
            }

            if (recordType == "Lead" || recordType == "Prospect")
            {
                conditions.Add($"searchstage = '{recordType}'");
            }

            var tbl = (recordType == "Lead" || recordType == "Prospect") ? "Customer" : recordType;
            var query = $"SELECT * FROM {tbl}";

            if (conditions.Any())
            {
                var logic = (recordType == "Account") ? " OR " : " AND ";
                query += " WHERE " + string.Join(logic, conditions);
            }

            var apiResult = await ExecuteQueryAsync<NetSuiteApiResult>(config, query, limit: 20);
            return apiResult.Items;
        }
    }
}
