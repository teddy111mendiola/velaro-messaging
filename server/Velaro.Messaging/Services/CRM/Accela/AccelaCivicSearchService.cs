using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Velaro.Messaging.Controllers.Accela;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Integrations.Common;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services.CRM.Accela
{
    public interface IAccelaCivicSearchService
    {
        Task<object> SearchContactAsync(AccelaCivicConfig config, dynamic data, HttpMethod method, string type);
    }

    public class AccelaCivicSearchService(IAccelaCivicApi accelaApi, MessagingContext context) : IAccelaCivicSearchService
    {
        private readonly IntegrationLogger _integrationLogger = new(context);
        private static readonly ILoggingService Logger = new LoggingService<AccelaCivicWorkflowController>();
        private readonly string integrationType = "AccelaCivic";

        public async Task<object> SearchContactAsync(AccelaCivicConfig config, dynamic data, HttpMethod method, string type)
        {
            try
            {
                var request = new JObject();

                foreach (JProperty prop in JObject.FromObject(data).Properties())
                {
                    if (!string.Equals(prop.Name, "clientId", StringComparison.OrdinalIgnoreCase))
                    {
                        request[prop.Name] = prop.Value;
                    }
                }
                var json = request.ToString(Formatting.Indented);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, integrationType, "Search:Request", json);

                string endpoint = $"search/{type}";
                var responseObject = await accelaApi.ExecuteAsync(config, request, endpoint, method);

                var resp = JsonConvert.SerializeObject(responseObject, Formatting.Indented);
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, integrationType, "Create:Response", resp);

                return resp;
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                throw;
            }
        }

    }
}
