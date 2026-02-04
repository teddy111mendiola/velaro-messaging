using System;
using System.Threading.Tasks;
using StackExchange.Redis;
using Velaro.Messaging.Data.Context;
using Velaro.Shared;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services
{
    public class HealthCheckService(MessagingContext context)
    {
        private readonly ILoggingService _logger = new LoggingService<HealthCheckService>();

        public async Task<bool> CheckRedisAsync()
        {
            try
            {
                var options = ConfigurationOptions.Parse(AppSettings.RedisConnection);
                options.ConnectTimeout = 5000;
                var connection = await ConnectionMultiplexer.ConnectAsync(options).ConfigureAwait(false);
                connection.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                _logger.Exception(ex);
                return false;
            }
        }

        public async Task<bool> CheckSqlAsync()
        {
            return await context.Database.CanConnectAsync().ConfigureAwait(false);
        }
    }
}