using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Integrations.Netsuite;
using Velaro.Messaging.Services.Workflows;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Services.CRM.NetSuite
{
    public interface INetSuiteUtils
    {
        string GetMappedRecordType(string recordType);
        string GetMappedDisplayField(string fieldName);
        Dictionary<string, object> GetSearchFieldsFromConfig(NetSuiteConfig config,
            JObject receivedFields, string recordType);
        List<NewWorkflowProp> GetFieldsToShowInSearchResults(NetSuiteConfig config, dynamic searchResponse, string recordType);
        Type GetTypeForRecordType(string recordType);
        List<string> GetFields(string recordType);
        List<NetSuiteCreateField> GetCreateFields(NetSuiteConfig config, string recordType);
        Task<Conversation> GetConversation(string jobid);
        List<string> ExtractIdsFromItem(object result);
        List<string> GetAllUsedForSearchFields(NetSuiteConfig config, string recordType);
    }

    public class NetSuiteUtils(MessagingContext context) : INetSuiteUtils
    {
        private readonly MessagingContext _context = context;

        public string GetMappedRecordType(string recordType)
        {
            return recordType.ToLower() switch
            {
                "ticket" => "supportcase",
                "order" => "salesorder",
                _ => recordType
            };
        }

        public string GetMappedDisplayField(string fieldName)
        {
            return fieldName.ToLower() switch
            {
                "entity" => "CUSTOMER",
                "item" => "Item",
                "custbody_end_user" => "End User",
                "custbody_order_type" => "Order Type",
                "startdate" => "Start Date",
                "title" => "Subject",
                "company" => "Company",
                "companyname" => "Company Name",
                "subsidiary" => "Subsidiary",
                "firstname" => "Firstname",
                "lastname" => "Lastname",
                "acctname" => "Name",
                "acctnumber" => "Number",
                "currency" => "Currency",
                "amount" => "Amount",
                _ => fieldName
            };
        }

        public Dictionary<string, object> GetSearchFieldsFromConfig(NetSuiteConfig config,
            JObject receivedFields, string recordType)
        {
            var searchFields = _context.NetSuiteMappings
                .Where(x => x.NetSuiteConfigId == config.Id)
                .Where(x => x.RecordType == recordType)
                .Where(x => x.UsedForSearching)
                .Select(x => x.NetSuiteField)
                .ToList();

            var filteredFields = receivedFields.Properties()
                .Where(prop => searchFields.Contains(prop.Name)) // Filter by keys in searchFields
                .ToDictionary(prop => prop.Name, prop => (object)prop.Value);

            return new Dictionary<string, object>(filteredFields);
        }

        public List<string> GetAllUsedForSearchFields(NetSuiteConfig config, string recordType)
        {
            var searchFields = _context.NetSuiteMappings
                .Where(x => x.NetSuiteConfigId == config.Id)
                .Where(x => x.RecordType == recordType)
                .Where(x => x.UsedForSearching)
                .Select(x => x.NetSuiteField)
                .ToList();


            return new List<string>(searchFields);
        }

        //public List<NewWorkflowProp> GetFieldsToShowInSearchResults(NetSuiteConfig config, dynamic searchResponse, string recordType)
        //{
        //    // Get the list of fields to show in the search results
        //    var showInSearchFields = _context.NetSuiteMappings
        //        .Where(x => x.NetSuiteConfigId == config.Id)
        //        .Where(x => x.ShowInSearch)
        //        .Where(x => x.RecordType == recordType)
        //        .Select(x => x.NetSuiteField)
        //        .ToList();

        //    var workflowProps = new List<NewWorkflowProp>();

        //    // Iterate through items in the search response
        //    foreach (var item in searchResponse.items)
        //    {
        //        var itemObject = item as JObject; // Cast item to JObject for property access
        //        if (itemObject == null) continue;

        //        foreach (var field in showInSearchFields)
        //        {
        //            string fieldName = field;
        //            if (field == "orderstatus") fieldName = "status";

        //            if (recordType.ToLower() == "supportcase" && field == "createddate")
        //                fieldName = "datecreated";

        //            // Check if the field exists in the JObject and add it to the list
        //            if (itemObject.TryGetValue(fieldName, out var value))
        //            {
        //                var workflowProp = new NewWorkflowProp
        //                {
        //                    SaveAsWorkflowProp = true,
        //                    Name = field,
        //                    Value = GetMappedStatusValue(fieldName, value?.ToString()) // Convert value to a string if it's not null
        //                };
        //                workflowProps.Add(workflowProp);
        //            }
        //        }
        //    }

        //    return workflowProps;
        //}

        public List<NewWorkflowProp> GetFieldsToShowInSearchResults(NetSuiteConfig config, dynamic searchResponse, string recordType)
        {
            var showInSearchFields = _context.NetSuiteMappings
                .Where(x => x.NetSuiteConfigId == config.Id)
                .Where(x => x.ShowInSearch)
                .Where(x => x.RecordType == recordType)
                .Select(x => x.NetSuiteField)
                .ToList();

            var workflowProps = new List<NewWorkflowProp>();

            // 🔹 Normalize response to a list
            IEnumerable<JObject> items;

            if (searchResponse.items != null)
            {
                var itemsArray = searchResponse.items as JArray;

                items = itemsArray != null
                    ? itemsArray.OfType<JObject>()
                    : Enumerable.Empty<JObject>();
            }
            else
            {
                items = new List<JObject> { searchResponse as JObject };
            }

            foreach (var itemObject in items)
            {
                if (itemObject == null) continue;

                foreach (var field in showInSearchFields)
                {
                    string fieldName = field;

                    if (field == "orderstatus") fieldName = "status";
                    if (recordType.ToLower() == "supportcase" && field == "createddate")
                        fieldName = "datecreated";

                    // 🔹 SPECIAL HANDLING FOR item fields
                    if (field.StartsWith("item:"))
                    {
                        var itemToken = itemObject["item"] as JObject;
                        if (itemToken == null) continue;

                        if (field == "item:item" && itemToken["id"] != null)
                        {
                            workflowProps.Add(new NewWorkflowProp
                            {
                                SaveAsWorkflowProp = true,
                                Name = field,
                                Value = itemToken["id"].ToString()
                            });
                        }

                        if (field == "item:description" && itemToken["refName"] != null)
                        {
                            workflowProps.Add(new NewWorkflowProp
                            {
                                SaveAsWorkflowProp = true,
                                Name = field,
                                Value = itemToken["refName"].ToString()
                            });
                        }

                        continue;
                    }

                    // 🔹 Normal flat field handling
                    if (itemObject.TryGetValue(fieldName, out var value))
                    {
                        workflowProps.Add(new NewWorkflowProp
                        {
                            SaveAsWorkflowProp = true,
                            Name = field,
                            Value = GetMappedStatusValue(fieldName, value?.ToString())
                        });
                    }
                }
            }

            return workflowProps;
        }

        private string GetMappedStatusValue(string fieldName, string value)
        {
            var statusMapping = new Dictionary<string, string>
            {
                { "A", "Pending Approval" },
                { "B", "Pending Fulfillment" },
                { "C", "Cancelled" },
                { "D", "Partially Fulfilled" },
                { "E", "Pending Billing" },
                { "F", "Fully Billed" },
                { "G", "Closed" },
                { "H", "Pending Billing/Partially Fulfilled" }
            };

            // If the field is "status", replace its letter value with its meaning
            if (fieldName == "status" && statusMapping.TryGetValue(value, out string statusMeaning))
            {
                return statusMeaning;
            }

            return value; // Return original value if no mapping is found
        }

        public Type GetTypeForRecordType(string recordType)
        {
            if (string.IsNullOrWhiteSpace(recordType))
                return typeof(NetsuiteTransactionFields);

            return recordType.ToLower() switch
            {
                "transactions" => typeof(NetsuiteTransactionFields),
                "products" => typeof(NetsuiteProductFields),
                "returnauthorization" => typeof(NetsuiteReturnAuthorizationFields),
                _ => typeof(NetsuiteTransactionFields)
            };
        }

        public List<string> GetFields(string recordType)
        {
            var type = GetTypeForRecordType(recordType);
            var result = new List<string>();

            if (type == typeof(NetsuiteReturnAuthorizationFields))
            {
                foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    AddPropertyFields(result, prop, prefix: null);
                }
            }
            else
            {
                foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    var name = prop.Name;
                    if (!string.IsNullOrEmpty(name))
                    {
                        var lowercaseStart = char.ToLowerInvariant(name[0]) + name.Substring(1);
                        result.Add(lowercaseStart);
                    }
                }
            }

            return result;
        }

        private void AddPropertyFields(List<string> result, System.Reflection.PropertyInfo prop, string prefix)
        {
            var propType = prop.PropertyType;
            var propName = char.ToLowerInvariant(prop.Name[0]) + prop.Name.Substring(1);
            var fullName = string.IsNullOrEmpty(prefix) ? propName : $"{prefix}:{propName}";

            // If it's a List<T>, go inside T
            if (propType.IsGenericType && propType.GetGenericTypeDefinition() == typeof(List<>))
            {
                var innerType = propType.GetGenericArguments()[0];
                foreach (var innerProp in innerType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    AddPropertyFields(result, innerProp, fullName);
                }
            }
            // If it's a complex type (not primitive/string/enum/system)
            else if (!propType.IsPrimitive &&
                     propType != typeof(string) &&
                     !propType.IsEnum &&
                     propType.Namespace != "System")
            {
                foreach (var innerProp in propType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    AddPropertyFields(result, innerProp, fullName);
                }
            }
            else
            {
                // Base case: simple property
                result.Add(fullName);
            }
        }


        public List<NetSuiteCreateField> GetCreateFields(NetSuiteConfig config, string recordType)
        {
            return context.NetSuiteMappings
                .Where(x => x.NetSuiteConfigId == config.Id)
                .Where(x => x.RecordType == recordType)
                .Where(x => x.Create)
                .Where(x => x.DefaultValue != null)
                .Select(x => new NetSuiteCreateField { Name = x.NetSuiteField, Value = x.DefaultValue, Control = x.Control })
                .ToList();
        }

        public async Task<Conversation> GetConversation(string jobid)
        {
            return await (from c in context.Conversations
                          join wj in context.WorkflowJobs on c.Id equals wj.ConversationBaseId
                          where wj.Id == jobid
                          select c)
               .Include(x => x.Contact)
               .Include(x => x.Team)
               .Include(x => x.Attributes)
               .FirstOrDefaultAsync();
        }

        public List<string> ExtractIdsFromItem(object result)
        {
            var jsonObj = JObject.FromObject(result);

            var ids = ((IEnumerable<JToken>)jsonObj["items"] ?? Enumerable.Empty<JToken>())
                .Select(i => i["id"]?.ToString())
                .Where(id => !string.IsNullOrEmpty(id))
                .ToList();

            return ids ?? new List<string>();
        }
    }
}
