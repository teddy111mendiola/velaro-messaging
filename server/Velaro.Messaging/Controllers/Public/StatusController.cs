using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Services;
using Velaro.Messaging.Utilities;
using Velaro.Shared;

namespace Velaro.Messaging.Controllers.Public
{
    [Route("[controller]")]
    public class StatusController(HealthCheckService healthCheckService) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var redisGood = await healthCheckService.CheckRedisAsync();
            var sqlGood = await healthCheckService.CheckSqlAsync();
            ViewBag.RedisStatus = redisGood ? "Success" : "Failed";
            ViewBag.SqlStatus = sqlGood ? "Success" : "Failed";
            ViewBag.ServerName = Environment.MachineName;
            ViewBag.Status = redisGood && sqlGood ? "Online" : "Offline";
            ViewBag.BuildNumber = VersionHelper.GetAssemblyVersion();
            
            bool.TryParse(AppSettings.HangfireEnabled, out var hangfireEnabled);
            ViewBag.HangfireEnabled = hangfireEnabled;
            return View();
        }
    }
}