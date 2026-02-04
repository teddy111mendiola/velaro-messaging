using System;
using System.Collections.Generic;
using System.Reflection;
using Accela.Models;
using Velaro.Messaging.Data.Context;
namespace Velaro.Messaging.Services.CRM.Accela
{
    public interface IAccelaUtils
    {
        Type GetScopeTypeOf(string scopeType);
        List<string> GetAccelaFields(string scopeType);
    }

    public class AccelaUtils(MessagingContext context) : IAccelaUtils
    {
        private readonly MessagingContext _context = context;

        public Type GetScopeTypeOf(string scopeType)
        {
            return scopeType.ToLower() switch
            {
                "records" => typeof(AccelaCivicRecordRequest),
                "contacts" => typeof(AccelaCivicContactRequest),
                _ => typeof(AccelaCivicRecordRequest)
            };
        }

        public List<string> GetAccelaFields(string scopeType)
        {
            var type = GetScopeTypeOf(scopeType);
            var result = new List<string>();

            foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var propType = prop.PropertyType;
                var propName = char.ToLowerInvariant(prop.Name[0]) + prop.Name.Substring(1);

                if (propType.IsGenericType && propType.GetGenericTypeDefinition() == typeof(List<>))
                {
                    var innerType = propType.GetGenericArguments()[0];
                    foreach (var innerProp in innerType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                    {
                        var innerName = char.ToLowerInvariant(innerProp.Name[0]) + innerProp.Name.Substring(1);
                        result.Add($"{propName}:{innerName}");
                    }
                }
                else if (!propType.IsPrimitive &&
                         propType != typeof(string) &&
                         !propType.IsEnum &&
                         propType.Namespace != "System")
                {
                    foreach (var innerProp in propType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                    {
                        var innerName = char.ToLowerInvariant(innerProp.Name[0]) + innerProp.Name.Substring(1);
                        result.Add($"{propName}:{innerName}");
                    }
                }
                else
                {
                    result.Add(propName);
                }
            }

            return result;
        }
    }
}
