using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using Accela.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Velaro.Messaging.Controllers.Accela;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Integrations.Common;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services.CRM.Accela
{
    public interface IAccelaCivicWorkflowService
    {
        Task<object> GetRecordAync(AccelaCivicConfig config, HttpMethod method, string recordId = "");
        Task<object> DeleteRecordAsync(AccelaCivicConfig config, string recordId, HttpMethod method);
        Task<object> CreateRecordAsync(AccelaCivicConfig config, Conversation conversation, dynamic data, string scopeType, HttpMethod method);
        Task<object> UpdateRecordAsync(AccelaCivicConfig config, Conversation conversation, dynamic data, string recordId, string scopeType, HttpMethod method);

        Task<object> GetContactAync(AccelaCivicConfig config, HttpMethod method, string contactId = "");
        Task<object> CreateContactAsync(AccelaCivicConfig config, Conversation conversation, dynamic data, string scopeType, HttpMethod method);
        Task<object> UpdateContactAsync(AccelaCivicConfig config, Conversation conversation, dynamic data, string recordId, string scopeType, HttpMethod method);
        Task<object> DeleteContactAsync(AccelaCivicConfig config, string recordId, HttpMethod method);
    }

    public class AccelaCivicWorkflowService(IAccelaCivicApi accelaApi, MessagingContext context) : IAccelaCivicWorkflowService
    {
        private readonly IntegrationLogger _integrationLogger = new(context);
        private static readonly ILoggingService Logger = new LoggingService<AccelaCivicWorkflowController>();
        private readonly string integrationType = "AccelaCivic";

        public async Task<object> GetRecordAync(AccelaCivicConfig config, HttpMethod method, string recordId = "")
        {
            try
            {
                string endpoint = "records";

                var responseObject = await accelaApi.ExecuteAsync(config, null, endpoint, method);

                var resp = JsonConvert.SerializeObject(responseObject);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, integrationType, "GetRecord:Response");

                var response = JsonConvert.DeserializeObject<object>(resp);
                return response;
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                throw;
            }
        }

        public async Task<object> CreateRecordAsync(AccelaCivicConfig config, Conversation conversation, dynamic data, string scopeType, HttpMethod method)
        {
            try
            {
                var fields = BuildFieldDictionary(config, scopeType, data, conversation);

                ValidateRequiredFieldKeys(new List<string>{"type:value"}, fields);
                var request = BuildRequest<AccelaCivicRecordRequest>(fields);

                var json = request.ToString(Formatting.Indented);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, integrationType, "CreateRecord:Request", json);

                string endpoint = "records";
                var responseObject = await accelaApi.ExecuteAsync(config, request, endpoint, method);

                var resp = JsonConvert.SerializeObject(responseObject, Formatting.Indented);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, integrationType, "CreateRecord:Response", resp);

                return resp;
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                throw;
            }
        }

        public async Task<object> UpdateRecordAsync(AccelaCivicConfig config, Conversation conversation, dynamic data, string recordId, string scopeType, HttpMethod method)
        {
            try
            {

                var fields = BuildFieldDictionary(config, scopeType, data, conversation);

                ValidateRequiredFieldKeys(new List<string> { "type:value" }, fields);
                var request = BuildRequest<AccelaCivicRecordRequest>(fields);
                var json = request.ToString(Formatting.Indented);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, integrationType, "UpdateRecord:Request", json);

                string endpoint = "records";
                var responseObject = await accelaApi.ExecuteAsync(config, request, endpoint, method, recordId);

                var resp = JsonConvert.SerializeObject(responseObject, Formatting.Indented);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, integrationType, "UpdateRecord:Response", resp);

                return resp;
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                throw;
            }
        }

        public async Task<object> DeleteRecordAsync(AccelaCivicConfig config, string recordId, HttpMethod method)
        {
            try
            {
                string endpoint = "records";

                var responseObject = await accelaApi.ExecuteAsync(config, null, endpoint, method);

                var resp = JsonConvert.SerializeObject(responseObject);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, integrationType, "DeleteRecord:Response");

                var response = JsonConvert.DeserializeObject<object>(resp);
                return response;
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                throw;
            }
        }

        private JObject BuildRequest<T>(dynamic data)
        {
            var dataJObj = JObject.FromObject(data);
            var request = new JObject();

            var requestProps = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                        .Select(p => p.Name)
                                        .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var prop in dataJObj.Properties())
            {
                string key = prop.Name;
                JToken value = prop.Value;

                if (key.Contains(":"))
                {
                    var parts = key.Split(':', 2);
                    var mainKey = parts[0];
                    var subKey = parts[1];

                    if (requestProps.Contains(mainKey))
                    {
                        if (request[mainKey] == null || request[mainKey].Type != JTokenType.Object)
                        {
                            request[mainKey] = new JObject();
                        }

                        request[mainKey][subKey] = value;
                    }
                }
                else
                {
                    if (requestProps.Contains(key))
                    {
                        request[key] = value;
                    }
                }
            }

            return request;
        }

        private JArray BuildContactRequestBody(dynamic data)
        {
            var contact = BuildRequest<AccelaCivicContactRequest>(data);
            return new JArray { null };
        }

        public async Task<object> GetContactAync(AccelaCivicConfig config, HttpMethod method, string recordId = "")
        {
            try
            {
                string endpoint = "contacts";

                var responseObject = await accelaApi.ExecuteAsync(config, null, endpoint, method);

                var resp = JsonConvert.SerializeObject(responseObject);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, integrationType, "GetContact:Response");

                var response = JsonConvert.DeserializeObject<object>(resp);

                return response;
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                throw;
            }
        }

        public async Task<object> CreateContactAsync(AccelaCivicConfig config, Conversation conversation, dynamic data, string scopeType, HttpMethod method)
        {
            try
            {
                var fields = BuildFieldDictionary(config, scopeType, data, conversation);
                ValidateRequiredFieldKeys(new List<string> { "type:value" }, fields);
                var request = BuildContactRequestBody(fields);
                var json = request.ToString(Formatting.Indented);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, integrationType, "CreateContact:Request", json);

                string endpoint = "contacts";
                var responseObject = await accelaApi.ExecuteAsync(config, request, endpoint, method);

                var resp = JsonConvert.SerializeObject(responseObject, Formatting.Indented);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, integrationType, "CreateContact:Response", resp);

                return resp;
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                throw;
            } 
        }

        public async Task<object> UpdateContactAsync(AccelaCivicConfig config, Conversation conversation, dynamic data, string recordId, string scopeType, HttpMethod method)
        {
            try
            {
                var fields = BuildFieldDictionary(config, scopeType, data, conversation);
                ValidateRequiredFieldKeys(new List<string> { "type:value" }, fields);
                var request = BuildContactRequestBody(fields);
                var json = request.ToString(Formatting.Indented);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, integrationType, "UpdateContact:Request", json);

                string endpoint = "records";
                var responseObject = await accelaApi.ExecuteAsync(config, request, endpoint, method, recordId);

                var resp = JsonConvert.SerializeObject(responseObject, Formatting.Indented);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, integrationType, "UpdateContact:Response", resp);

                return resp;
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                throw;
            }
        }

        public async Task<object> DeleteContactAsync(AccelaCivicConfig config, string recordId, HttpMethod method)
        {
            try
            {
                string endpoint = "records";

                var responseObject = await accelaApi.ExecuteAsync(config, null, endpoint, method);

                var resp = JsonConvert.SerializeObject(responseObject);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, integrationType, "DeleteRecord:Response");

                var response = JsonConvert.DeserializeObject<object>(resp);
                return response;
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                throw;
            }
        }

        private List<AccelaCreateField> GetCreateFields(AccelaCivicConfig config, string scopeType)
        {
            return context.AccelaMappings
                .Where(x => x.AccelaConfigId == config.Id)
                .Where(x => x.ScopeType == scopeType)
                .Where(x => x.Create)
                .Where(x => x.DefaultValue != null)
                .Select(x => new AccelaCreateField { Name = x.AccelaField, Value = x.DefaultValue })
                .ToList();
        }

        #region Helpers
        private void ValidateRequiredFieldKeys(IEnumerable<string> requiredKeys, Dictionary<string, object> fields)
        {
            foreach (var key in requiredKeys)
            {
                if (!fields.TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value?.ToString()))
                {
                    throw new ArgumentException($"Missing or empty required field: '{key}'");
                }
            }
        }

        private Dictionary<string, object> BuildFieldDictionary(AccelaCivicConfig config, string scopeType, dynamic data, Conversation conversation)
        {
            var fields = new Dictionary<string, object>();
            var createFields = GetCreateFields(config, scopeType);

            foreach (var field in createFields)
            {
                var fieldValue = GetFieldFinalValue(field.Name, field.Value, data, conversation, config);

                if (!string.IsNullOrEmpty(fieldValue?.ToString()))
                    fields[field.Name] = fieldValue;
            }

            return fields;
        }

        private object GetFieldFinalValue(string fieldName, dynamic defaultValue, dynamic data, Conversation conversation, AccelaCivicConfig config)
        {
            var fieldValue = FindFieldInDynamicData(data, fieldName);

            if (!string.IsNullOrEmpty(fieldValue?.ToString()))
                return fieldValue.ToString();

            fieldValue = GetFieldValueFromConversationAttributes(fieldName, conversation);
            if (!string.IsNullOrEmpty(fieldValue?.ToString()))
                return fieldValue.ToString();

            fieldValue = GetFieldValueFromConversation(fieldName, conversation, config);

            return !string.IsNullOrEmpty(fieldValue?.ToString())
                ? fieldValue.ToString()
                : defaultValue?.ToString();
        }

        private string GetFieldValueFromConversation(string name, Conversation conversation, AccelaCivicConfig config)
        {
            string value = string.Empty;

            if (conversation == null)
                return value;

            switch (name)
            {
                case "firstname":
                    value = conversation.Contact?.DisplayName.Split(' ')[0];
                    break;

                case "lastname":

                    value = conversation.Contact.DisplayName.Split(' ').Length > 1 ? conversation.Contact.DisplayName.Split(' ')[1] : string.Empty;
                    break;

                case "phone":

                    value = conversation.Contact.Phone;
                    break;

                case "email":

                    value = conversation.Contact?.Email;
                    break;

                default:
                    break;
            }

            return value;
        }

        private string GetFieldValueFromConversationAttributes(string name, Conversation conversation)
        {
            string value = string.Empty;

            if (conversation == null)
                return value;

            return conversation.Attributes
                .Where(x => x.Name == name && x.ConversationBaseId == conversation.Id)
                .Select(x => x.Value)
                .FirstOrDefault();
        }

        private string FindFieldInDynamicData(dynamic data, string fieldName)
        {
            try
            {
                var settings = new JsonSerializerSettings
                {
                    DateParseHandling = DateParseHandling.None
                };

                var objData = JsonConvert.DeserializeObject<Dictionary<string, object>>(Convert.ToString(data), settings);


                foreach (var field in objData)
                {
                    if (field.Key.ToLower() == fieldName.ToLower())
                        return field.Value?.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error finding field in dynamic data: {ex.Message}");
            }

            return null;
        }

        #endregion 
    }

}