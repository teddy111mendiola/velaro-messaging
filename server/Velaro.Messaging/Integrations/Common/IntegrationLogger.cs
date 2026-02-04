using System;
using System.Threading.Tasks;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Integrations.Common
{
    public class IntegrationLogger(MessagingContext context)
    {
        public async Task LogExecutionMessageAsync(int siteId, string integrationType, string log, string requestInformation = "")
        {
            if (requestInformation == null)
            {
                throw new ArgumentNullException(nameof(requestInformation));
            }

            if (log == null)
            {
                throw new ArgumentNullException(nameof(log));
            }

            var message = new IntegrationLog
            {
                Integration = integrationType,
                Message = log,
                TenantId = siteId,
                AdditionalInfo = requestInformation,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await context.IntegrationLogs.AddAsync(message);
            await context.SaveChangesAsync();
        }
    }
}