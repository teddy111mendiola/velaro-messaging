using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Controllers.CRMs;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Integrations.Common;
using Velaro.Messaging.Integrations.Netsuite;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services.CRM.NetSuite;

public interface INetSuiteWorkflowService
{
    Task<object> CreateNetSuiteLeadOrProspect(NetSuiteConfig config, Conversation conversation, dynamic data, string recordType, HttpMethod payloadType = null, bool isPerson = false);
    Task<object> CreateNetSuiteCustomer(NetSuiteConfig config, Conversation conversation, dynamic data, string recordType, HttpMethod payloadType = null, bool isPerson = false);
    Task<object> UpgradeNetSuiteLeadToCustomer(NetSuiteConfig config, string subsidiary, Conversation conversation, string leadId, string email);
    Task<object> CreateNetSuiteOpportunity(NetSuiteConfig config, Conversation conversation, dynamic data, string recordType);
    Task<object> CreateNetSuiteOpportunityRest(NetSuiteConfig config, Conversation conversation, dynamic data, string recordType);
    Task<object> CreateNetSuiteSalesOrder(NetSuiteConfig config, Conversation conversation, dynamic data);
    Task<object> CreateNetSuiteSupportCase(NetSuiteConfig config, Conversation conversation, dynamic data, string recordType);
    Task<object> GetNetSuiteSupportCaseRecord(NetSuiteConfig config, dynamic data, string recordType);
    Task<object> NetSuiteAddRecordFromMessaging(NetSuiteConfig config, dynamic data, string recordType);
    Task<object> CreateNetSuiteAccount(NetSuiteConfig config, Conversation conversation, dynamic data, string recordType, HttpMethod payloadType = null);
    Task<object> GetNetSuiteTransactionsRecord(NetSuiteConfig config, dynamic data, string recordType);
    Task<object> GetNetSuiteProductsRecord(NetSuiteConfig config, dynamic data, string recordType);
    Task<object> GetNetSuiteReturnAuthorization(NetSuiteConfig config, dynamic data, string recordType, string id = "");
    Task<object> CreateNetSuiteReturnAuthorization(NetSuiteConfig config, Conversation conversation, dynamic data, string recordType, HttpMethod payloadType = null);
    Task<object> DeleteRecordAsync(NetSuiteConfig config, string id, string recordType,HttpMethod method);
    Task<object> GetNetSuiteEstimate(NetSuiteConfig config, dynamic data, string recordType, string id = "");
    Task<object> CreateNetSuiteEstimate(NetSuiteConfig config, Conversation conversation, dynamic data, string recordType, HttpMethod payloadType = null);

}

