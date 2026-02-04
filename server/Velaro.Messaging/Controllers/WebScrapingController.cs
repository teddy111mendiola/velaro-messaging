using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;
using Velaro.Shared;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class WebScrapingController(MessagingContext messagingContext, IPythonService pythonService, IFileStorageService fileStorageService, IVirusScanner virusScanner) : ClientControllerBase
    {
        [HttpPost("RunPythonScript")]
        public async Task<IActionResult> RunPythonScript()
        {
            var pythonOutput = await pythonService.RunPythonScriptLocal(Environment.GetEnvironmentVariable("WEB_SCRAPER_SCRIPT_PATH_LOCAL"), null);
            var formattedOutput = pythonService.RemoveMarkupTags(pythonOutput);
            return Ok(formattedOutput);
        }

        [HttpPost("WebCrawl")]
        public async Task<IActionResult> WebCrawl(WebCrawlingParameters webCrawlingParameters)
        {
            var formattedParameters = pythonService.FormatCrawlingParameters(webCrawlingParameters);
            await pythonService.RunPythonScriptOnAzureVMAsync(AppSettings.CrawlerScriptDir, formattedParameters);
            var webScrapeResult = await fileStorageService.GetJsonFromBlobAsync<List<WebCrawlingResult>>("crawltemp", webCrawlingParameters.Name + ".json");
            var webTrainingDetail = new WebTrainingDetail()
            {
                Name = webCrawlingParameters.Name,
                Urls = webCrawlingParameters.Urls,
                SiteId = SiteId
            };
            await messagingContext.AddAsync(webTrainingDetail);
            await messagingContext.SaveChangesAsync();
            return Ok(webScrapeResult);
        }

        [HttpPost("SaveResults")]
        public async Task<IActionResult> SaveResults(WebScrapingList webCrawlingResults)
        {
            var result = JsonConvert.SerializeObject(webCrawlingResults.WebCrawlingResults);
            var stream = new MemoryStream();
            var writer = new StreamWriter(stream);
            writer.Write(result);
            writer.Flush();
            stream.Position = 0;

            // Generate unique filename
            var baseFileName = webCrawlingResults.CrawlName + "_Result";
            var fileName = await fileStorageService.GetUniqueFileNameAsync(baseFileName, ".json", SiteId);
    
            var file = new FormFile(stream, 0, (int)stream.Length, fileName, fileName);

            var virusScanResult = await virusScanner.ScanAsync(stream);

            if (virusScanResult is AntiVirusResult.Clean or AntiVirusResult.Unknown)
            {
                await fileStorageService.UploadAsync(SiteId, fileName, stream, "AI");
            }
            return Ok(result);
        }
    }
    
    public class WebCrawlingParameters
    {
        public int CrawlDepth { get; set; }
        public int MaxPages { get; set; }
        public bool IncludeExternalLinks { get; set; }
        public string ExcludedCssSelector { get; set; }
        public bool AICrawl { get; set; }
        public string AICrawlPrompt { get; set; }
        public int CrawlResultDelay { get; set; }
        public string CrawlUrlExclusion { get; set; }
        public string CrawlUrlFilter { get; set; }
        public string Name { get; set; }
        public List<string> Urls { get; set; }
    }

    public class WebScrapingList
    {
        public string CrawlName { get; set; }
        public List<WebCrawlingResult> WebCrawlingResults { get; set; }
    }
    public class WebCrawlingResult
    {
        [JsonPropertyName("url")]
        public string Url { get; set; }
        [JsonPropertyName("success")]
        public bool Success { get; set; }
        [JsonPropertyName("content")]
        public string Content { get; set; }
    }
}