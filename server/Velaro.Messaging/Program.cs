using System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog.Web;
using Velaro.Shared;
using Velaro.Shared.Configuration;
using Velaro.Shared.Services;

namespace Velaro.Messaging
{
    public class Program
    {
        private static readonly ILoggingService Logger = new LoggingService<Program>();
        public static int Main(string[] args)
        {
            LogConfiguration.Initialize();

            try
            {
                Logger.Info("Starting web host");
                AppSettings.ExternalConfiguration.StartMonitor();
                CreateHostBuilder(args).Build().Run();
                return 0;
            }
            catch (Exception ex)
            {
                Logger.Fatal(new Exception("Host terminated unexpectedly", ex));
                return 1;
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureLogging(log => log.ClearProviders())
                .UseNLog()
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}