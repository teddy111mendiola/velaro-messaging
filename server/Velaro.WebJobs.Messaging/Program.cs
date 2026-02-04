using System;
using System.Threading.Tasks;
using Microsoft.Azure.WebJobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Logic.Rules.TriggerRules;
using Velaro.Messaging.Logic.Rules;
using Velaro.Messaging.Services;
using Velaro.Shared;
using Velaro.Messaging.Utilities.Models;

namespace Velaro.WebJobs.Messaging
{
    class Program
    {
        static async Task Main()
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            var builder = new HostBuilder();

            builder.UseEnvironment(env);
            builder.ConfigureServices(services =>
            {
                services.AddHttpClient();
                services.AddSingleton<IConnectionMultiplexer>(sp =>
                {
                    var configuration = ConfigurationOptions.Parse(AppSettings.RedisConnection, true);
                    return ConnectionMultiplexer.Connect(configuration);
                });
                services.AddSingleton<Velaro.Messaging.Cache.RedisCache>();
                services.AddSingleton<Velaro.Messaging.Cache.MemoryCache>();
                services.AddSingleton<Velaro.Messaging.Cache.AppCache>();
                services.AddTransient<RuleService>();
                services.AddDbContext<MessagingContext>(options =>
                {
                    options.UseSqlServer(AppSettings.ReadWriteConnectionString,
                        sqlServerOptions => sqlServerOptions.EnableRetryOnFailure());
                });

                services.AddHttpContextAccessor();
                services.AddScoped<HttpRequestData>();
                services.AddTransient<ExpressionEvaluator>();
                services.AddTransient<TriggerRuleRunner>();
            });
            builder.ConfigureWebJobs(b =>
            {
                if (env == "Development")
                {
                    b.UseHostId(Environment.UserName.ToLower());
                }

                b.AddAzureStorageCoreServices();
                b.AddTimers();
            });
            builder.ConfigureLogging((context, b) => { b.AddConsole();
                b.SetMinimumLevel(LogLevel.Trace);
            });
            var host = builder.Build();
            using (host)
            {
                await host.RunAsync();
            }
        }
    }
}