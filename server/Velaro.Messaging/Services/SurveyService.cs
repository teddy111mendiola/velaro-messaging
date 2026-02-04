using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services.CRM.NetSuite;
using Velaro.Messaging.ViewModels;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services
{
    public class SurveyService(MessagingContext context, INetSuiteApi netSuiteApi)
    {
        private static readonly ILoggingService Logger = new LoggingService<SurveyService>();
        public async Task<List<Survey>> ListAsync(int siteId)
        {
            var surveys = await context.Surveys
                .AsNoTracking()
                .Include(x => x.Questions)
                .Where(x => x.SiteId == siteId)
                .ToListAsync();

            return surveys;
        }

        public async Task<Survey> GetByIdAsync(int siteId, long id)
        {
            var survey = await context.Surveys
                .AsNoTracking()
                .Include(x => x.Questions)
                .Where(x => x.SiteId == siteId)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            return survey;
        }
        
        public async Task<Survey> UpsertAsync(int siteId, SurveyViewModel viewModel)
        {
            var survey = await context.Surveys.Include(x => x.Questions)
                .FirstOrDefaultAsync(x => x.SiteId == siteId && x.Id == viewModel.Id);

            var questions = viewModel.Questions.Select(x => new SurveyQuestion
            {
                Id = x.Id,
                Type = x.Type,
                Text = x.Text,
                Options = ToOptionsBlob(x.Options),
                CrmOptions = ToOptionsDictionaryBlob(x.CrmOptions),
                Required = x.Required,
                Variable = x.Variable,
                Survey = survey
            }).ToList();

            if (survey == null)
            {
                survey = new Survey
                {
                    SiteId = siteId,
                    Name = viewModel.Name,
                    Questions = questions
                };
                await context.AddAsync(survey);
            }
            else
            {
                survey.Name = viewModel.Name;
                var existingQuestions = survey.Questions.ToDictionary(q => q.Id);

                foreach (var question in questions)
                {
                    if (question.Id == 0)
                    {
                        // New question
                        await context.SurveyQuestions.AddAsync(question);
                    }
                    else if (existingQuestions.TryGetValue(question.Id, out var existingQuestion))
                    {
                        // Updated question
                        existingQuestion.Type = question.Type;
                        existingQuestion.Text = question.Text;
                        existingQuestion.Options = question.Options;
                        existingQuestion.CrmOptions = question.CrmOptions;
                        existingQuestion.Required = question.Required;
                        existingQuestion.Variable = question.Variable;
                    }
                }

                var deletedQuestions = existingQuestions.Keys.Except(questions.Select(q => q.Id)).ToList();
                foreach (var deletedQuestionId in deletedQuestions)
                {
                    var deletedQuestion = existingQuestions[deletedQuestionId];
                    context.SurveyQuestions.Remove(deletedQuestion);
                }
            }

            await context.SaveChangesAsync();
            return survey;
        }

        public async Task DeleteAsync(int siteId, long id)
        {
            var survey = await context.Surveys
                .AsNoTracking()
                .Where(x => x.SiteId == siteId)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (survey != null)
            {
                context.Surveys.Remove(survey);
                await context.SaveChangesAsync();
            }
        }
        
        public async Task<List<NetSuiteMapping>> NetSuiteMappingsAsync(int siteId)
        {
            var netSuiteListFields = await context.NetSuiteMappings
                .Where(x => x.SiteId == siteId)
                .Where(x => x.Control == "List")
                .ToListAsync();

            return netSuiteListFields;
        }
        
        public async Task<object> NetSuiteListFieldsAsync(int siteId, List<NetSuiteMapping> mappings)
        {
            try
            {
                var config = await context.NetSuiteConfigs
                    .Where(x => x.SiteId == siteId)
                    .FirstOrDefaultAsync();

                if (config == null)
                {
                    throw new Exception("NetSuite configuration not found");
                }
                
                var fields = mappings.Select(mapping => new
                {
                    recordType = mapping.RecordType,
                    netSuiteField = mapping.NetSuiteField
                }).Cast<dynamic>().ToList();
                
                var result = await netSuiteApi.RelayAsync(
                    config: config,
                    relayType: "getList", 
                    recordType: new List<string>(),
                    fields: fields,
                    id: null,
                    file: null
                );

                return result;
            }
            catch (Exception ex)
            {
                Logger.Error($"Error fetching list fields: {ex.Message}");
                throw;
            }
        }
        private string ToOptionsBlob(IEnumerable<string> options)
        {
            return options != null
                ? JsonConvert.SerializeObject(options.Where(x => !string.IsNullOrWhiteSpace(x)))
                : "[]";
        }
        
        private string ToOptionsDictionaryBlob(Dictionary<string,string> options)
        {
            if (options == null || options.Count == 0)
            {
                return "{}";
            }
    
            return JsonConvert.SerializeObject(options
                .Where(x => !string.IsNullOrWhiteSpace(x.Value))
                .ToDictionary(x => x.Key, x => x.Value));
        }
    }
}