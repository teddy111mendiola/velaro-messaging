using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class AIConfigurationController(MessagingContext context)
        : ClientControllerBase
    {
        private static readonly ILoggingService Logger = new LoggingService<AIConfigurationController>();
        
        [HttpGet("list")]
        public async Task<IActionResult> ListAsync()
        {
            var aiConfigurations = await context.AIConfigurations
                .AsNoTracking()
                .Where(x => x.SiteId == SiteId)
                .Where(x => !x.IsDeleted)
                .ToListAsync();

            var viewModels = AIConfigurationViewModel.FromAIConfigurations(aiConfigurations);
            return Ok(viewModels);
        }
        
        [HttpGet("urls/{id}")]
        public async Task<IActionResult> ListUrlsAsync(int id)
        {
            var urls = await context.AIConfigurationScrapedUrls
                .AsNoTracking()
                .Where(x => x.AIConfigurationId == id)
                .Select(x => x.ScrapedUrl)
                .ToListAsync();
            
            return Ok(urls);
        }

        [HttpDelete("url/delete/{id}")]
        public async Task<IActionResult> DeleteUrlAsync(int id, string deletedUrl)
        {
            var urls = await context.AIConfigurationScrapedUrls
                .AsNoTracking()
                .Where(x => x.AIConfigurationId == id)
                .Where(x => x.ScrapedUrl != deletedUrl)
                .Select(x => x.ScrapedUrl)
                .ToListAsync();
            
            await context.SaveChangesAsync();
            
            return Ok(urls);
        }
        
        [HttpPost]
        public async Task<IActionResult> PostAsync(AIConfigurationViewModel viewModel)
        {
            if (viewModel == null)
            {
                return BadRequest();
            }

            if (viewModel.Id == 0)
            {
                var dataUrls = viewModel.DataUrls.Where(x => !string.IsNullOrEmpty(x));
                var newConfig = new AIConfiguration()
                {
                    SiteId = SiteId,
                    Name = viewModel.Name,
                    IsDeleted = false,
                    Prompt = viewModel.Prompt,
                    Tone = viewModel.Tone,
                    AIModel = viewModel.AIModel,
                    Language = viewModel.Language,
                    ReplyLength = viewModel.ReplyLength,
                    KnowledgeRestriction = viewModel.KnowledgeRestriction,
                    FollowUp = viewModel.FollowUp,
                    RateResponse = viewModel.RateResponse,
                    ActivityCheck = viewModel.ActivityCheck,
                    UsageLimit = viewModel.UsageLimit,
                    UsageLimitWarning = viewModel.UsageLimitWarning,
                    Temperature = viewModel.Temperature,
                    DataUrls = dataUrls.Any() ? JsonConvert.SerializeObject(dataUrls) : null,
                    Status = "ready",
                    VectorSearchMethod = viewModel.VectorSearchMethod,
                    AzureDeploymentName = viewModel.DeploymentName,
                    IndexName = viewModel.IndexName,
                    ConversationEscalation = viewModel.ConversationEscalation,
                    SentimentDetection = viewModel.SentimentDetection,
                    EscalationRules = viewModel.EscalationRules,
                    EscalationMode = viewModel.EscalationMode
                };

                await context.AddAsync(newConfig);
                await context.SaveChangesAsync();
                return Ok(new AIConfigurationViewModel(newConfig));
            }

            var aiConfiguration = await context.AIConfigurations
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == viewModel.Id)
                .FirstOrDefaultAsync();

            if (aiConfiguration != null)
            {
                aiConfiguration.Name = viewModel.Name;
                aiConfiguration.Prompt = viewModel.Prompt;
                aiConfiguration.Tone = viewModel.Tone;
                aiConfiguration.AIModel = viewModel.AIModel;
                aiConfiguration.Language = viewModel.Language;
                aiConfiguration.ReplyLength = viewModel.ReplyLength;
                aiConfiguration.KnowledgeRestriction = viewModel.KnowledgeRestriction;
                aiConfiguration.FollowUp = viewModel.FollowUp;
                aiConfiguration.RateResponse = viewModel.RateResponse;
                aiConfiguration.ActivityCheck = viewModel.ActivityCheck;
                aiConfiguration.UsageLimit = viewModel.UsageLimit;
                aiConfiguration.UsageLimitWarning = viewModel.UsageLimitWarning;
                aiConfiguration.Temperature = viewModel.Temperature;
                aiConfiguration.DataUrls = JsonConvert.SerializeObject(viewModel.DataUrls);
                aiConfiguration.VectorSearchMethod = viewModel.VectorSearchMethod;
                aiConfiguration.AzureDeploymentName = viewModel.DeploymentName;
                aiConfiguration.IndexName = viewModel.IndexName;
                await context.SaveChangesAsync();
            }

            return Ok(new AIConfigurationViewModel(aiConfiguration));
        }
        
        [HttpDelete]
        public async Task<IActionResult> DeleteAsync(DeleteAIConfigurationForm form)
        {
            if (form == null)
            {
                return BadRequest();
            }

            var aiConfiguration = await context.AIConfigurations
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == form.Id)
                .FirstOrDefaultAsync();

            if (aiConfiguration != null)
            {
                aiConfiguration.IsDeleted = true;
                aiConfiguration.IndexName = "";
                await context.SaveChangesAsync();
            }

            return Ok("");
        }
    }

    public class AIConfigurationViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsDeleted { get; set; }
        public string Prompt { get; set; }
        public string Tone { get; set; }
        public string AIModel { get; set; }
        public string Language { get; set; }
        public string ReplyLength { get; set; }
        public bool KnowledgeRestriction { get; set; }
        public bool FollowUp { get; set; }
        public bool RateResponse { get; set; }
        public bool ActivityCheck { get; set; }
        public int UsageLimit { get; set; }
        public string UsageLimitWarning { get; set; }
        public double Temperature { get; set; }
        public string Status { get; set; }
        public IEnumerable<string> DataUrls { get; set; }
        public string DeploymentName { get; set; }
        public string VectorSearchMethod { get; set; }
        public string IndexName { get; set; }
        public bool ConversationEscalation { get; set; }
        public bool SentimentDetection { get; set; }
        public string EscalationRules { get; set; }
        public string EscalationMode { get; set; }

        public AIConfigurationViewModel()
        {
        }

        public AIConfigurationViewModel(AIConfiguration config)
        {
            Id = config.Id;
            Name = config.Name;
            IsDeleted = config.IsDeleted;
            Prompt = config.Prompt;
            Tone = config.Tone;
            AIModel = config.AIModel;
            Language = config.Language;
            ReplyLength = config.ReplyLength;
            KnowledgeRestriction = config.KnowledgeRestriction;
            FollowUp = config.FollowUp;
            RateResponse = config.RateResponse;
            ActivityCheck = config.ActivityCheck;
            UsageLimit = config.UsageLimit;
            UsageLimitWarning = config.UsageLimitWarning;
            Temperature = config.Temperature;
            Status = config.Status;
            ConversationEscalation = config.ConversationEscalation;
            SentimentDetection = config.SentimentDetection;
            EscalationRules = config.EscalationRules;
            EscalationMode = config.EscalationMode;

            // 🔒 Safe parse: treat non-JSON / bad JSON as empty list
            if (string.IsNullOrWhiteSpace(config.DataUrls))
            {
                DataUrls = new List<string>();
            }
            else
            {
                try
                {
                    DataUrls = JsonConvert.DeserializeObject<List<string>>(config.DataUrls) ?? new List<string>();
                }
                catch (Exception ex)
                {
                    // log and fall back
                    //Logger.Error("Invalid DataUrls JSON", ex, new { config.Id, config.SiteId, config.DataUrls });
                    DataUrls = new List<string>();
                }
            }

            DeploymentName = config.AzureDeploymentName;
            VectorSearchMethod = config.VectorSearchMethod;
            IndexName = config.IndexName; // can be null — fine for JSON
        }


        public static IEnumerable<AIConfigurationViewModel> FromAIConfigurations(IEnumerable<AIConfiguration> configs)
        {
            return configs.Select(x => new AIConfigurationViewModel(x));
        }
    }
}