public class NetSuiteWorkflowService(INetSuiteApi netSuiteApi, MessagingContext context, INetSuiteSearchService netSuiteSearchService,
    INetSuiteUtils netSuiteUtils) : INetSuiteWorkflowService
{
    private readonly IntegrationLogger _integrationLogger = new(context);
    private readonly string _integrationType = "NetSuite";
    private static readonly ILoggingService Logger = new LoggingService<NetSuiteWorkflowController>();

    public async Task<object> CreateNetSuiteLeadOrProspect(NetSuiteConfig config, Conversation conversation, dynamic data, string recordType, HttpMethod payloadType = null, bool isPerson = false)
    {
        var fields = new List<Object>();
        var leadCreateFields = netSuiteUtils.GetCreateFields(config, recordType);
        foreach (var field in leadCreateFields)
        {
            var fieldValue = await GetFieldFinalValue(field.Name, field.Value, data, conversation, config);

            if (!string.IsNullOrEmpty(fieldValue))
            {
                if (string.Equals(field.Name, "isperson", StringComparison.OrdinalIgnoreCase))
                {
                    fieldValue = fieldValue.Trim().ToLower() switch
                    {
                        "true" => "T",
                        "false" => "F",
                        _ => fieldValue
                    };
                }

                if (string.Equals(field.Name, "email", StringComparison.OrdinalIgnoreCase))
                {
                    fieldValue = fieldValue.Trim();
                    fieldValue = fieldValue.Replace("<<", "").Replace(">>", "");
                    if (!fieldValue.Contains("@"))
                    {
                        fieldValue = $"{fieldValue}@velaro.com";
                    }
                }

                fields.Add(new { name = field.Name, value = fieldValue });
            }

        }

        if (!fields.OfType<dynamic>().Any(f => string.Equals(f.name, "isperson", StringComparison.OrdinalIgnoreCase)))
        {
            fields.Add(new { name = "isperson", value = "T" });
        }

        isPerson = ConvertToBoolean(GetFieldValue(fields, "isperson"));

        string[] requiredFields = isPerson
            ? new[] { "firstname", "lastname", "subsidiary", "email" }
            : new[] { "companyname", "subsidiary", "email" };

        // Validate fields (throws an error if any field is missing)
        var validationResult = await ValidateRequiredFieldsAsync(fields, requiredFields, config);
        if (validationResult != null)
            return validationResult;


        if (payloadType != HttpMethod.Patch)
        {
            var hasDuplicate = await CustomerHasDuplicate(config, recordType, fields);
            if (hasDuplicate)
            {
                var errorMessage = $"{recordType} already exists.";
                Logger.Error(errorMessage);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, errorMessage);
                return new { Error = errorMessage };
            }
        }

        string id = null;
        if (payloadType == HttpMethod.Patch) id = (string)data?.id;
        string relayType = payloadType != HttpMethod.Patch ? "create" : "update";

        try
        {
            var searchResult =
                await netSuiteApi.RelayAsync(config, relayType, new List<string> { recordType }, fields, id);
            return searchResult;
        }
        catch (Exception e)
        {
            Logger.Error($"Error creating NetSuite {recordType} {e}");
            NetSuiteApiLogger.LogError(config, "workflow/create", HttpMethod.Post, recordType, e, fields);
            await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
            return e;
        }
    }

    private async Task<object> ValidateRequiredFieldsAsync(object fields, string[] requiredFields, NetSuiteConfig config)
    {
        string? GetValue(object fieldContainer, string fieldName)
        {
            if (fieldContainer is Dictionary<string, object> dict)
            {
                return dict.ContainsKey(fieldName) ? dict[fieldName]?.ToString() : null;
            }
            else if (fieldContainer is List<object> list)
            {
                return GetFieldValue(list, fieldName)?.ToString();
            }
            return null;
        }

        var missingField = requiredFields.FirstOrDefault(field => string.IsNullOrWhiteSpace(GetValue(fields, field)));

        if (missingField != null)
        {
            var fieldLabel = netSuiteUtils.GetMappedDisplayField(missingField);
            return await HandleMissingFieldError(fieldLabel, config);
        }

        return null;
    }

    private bool ConvertToBoolean(object value)
    {
        return value?.ToString().Trim().ToUpper() switch
        {
            "T" => true,
            "F" => false,
            _ => bool.TryParse(value?.ToString(), out var result) && result
        };
    }

    object GetFieldValue(List<object> fields, string fieldName)
    {
        return fields
            .OfType<dynamic>()
            .FirstOrDefault(f => string.Equals(f.name, fieldName, StringComparison.OrdinalIgnoreCase))
            ?.value;
    }

    public async Task<object> CreateNetSuiteCustomer(NetSuiteConfig config, Conversation conversation, dynamic data, string recordType, HttpMethod payloadType = null, bool isPerson = false)
    {
        var fields = new Dictionary<string, object>();
        var customerFields = netSuiteUtils.GetCreateFields(config, recordType);

        foreach (var field in customerFields)
        {
            var fieldValue = await GetFieldFinalValue(field.Name, field.Value, data, conversation, config, field.Control);

            if (field.Name == "isperson")
            {
                if (string.Equals(field.Name, "isperson", StringComparison.OrdinalIgnoreCase))
                {
                    fieldValue = fieldValue.Trim().ToLower() switch
                    {
                        "t" => "true",
                        "f" => "false",
                        _ => fieldValue
                    };
                }


                fields[field.Name] = Convert.ToBoolean(fieldValue);
                continue;
            }

            if (!string.IsNullOrEmpty(fieldValue.ToString()))
                fields[field.Name] = fieldValue;
        }

        if (payloadType == HttpMethod.Patch)
        {
            try
            {
                var id = data?.id;
                if (id != null && !fields.ContainsKey("id"))
                {
                    fields["id"] = id;
                }
            }
            catch (Exception Ex)
            {
            }
        }

        if (!fields.ContainsKey("isperson"))
        {
            fields["isperson"] = true;
        }
        else if (fields["isperson"] != null)
        {
            isPerson = Convert.ToBoolean(fields["isperson"]);
        }


        string[] requiredFields;
        string firstname = string.Empty;
        string lastname = string.Empty;
        string companyName = string.Empty;
        if (isPerson)
        {
            requiredFields = new[] { "firstname", "lastname", "subsidiary" };

            if (fields.TryGetValue("firstname", out var firstValue) && firstValue != null)
                firstname = firstValue.ToString();

            if (fields.TryGetValue("lastname", out var lastValue) && lastValue != null)
                lastname = lastValue.ToString();
        }
        else
        {
            requiredFields = new[] { "companyname", "subsidiary" };

            if (fields.TryGetValue("companyname", out var companyValue) && companyValue != null)
                companyName = companyValue.ToString();

        }

        // Validate fields (throws an error if any field is missing)
        var validationResult = await ValidateRequiredFieldsAsync(fields, requiredFields, config);
        if (validationResult != null)
            return validationResult;

        if (payloadType != HttpMethod.Patch)
        {
            var hasDuplicate = await CustomerHasDuplicate(config, recordType, fields);
            if (hasDuplicate)
            {
                var errorMessage = $"Customer already exist.";
                Logger.Error(errorMessage);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, errorMessage);
                return new { Error = errorMessage };
            }
        }

        try
        {
            var searchResult =
                await netSuiteApi.ExecuteRestAsync(config, fields, recordType, payloadType);
            return searchResult;
        }
        catch (Exception e)
        {
            Logger.Error($"Error creating NetSuite Customer {e}");
            NetSuiteApiLogger.LogError(config, "workflow/customer", HttpMethod.Post, recordType, e, fields);
            await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
            return e;
        }
    }

    private async Task<bool> CustomerHasDuplicate(NetSuiteConfig config, string recordType, object inputFields)
    {
        var duplicateCheckFields = new Dictionary<string, string>();
        string[] searchFields;
        if (recordType == "Account")
            searchFields = new[] { "fullname", "acctnumber" };

        else
            searchFields = netSuiteSearchService.GetNetSuiteSearchFields(config, recordType).ToArray();


        if (inputFields is Dictionary<string, object> fieldsDict)
        {
            foreach (var field in searchFields)
            {
                if (fieldsDict.TryGetValue(field, out var value))
                    duplicateCheckFields[field] = value?.ToString() ?? string.Empty;

            }
        }
        else if (inputFields is List<object> fieldsList)
        {
            foreach (var field in searchFields)
            {
                var matchingField = fieldsList
                    .Select(f => f as dynamic) // Cast to dynamic to access name & value properties
                    .FirstOrDefault(f => f != null && f.name == field);

                if (matchingField != null && !duplicateCheckFields.ContainsKey(field))
                    duplicateCheckFields[field] = matchingField.value?.ToString() ?? string.Empty;

            }
        }
        else
        {
            throw new ArgumentException("Invalid input type. Expected Dictionary<string, object> or List<object>.");
        }

        // Check for duplicate
        var customerRecords = await netSuiteApi.GetCustomerDuplicateByUsedSearchFields(config, duplicateCheckFields, recordType);
        return customerRecords != null && customerRecords.Count > 0;
    }

    private async Task<string> GetFieldValueFromConversation(string name, Conversation conversation, NetSuiteConfig config)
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

            case "subsidiary":

                value = await GetNetSuiteSubsidiary(config);
                break;

            case "isperson":

                value = "T";
                break;

            case "email":

                value = conversation.Contact?.Email;
                break;

            default:
                break;
        }

        return value;
    }

    private async Task<string> GetFieldValueFromConversationAttributes(string name, Conversation conversation)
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

        return null; // Return null if the field is not found
    }

    public async Task<object> UpgradeNetSuiteLeadToCustomer(NetSuiteConfig config, string subsidiary, Conversation conversation, string leadId, string email)
    {
        Logger.Info("UpgradeNetSuiteLeadToCustomer: " + conversation.Contact.DisplayName + " " + email);

        var customerCreateFields = context.NetSuiteMappings
            .Where(x => x.NetSuiteConfigId == config.Id)
            .Where(x => x.RecordType == "Customer")
            .Where(x => x.Create)
            .Where(x => x.DefaultValue != null)
            .Select(x => new { name = x.NetSuiteField, value = x.DefaultValue })
            .ToList();


        var fields = new List<Object>();
        if (conversation.Contact.DisplayName.Contains(' '))
        {
            var name = conversation.Contact.DisplayName.Split(" ");
            fields.Add(new { name = "firstname", value = name[0] });
            fields.Add(new { name = "lastname", value = name[1] });
        }
        else
        {
            fields.Add(new { name = "firstname", value = conversation.Contact.DisplayName });
            fields.Add(new { name = "lastname", value = conversation.Contact.DisplayName });
        }

        fields.Add(new { name = "isperson", value = "T" });
        fields.Add(new { name = "phone", value = conversation.Contact.Phone });
        fields.Add(new { name = "subsidiary", value = subsidiary });

        foreach (var field in customerCreateFields)
        {
            fields.Add(new { name = field.name, value = field.value });
        }

        if (email != null)
            fields.Add(new { name = "email", value = email });
        else if (conversation.Contact?.Email != null)
            fields.Add(new { name = "email", value = conversation.Contact?.Email });

        try
        {
            var searchResult =
                await netSuiteApi.RelayAsync(config, "update", new List<string> { "Customer" }, fields, leadId);
            return searchResult;
        }
        catch (Exception e)
        {
            Logger.Error($"Error creating NetSuite Customer {e}");
            NetSuiteApiLogger.LogError(config, "workflow/customer", HttpMethod.Post, "Customer", e, fields);
            await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
            return e;
        }
    }

    public async Task<object> CreateNetSuiteOpportunityRest(NetSuiteConfig config, Conversation conversation, dynamic data, string recordType)
    {
        var fields = new Dictionary<string, object>();
        var opportunityFields = netSuiteUtils.GetCreateFields(config, recordType);

        foreach (var field in opportunityFields)
        {
            var fieldValue = await GetFieldFinalValue(field.Name, field.Value, data, conversation, config);

            if (!string.IsNullOrEmpty(fieldValue))
                fields[field.Name] = fieldValue;
        }

        var requiredFields = new[] { "entity", "custbody_end_user", "custbody_order_type" };

        // Validate fields (throws an error if any field is missing)
        var validationResult = await ValidateRequiredFieldsAsync(fields, requiredFields, config);
        if (validationResult != null)
            return validationResult;

        try
        {
            var searchResult =
                await netSuiteApi.ExecuteRestAsync(config, fields, recordType);
            return searchResult;
        }
        catch (Exception e)
        {
            Logger.Error($"Error creating NetSuite Opportunity {e}");
            NetSuiteApiLogger.LogError(config, "workflow/opportunity", HttpMethod.Post, recordType, e, fields);
            await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
            return e;
        }
    }

    public async Task<object> CreateNetSuiteOpportunity(NetSuiteConfig config, Conversation conversation, dynamic data, string recordType)
    {
        var fields = new List<Object>();
        var opportunityCreateFields = netSuiteUtils.GetCreateFields(config, recordType);

        foreach (var field in opportunityCreateFields)
        {
            var fieldValue = await GetFieldFinalValue(field.Name, field.Value, data, conversation, config);

            if (!string.IsNullOrEmpty(fieldValue))
                fields.Add(new { name = field.Name, value = fieldValue });

        }

        var requiredFields = new[] { "entity", "custbody_end_user", "custbody_order_type" };

        // Validate fields (throws an error if any field is missing)
        var validationResult = await ValidateRequiredFieldsAsync(fields, requiredFields, config);
        if (validationResult != null)
            return validationResult;

        try
        {
            var searchResult =
                await netSuiteApi.RelayAsync(config, "create", new List<string> { recordType }, fields);
            return searchResult;
        }
        catch (Exception e)
        {
            Logger.Error($"Error creating NetSuite {recordType} {e}");
            NetSuiteApiLogger.LogError(config, "workflow/create", HttpMethod.Post, recordType, e, fields);
            await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
            return e;
        }
    }
    public async Task<object> CreateNetSuiteSalesOrder(NetSuiteConfig config, Conversation conversation, dynamic data)
    {
        var fields = new Dictionary<string, object>();
        var orderCreateFields = netSuiteUtils.GetCreateFields(config, "order");

        foreach (var field in orderCreateFields)
        {
            var fieldValue = await GetFieldFinalValue(field.Name, field.Value, data, conversation, config);

            // Handle 'item:item' by setting it as the item ID according to REST requirements.
            if (field.Name == "item:item" && !string.IsNullOrEmpty(fieldValue))
            {
                if (!fields.ContainsKey("item"))
                    fields["item"] = new Dictionary<string, object> { { "items", new List<Dictionary<string, object>>() } };

                var itemsList = (List<Dictionary<string, object>>)((Dictionary<string, object>)fields["item"])["items"];

                itemsList.Add(new Dictionary<string, object>
                    {
                        { "item", new Dictionary<string, object> { { "id", fieldValue } } }
                    });

                continue;
            }

            //Handle fields like 'item:quantity' and map them correctly according to REST requirements.
            if (field.Name.StartsWith("item:") && !string.IsNullOrEmpty(fieldValue))
            {
                string fieldKey = field.Name.Split(':')[1];

                if (!fields.ContainsKey(fieldKey))
                    fields[fieldKey] = fieldValue;

                continue;
            }

            // Handle 'startdate' by formatting it to 'yyyy-MM-dd'
            if (field.Name == "startdate" && !string.IsNullOrEmpty(fieldValue))
            {
                if (DateTime.TryParse(fieldValue.ToString(), out DateTime parsedDate))
                {
                    fields["startdate"] = parsedDate.ToString("yyyy-MM-dd");
                }
                else
                {
                    // Log an error or handle invalid date format
                    var errorMessage = $"Invalid date format for 'startdate': {fieldValue}";
                    Logger.Error(errorMessage);
                    await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, errorMessage);
                    return new { Error = errorMessage };
                }

                continue;
            }

            //otherwise add the field directly
            if (!string.IsNullOrEmpty(fieldValue))
                fields[field.Name] = fieldValue;

        }

        var requiredFields = new[] { "entity", "item", "custbody_end_user", "custbody_order_type", "startdate" };

        // Validate fields (throws an error if any field is missing)
        var validationResult = await ValidateRequiredFieldsAsync(fields, requiredFields, config);
        if (validationResult != null)
            return validationResult;

        try
        {
            return await netSuiteApi.ExecuteRestAsync(config, fields, "salesorder");
        }
        catch (Exception e)
        {
            Logger.Error($"Error creating NetSuite SalesOrder: {e}");
            NetSuiteApiLogger.LogError(config, "workflow/salesorder", HttpMethod.Post, "salesorder", e, fields);
            await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
            return e;
        }
    }

    private async Task<object> GetFieldFinalValue(string fieldName, dynamic defaultValue, dynamic data, Conversation conversation, NetSuiteConfig config, string control = null)
    {
        var fieldValue = FindFieldInDynamicData(data, fieldName);

        if (control == "Number")
        {
            int number = 0;

            if (!string.IsNullOrWhiteSpace(fieldValue?.ToString()) &&
                int.TryParse(fieldValue.ToString(), out number))
            {
                return number;
            }

            if (!string.IsNullOrWhiteSpace(defaultValue?.ToString()) &&
                int.TryParse(defaultValue.ToString(), out number))
            {
                return number;
            }
            return number;
        }

        if (!string.IsNullOrEmpty(fieldValue?.ToString()))
            return fieldValue.ToString();

        fieldValue = await GetFieldValueFromConversationAttributes(fieldName, conversation);
        if (!string.IsNullOrEmpty(fieldValue?.ToString()))
            return fieldValue.ToString();

        if (!string.IsNullOrEmpty(defaultValue?.ToString()))
            return defaultValue.ToString();

        fieldValue = await GetFieldValueFromConversation(fieldName, conversation, config);

        return !string.IsNullOrEmpty(fieldValue?.ToString())
            ? fieldValue.ToString()
            : defaultValue?.ToString();
    }
    public async Task<object> CreateNetSuiteSupportCase(NetSuiteConfig config, Conversation conversation, dynamic data, string recordType)
    {
        var fields = new Dictionary<string, object>();
        var supperCaseCreateFields = netSuiteUtils.GetCreateFields(config, recordType);

        foreach (var field in supperCaseCreateFields)
        {
            var fieldValue = await GetFieldFinalValue(field.Name, field.Value, data, conversation, config);

            if (!string.IsNullOrEmpty(fieldValue))
                fields[field.Name] = fieldValue;

        }

        var requiredFields = new[] { "title", "company" };

        // Validate fields (throws an error if any field is missing)
        var validationResult = await ValidateRequiredFieldsAsync(fields, requiredFields, config);
        if (validationResult != null)
            return validationResult;

        try
        {
            var searchResult = await netSuiteApi.ExecuteRestAsync(config, fields, recordType);
            return searchResult;
        }
        catch (Exception e)
        {
            Logger.Error($"Error creating NetSuite Support Case {e}");
            NetSuiteApiLogger.LogError(config, "workflow/supportcase", HttpMethod.Post, recordType, e, fields);
            await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
            return e;
        }
    }


    public async Task<object> CreateNetSuiteAccount(NetSuiteConfig config, Conversation conversation, dynamic data, string recordType, HttpMethod payloadType = null)
    {
        {
            var fields = new Dictionary<string, object>();
            var accountFields = netSuiteUtils.GetCreateFields(config, recordType);

            foreach (var field in accountFields)
            {
                var fieldValue = await GetFieldFinalValue(field.Name, field.Value, data, conversation, config, field.Control);

                if (!string.IsNullOrEmpty(fieldValue.ToString()))
                    fields[field.Name] = fieldValue;
            }

            if (payloadType == HttpMethod.Patch)
            {
                try
                {
                    var id = data?.id;
                    if (id != null && !fields.ContainsKey("id"))
                    {
                        fields["id"] = id;
                    }
                }
                catch (Exception Ex)
                {
                }
            }

            string[] requiredFields = new[] { "acctname", "acctnumber", "currency" };
            string acctName = string.Empty;
            string acctNumber = string.Empty;
            string currency = string.Empty;

            if (fields.TryGetValue("acctname", out var nameValue) && nameValue != null)
                acctName = nameValue.ToString();

            if (fields.TryGetValue("acctnumber", out var numberValue) && numberValue != null)
                acctNumber = numberValue.ToString();

            if (fields.TryGetValue("currency", out var currValue) && currValue != null)
                currency = currValue.ToString();


            var validationResult = await ValidateRequiredFieldsAsync(fields, requiredFields, config);
            if (validationResult != null)
                return validationResult;


            if (payloadType != HttpMethod.Patch)
            {
                var hasDuplicate = await CustomerHasDuplicate(config, recordType, fields);
                if (hasDuplicate)
                {
                    var errorMessage = $"The account name and account number you have chosen is already used.";
                    Logger.Error(errorMessage);
                    await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, errorMessage);
                    return new { Error = errorMessage };
                }
            }

            try
            {
                var searchResult =
                    await netSuiteApi.ExecuteRestAsync(config, fields, recordType, payloadType);
                return searchResult;
            }
            catch (Exception e)
            {
                Logger.Error($"Error creating NetSuite Account {e}");
                NetSuiteApiLogger.LogError(config, "workflow/account", payloadType ?? HttpMethod.Post, recordType, e, fields);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
                return e;
            }
        }
    }

    public async Task<object> GetNetSuiteSupportCaseRecord(NetSuiteConfig config, dynamic data, string recordType)
    {
        var fields = new Dictionary<string, object>();
        var ticketResult = new Dictionary<string, object>();

        try
        {
            var selectFields = netSuiteSearchService.GetNetSuiteShowInSearchResults(config, new List<string> { recordType });
            var searchFields = netSuiteSearchService.GetNetSuiteSearchFields(config, recordType);

            foreach (var field in searchFields)
            {
                if (data[field] == null)
                    return (new { Message = $"Missing required search field '{field}' in the provided data." });


                var fieldValue = data[field]?.ToString();
                if (!string.IsNullOrEmpty(fieldValue))
                {
                    fields[field] = fieldValue;
                }
            }

            var selectColumn = string.Join(", ", selectFields[recordType]);
            var whereCondition = BuildWhereCondition(fields);
            var query = $"SELECT TOP 1 {selectColumn} FROM {recordType}{whereCondition} ORDER BY datecreated";
            dynamic json = await netSuiteApi.ExecuteQueryAsync<object>(config, query);
            ticketResult.Add(recordType, json.items);

            return ticketResult;
        }
        catch (Exception e)
        {
            Logger.Error($"Error fetching the record: {e}");
            NetSuiteApiLogger.LogError(config, "workflow/get-supportcase", HttpMethod.Get, recordType, e, fields);
            await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
            return e;
        }
    }

    private string BuildWhereCondition(Dictionary<string, object> fields, string alias = null)
    {
        if (!fields.Any())
            return string.Empty;

        var prefix = string.IsNullOrEmpty(alias) ? "" : alias + ".";

        var conditions = fields
            .Where(field => field.Value != null)
            .Select(field => $"{prefix}{field.Key} like '%{field.Value}%'")
            .ToList();

        return $" WHERE {string.Join(" AND ", conditions)}";
    }

    private async Task<object> HandleMissingFieldError(string fieldLabel, NetSuiteConfig config)
    {
        var errorMessage = $"Missing or empty required field(s): {fieldLabel}";
        Logger.Error(errorMessage);
        await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, errorMessage);
        return new { Error = errorMessage };
    }

    private async Task<string> GetNetSuiteSubsidiary(NetSuiteConfig config)
    {
        var subsidiary = await context.NetSuiteMappings
            .Where(x => x.NetSuiteConfigId == config.Id)
            .Where(x => x.NetSuiteField == "subsidiary")
            .Select(x => x.DefaultValue)
            .FirstOrDefaultAsync();

        if (subsidiary == null)
        {
            await HandleMissingFieldError(config.SiteId, "subsidiary", "lead");
        }

        return subsidiary;
    }

    private async Task HandleMissingFieldError(int siteId, string field, string entity)
    {
        await _integrationLogger.LogExecutionMessageAsync(siteId, _integrationType, $"NetSuite {field} missing - create a row for {field} in the NetSuite {entity} and provide a default value");
        throw new Exception($"NetSuite {field} missing - create a row for {field} in the NetSuite {entity} and provide a default value");
    }

    public async Task<object> NetSuiteAddRecordFromMessaging(NetSuiteConfig config, dynamic data, string recordType)
    {
        object result;
        string httpMethod = (string)data?.payloadType;

        switch (recordType)
        {
            case "Customer":
            case "Contact":
                result = await CreateNetSuiteCustomer(config, null, data, recordType, isPerson: true);
                break;
            case "Lead":
            case "Prospect":
                if (httpMethod == "Patch")
                    result = await CreateNetSuiteCustomer(config, null, data, recordType, HttpMethod.Patch, isPerson: true);

                else
                    result = await CreateNetSuiteLeadOrProspect(config, null, data, recordType, isPerson: true);

                break;
            case "Account":
                result = await CreateNetSuiteAccount(config, null, data, recordType, payloadType: (httpMethod == "Patch" ? HttpMethod.Patch : null));
                break;
            case "SupportCase":
                //result = await CreateNetSuiteSupportCase(config, null, data, recordType);
                result = null;
                break;
            case "SalesOrder":
                //result = await CreateNetSuiteSalesOrder(config, null, data);
                result = null;
                break;

            default:
                throw new ArgumentException($"Unsupported record type: {recordType}");
        }

        return result;
    }

    public async Task<object> GetNetSuiteTransactionsRecord(NetSuiteConfig config, dynamic data, string recordType)
    {
        try
        {
            return await FetchNetSuiteRecordAsync(config, data, recordType);
        }
        catch (Exception e)
        {
            Logger.Error($"Error fetching the transaction record: {e}");
            NetSuiteApiLogger.LogError(config, "workflow/get-transaction", HttpMethod.Get, recordType, e, data);
            await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
            return e;
        }
    }

    public async Task<object> GetNetSuiteProductsRecord(NetSuiteConfig config, dynamic data, string recordType)
    {
        try
        {
            return await FetchNetSuiteRecordAsync(config, data, recordType);
        }
        catch (Exception e)
        {
            Logger.Error($"Error fetching the product details: {e}");
            NetSuiteApiLogger.LogError(config, "workflow/get-product", HttpMethod.Get, recordType, e, data);
            await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
            return e;
        }
    }

    private async Task<object> FetchNetSuiteRecordAsync(NetSuiteConfig config, dynamic data, string recordType)
    {
        var fields = new Dictionary<string, object>();
        var result = new Dictionary<string, object>();

        var selectFields = netSuiteSearchService.GetNetSuiteShowInSearchResults(config, new List<string> { recordType });
        var searchFields = netSuiteSearchService.GetNetSuiteSearchFields(config, recordType);

        foreach (var field in searchFields)
        {
            if (data[field] == null)
                return new { Message = $"Missing required search field '{field}' in the provided data." };

            var fieldValue = data[field]?.ToString();
            if (!string.IsNullOrEmpty(fieldValue))
            {
                fields[field] = fieldValue;
            }
        }

        string whereAlias = string.Empty;
        var ipAliasKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        { "price", "currencypage", "pricelevel", "pricelevelname" };

        string selectColumn;
        if (recordType.Equals("products", StringComparison.OrdinalIgnoreCase))
        {
            if (fields.Keys.Any(k => ipAliasKeys.Contains(k)))
                whereAlias = "ip";
            else
                whereAlias = "i";

            selectColumn = string.Join(", ", selectFields[recordType].Select(col =>
                ipAliasKeys.Contains(col) ? $"ip.{col}" : $"i.{col}"
            ));
        }
        else
        {
            selectColumn = string.Join(", ", selectFields[recordType]);
        }

        var whereCondition = BuildWhereCondition(fields, whereAlias);
        var query = BuildQuery(recordType, selectColumn, whereCondition);

        dynamic json = await netSuiteApi.ExecuteQueryAsync<object>(config, query);
        result.Add(recordType, json.items);

        return result;
    }

    private string BuildQuery(string recordType, string columns, string whereCondition)
    {
        switch (recordType.ToLower())
        {
            case "transaction":
                return $"SELECT {columns} FROM {recordType} {whereCondition} ORDER BY createddate";

            case "products":
                return $"SELECT {columns} " +
                       $"FROM item i " +
                       $"JOIN itemprice ip ON ip.item = i.id " +
                       $"{whereCondition}";

            default:
                return $"SELECT * FROM {recordType} {whereCondition}";
        }
    }

    public async Task<object> GetNetSuiteReturnAuthorization(NetSuiteConfig config, dynamic data, string recordType, string id = "")
    {
        try
        {
            var endpoint = string.IsNullOrEmpty(id) ? recordType : $"{recordType}/{id}";

            var result = await netSuiteApi.ExecuteRestAsync(config, null, endpoint, HttpMethod.Get);

            return result;
        }
        catch (Exception e)
        {
            Logger.Error($"Error getting NetSuite Return Authorization: {e}");
            NetSuiteApiLogger.LogError(config, $"workflow/returnauthorization/{id}", HttpMethod.Get, recordType, e, data);
            await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
            return e;
        }
    }

    public async Task<object> CreateNetSuiteReturnAuthorization(NetSuiteConfig config, Conversation conversation, dynamic data, string recordType, HttpMethod payloadType = null)
    {
        var fields = new Dictionary<string, object>();
        var accountFields = netSuiteUtils.GetCreateFields(config, recordType);

        foreach (var field in accountFields)
        {
            var fieldValue = await GetFieldFinalValue(field.Name, field.Value, data, conversation, config, field.Control);
            if (fieldValue != null && !string.IsNullOrEmpty(fieldValue.ToString()))
            {
                fields[field.Name] = fieldValue;
            }
        }

        string[] requiredFields = new[] { "entity:id", "custbody_end_user:id", "custbody_order_type:id", "item:items:item:id", "item:items:amount" };

        var validationResult = await ValidateRequiredFieldsAsync(fields, requiredFields, config);
        if (validationResult != null)
            return validationResult;

        if (payloadType == HttpMethod.Patch)
        {
            try
            {
                var id = data?.id;
                if (id != null && !fields.ContainsKey("id"))
                {
                    fields["id"] = id;
                }
            }
            catch (Exception Ex)
            {
            }
        }

        var allowedKeys = new HashSet<string>(accountFields.Select(f => f.Name), StringComparer.OrdinalIgnoreCase);
        var filteredFields = fields
            .Where(kvp => allowedKeys.Contains(kvp.Key))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

        var targetType = typeof(NetsuiteReturnAuthorizationFields);
        var payload = BuildObjectFromFields(targetType, filteredFields);

        var payloadDict = JsonConvert.DeserializeObject<Dictionary<string, object>>(
            JsonConvert.SerializeObject(
                BuildObjectFromFields(
                    typeof(NetsuiteReturnAuthorizationFields),
                    filteredFields
                    ),
                new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    DefaultValueHandling = DefaultValueHandling.Ignore
                }
            )
        );

        try
        {
            var searchResult = await netSuiteApi.ExecuteRestAsync(config, payloadDict, recordType, payloadType);
            return searchResult;
        }
        catch (Exception e)
        {
            Logger.Error($"Error creating NetSuite Return Authorization: {e}");
            NetSuiteApiLogger.LogError(config, "workflow/returnauthorization", payloadType ?? HttpMethod.Post, recordType, e, filteredFields);
            await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
            return e;
        }
    }

    private object BuildObjectFromFields(Type targetType, Dictionary<string, object> fields, string prefix = null)
    {
        var obj = Activator.CreateInstance(targetType);

        foreach (var prop in targetType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.GetIndexParameters().Length == 0))
        {
            var propName = char.ToLowerInvariant(prop.Name[0]) + prop.Name.Substring(1);
            var fullName = string.IsNullOrEmpty(prefix) ? propName : $"{prefix}:{propName}";

            var matchingKeys = fields.Keys.Where(k => k == fullName || k.StartsWith(fullName + ":", StringComparison.OrdinalIgnoreCase)).ToList();
            if (!matchingKeys.Any()) continue;

            var propType = prop.PropertyType;

            if (propType == typeof(NetSuiteRef))
            {
                if (fields.TryGetValue(fullName + ":id", out var value))
                {
                    prop.SetValue(obj, new NetSuiteRef { id = value.ToString() });
                }
            }
            else if (propType == typeof(NetSuiteAddress))
            {
                var nested = BuildObjectFromFields(typeof(NetSuiteAddress), fields, fullName);
                prop.SetValue(obj, nested);
            }
            else if (propType == typeof(Item))
            {
                var itemObj = new Item { items = new List<Items>() };

                var itemKeys = fields.Keys.Where(k => k.StartsWith(fullName + ":items:", StringComparison.OrdinalIgnoreCase)).ToList();
                if (itemKeys.Any())
                {
                    var itemEntry = BuildObjectFromFields(typeof(Items), fields, fullName + ":items");
                    itemObj.items.Add((Items)itemEntry);
                }
                else if (fields.TryGetValue(fullName, out var value))
                {
                    itemObj.items.Add(new Items
                    {
                        item = new NetSuiteRef { id = value.ToString() }
                    });
                }

                prop.SetValue(obj, itemObj);
            }
            else if (propType == typeof(EstimateItem))
            {
                var itemObj = new EstimateItem { items = new List<EstimateLineItem>() };

                var itemKeys = fields.Keys.Where(k => k.StartsWith(fullName + ":items:", StringComparison.OrdinalIgnoreCase)).ToList();
                if (itemKeys.Any())
                {
                    var itemEntry = BuildObjectFromFields(typeof(EstimateLineItem), fields, fullName + ":items");
                    itemObj.items.Add((EstimateLineItem)itemEntry);
                }
                else if (fields.TryGetValue(fullName, out var value))
                {
                    itemObj.items.Add(new EstimateLineItem
                    {
                        item = new ItemRef { id = int.Parse(value.ToString()) }
                    });
                }

                prop.SetValue(obj, itemObj);
            }
            else if (!propType.IsPrimitive &&
                     propType != typeof(string) &&
                     propType != typeof(DateTime) &&
                     !propType.IsEnum &&
                     propType.Namespace != "System")
            {
                var nested = BuildObjectFromFields(propType, fields, fullName);
                prop.SetValue(obj, nested);
            }
            else
            {
                if (fields.TryGetValue(fullName, out var value))
                {
                    object converted = Convert.ChangeType(value, propType);
                    prop.SetValue(obj, converted);
                }
            }
        }

        return obj;
    }

    public async Task<object> DeleteRecordAsync(NetSuiteConfig config, string id, string recordType, HttpMethod method)
    {
        try
        {
            var endpoint = string.IsNullOrEmpty(id) ? recordType : $"{recordType}/{id}";
            var result = await netSuiteApi.ExecuteRestAsync(config, null, endpoint, HttpMethod.Get);

            return result;
        }
        catch (Exception e)
        {
            Logger.Error($"Error deleting NetSuite Return Authorization: {e}");
            NetSuiteApiLogger.LogError(config, $"workflow/delete/{recordType}/{id}", method, recordType, e);
            await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
            return e;
        }
    }

    public async Task<object> GetNetSuiteEstimate(NetSuiteConfig config, dynamic data, string recordType, string id = "")
    {
        try
        {
            var endpoint = string.IsNullOrEmpty(id) ? recordType : $"{recordType}/{id}";

            var result = await netSuiteApi.ExecuteRestAsync(config, null, endpoint, HttpMethod.Get);

            return result;
        }
        catch (Exception e)
        {
            Logger.Error($"Error getting NetSuite Estimate: {e}");
            NetSuiteApiLogger.LogError(config, $"workflow/estimate/{id}", HttpMethod.Get, recordType, e, data);
            await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
            return e;
        }
    }

    public async Task<object> CreateNetSuiteEstimate(NetSuiteConfig config, Conversation conversation, dynamic data, string recordType, HttpMethod payloadType = null)
    {
        var fields = new Dictionary<string, object>();
        var estimateFields = netSuiteUtils.GetCreateFields(config, recordType);

        foreach (var field in estimateFields)
        {
            var fieldValue = await GetFieldFinalValue(field.Name, field.Value, data, conversation, config, field.Control);
            if (fieldValue != null && !string.IsNullOrEmpty(fieldValue.ToString()))
            {
                fields[field.Name] = fieldValue;
            }
        }

        var requiredFields = new[] { "entity", "custbody_end_user", "custbody_order_type", "item:items:item:id" };

        var validationResult = await ValidateRequiredFieldsAsync(fields, requiredFields, config);
        if (validationResult != null)
            return validationResult;

        var allowedKeys = new HashSet<string>(estimateFields.Select(f => f.Name), StringComparer.OrdinalIgnoreCase);
        var filteredFields = fields
            .Where(kvp => allowedKeys.Contains(kvp.Key))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

        // Transform simple id fields for Estimate (e.g., "entity" -> "entity:id")
        var transformedFields = new Dictionary<string, object>();
        var simpleIdFields = new[] { "entity", "custbody_end_user", "custbody_order_type" };

        foreach (var kvp in filteredFields)
        {
            if (simpleIdFields.Contains(kvp.Key, StringComparer.OrdinalIgnoreCase) &&
                !filteredFields.Keys.Any(k => k.StartsWith(kvp.Key + ":", StringComparison.OrdinalIgnoreCase)))
            {
                // Transform "entity": "123" to "entity:id": "123"
                transformedFields[kvp.Key + ":id"] = kvp.Value;
            }
            else
            {
                transformedFields[kvp.Key] = kvp.Value;
            }
        }

        var targetType = typeof(NetsuiteEstimateFields);
        var payload = BuildObjectFromFields(targetType, transformedFields);

        var payloadDict = JsonConvert.DeserializeObject<Dictionary<string, object>>(
            JsonConvert.SerializeObject(
                BuildObjectFromFields(
                    typeof(NetsuiteEstimateFields),
                    transformedFields
                    ),
                new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    DefaultValueHandling = DefaultValueHandling.Ignore
                }
            )
        );

        try
        {
            var searchResult =
                await netSuiteApi.ExecuteRestAsync(config, payloadDict, recordType, payloadType);
            return searchResult;
        }
        catch (Exception e)
        {
            Logger.Error($"Error creating NetSuite Estimate {e}");
            await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
            return e;
        }
    }
}