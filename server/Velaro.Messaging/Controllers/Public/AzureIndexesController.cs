using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Azure.Search.Documents.Indexes.Models;
using Hangfire;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class AzureIndexesController(
        MessagingContext context,
        IAzureIndexService azureIndexService,
        IFileStorageService fileStorageService,
        IConfiguration configuration)
        : ClientControllerBase
    {
        private static readonly ILoggingService Logger = new LoggingService<AIConfigurationController>();
        private readonly string _scraperApiUrl = configuration["Scraper:ApiUrl"] ?? "http://localhost:8000";
        private readonly string _scraperApiKey = configuration["Scraper:ApiKey"] ?? "";
        
        [HttpGet("List")]
        public async Task<IActionResult> GetIndexListAsync()
        {
            try
            {
                var items = await context.AzureIndexes
                    .AsNoTracking()
                    .Select(x => new AzureIndexDto {                         Id = x.Id,
                        SiteId = x.SiteId,
                        Name = x.Name ?? string.Empty,
                        // If Type is an enum, keep as-is; if string, coalesce:
                        Type = x.Type,
                        SearchSize = x.SearchSize,
                        SemanticSearchEnabled = x.SemanticSearchEnabled })
                    .Where(x => x.SiteId == SiteId)
                    .ToListAsync();

                // Force serialization *inside* the try (debug only)
                var debugPayload = JsonConvert.SerializeObject(items);
                return Content(debugPayload, "application/json"); // removes MVC serializer from the equation
            }
            catch (Exception ex)
            {
                // Return a body so you see it in Network
                return StatusCode(500, new { error = "List failed", ex = ex.Message, stack = ex.StackTrace });
            }
        }

        [HttpPost("EditIndex")]
        public async Task<IActionResult> EditIndexAsync(IndexViewModel indexViewModel)
        {
            // Get Existing Index
            var azureIndexes = await context.AzureIndexes
                .AsNoTracking()
                .Where(x => x.SiteId == SiteId)
                .ToListAsync();
            if (azureIndexes.Count == 0)
            {
                return BadRequest("No Indexes found for this site.");
            }
            
            var index = azureIndexes.SingleOrDefault(x => x.Id == indexViewModel.Id);
            if (index == null)
            {
                return BadRequest("An index could not be found with this id.");
            }
            
            // Modify DB Index
            var updatedIndex = new AzureIndexes()
            {
                Id = indexViewModel.Id,
                SiteId = SiteId,
                Name = indexViewModel.Name,
                Type = indexViewModel.Type,
                SearchSize = indexViewModel.SearchSize,
                SemanticSearchEnabled = indexViewModel.SemanticSearchEnabled
            };
            index = updatedIndex;
            context.AzureIndexes.Update(index);
            await context.SaveChangesAsync();
            

            return Ok(index);
        }

        [HttpPost("CreateIndex")]
        public async Task<IActionResult> CreateIndexAsync(IndexViewModel indexViewModel)
        {
            // Check to see if Index Exists and Check if at Subscription Limit
            var azureIndexes = await context.AzureIndexes
                .AsNoTracking()
                .Where(x => x.SiteId == SiteId)
                .ToListAsync();
            var siteSubscription = await context.Subscriptions
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync();
            if (azureIndexes.Count >= siteSubscription.MaxIndexCount)
            {
                return BadRequest("the maximum index count for this site has been reached.");
            }
            
            // Note: Index is created empty. User must publish scraper jobs to populate it.
            // This allows creating the index structure first, then adding content via "Publish to Index"

            // Create Index in Azure
            var newIndex = await azureIndexService.CreateAzureIndexAsync(indexViewModel.Name.ToLower(),
                indexViewModel.SemanticSearchEnabled);
            if (newIndex == null)
            {
                return BadRequest();
            }

            // Create Indexer and Data Source
            var newIndexer = await azureIndexService.CreateAzureIndexerAsync(indexViewModel.Name.ToLower(), SiteId);
            if (newIndexer == null)
            {
                return BadRequest();
            }

            // Create and Set AzureIndex Info in DB
            var dbIndex = new AzureIndexes()
            {
                SiteId = SiteId,
                Name = indexViewModel.Name,
                Type = AzureIndexType.Vector,
                SearchSize = indexViewModel.SearchSize,
                SemanticSearchEnabled = indexViewModel.SemanticSearchEnabled
            };
            await context.AzureIndexes.AddAsync(dbIndex);
            await context.SaveChangesAsync();

            // Return Index Info
            var indexModel = new IndexViewModel()
            {
                Name = dbIndex.Name,
                SearchSize = dbIndex.SearchSize,
                Type = dbIndex.Type,
                SiteId = SiteId
            };
            return Ok(indexModel);
        }

        [HttpDelete("DeleteIndex/{id}")]
        public async Task<IActionResult> DeleteIndexAsync(int id)
        {
            // Check to see if Index Exists
            var index = await azureIndexService.GetIndex(SiteId, id);
            if (index == null)
            {
                return BadRequest("An index was not found for this site.");
            }
            
            // Check to see if any configs are using this index
            var configs = context.AIConfigurations.Where(x => x.SiteId == SiteId)
                .Where(x => x.IndexName == index.Name);

            if (configs.Count() != 0)
            {
                return BadRequest(
                    "There is an AI Configuration with this index.  Remove this reference first before deleting the index.");
            }

            try
            {
                // Delete Index in Azure
                var result = await azureIndexService.DeleteAzureIndexAsync(index);

                // Remove Index from DB
                context.AzureIndexes.Remove(index);
                await context.SaveChangesAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpPost("QueryIndex")]
        public async Task<IActionResult> QueryIndexAsync(QueryViewModel query)
        {
            var index = await azureIndexService.GetIndex(SiteId, query.IndexId);
            var queryResult = await azureIndexService.QueryIndexAsync(query.Query, index);
            return Ok(queryResult);
        }

        [HttpPost("PublishJob")]
        public async Task<IActionResult> PublishJobToIndexAsync(PublishJobRequest request)
        {
            // Verify index exists
            var index = await azureIndexService.GetIndex(SiteId, request.IndexId);
            if (index == null)
            {
                return BadRequest("Index not found");
            }

            try
            {
                // Call Python scraper API to publish job content
                using var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Add("X-Service-Key", _scraperApiKey);
                httpClient.DefaultRequestHeaders.Add("X-Site-Id", SiteId.ToString());

                var payload = new
                {
                    job_id = request.JobId,
                    index_name = index.Name.ToLower()
                };

                var response = await httpClient.PostAsJsonAsync(
                    $"{_scraperApiUrl}/api/v1/indexes/publish",
                    payload
                );

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    return Ok(result);
                }

                var error = await response.Content.ReadAsStringAsync();
                return BadRequest($"Failed to publish: {error}");
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                return BadRequest($"Error publishing job: {ex.Message}");
            }
        }

        [HttpPost("UnpublishJob")]
        public async Task<IActionResult> UnpublishJobFromIndexAsync(PublishJobRequest request)
        {
            // Verify index exists
            var index = await azureIndexService.GetIndex(SiteId, request.IndexId);
            if (index == null)
            {
                return BadRequest("Index not found");
            }

            try
            {
                // Call Python scraper API to unpublish job content
                using var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Add("X-Service-Key", _scraperApiKey);
                httpClient.DefaultRequestHeaders.Add("X-Site-Id", SiteId.ToString());

                var payload = new
                {
                    job_id = request.JobId,
                    index_name = index.Name.ToLower()
                };

                var response = await httpClient.PostAsJsonAsync(
                    $"{_scraperApiUrl}/api/v1/indexes/unpublish",
                    payload
                );

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    return Ok(result);
                }

                var error = await response.Content.ReadAsStringAsync();
                return BadRequest($"Failed to unpublish: {error}");
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                return BadRequest($"Error unpublishing job: {ex.Message}");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAsync(DeleteAIConfigurationForm form)
        {
            if (form == null)
            {
                return BadRequest();
            }

            var aiConfiguration = await context.AIConfigurations
                .AsNoTracking()
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == form.Id)
                .FirstOrDefaultAsync();

            if (aiConfiguration != null)
            {
                context.Remove(aiConfiguration);
                await context.SaveChangesAsync();
            }

            return Ok("");
        }
    }

    public class DeleteAIConfigurationForm
    {
        public int Id { get; set; }
    }

    public class QueryViewModel
    {
        public int IndexId { get; set; }
        public string IndexName { get; set; }
        public string Query { get; set; }
    }

    public class IndexViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int SearchSize { get; set; }
        public string Type { get; set; }
        public int SiteId { get; set; }
        public bool SemanticSearchEnabled { get; set; }

    }
    public sealed class AzureIndexDto
    {
        public int Id { get; set; }
        public int SiteId { get; set; }
        public string Name { get; set; } = "";
        public object? Type { get; set; } // or the actual enum/string type you use
        public int SearchSize { get; set; }
        public bool SemanticSearchEnabled { get; set; }
    }

    public class PublishJobRequest
    {
        public int IndexId { get; set; }
        public string JobId { get; set; }
    }
}



