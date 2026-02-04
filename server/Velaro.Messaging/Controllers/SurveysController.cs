using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Data;
using Velaro.Messaging.Services;
using Velaro.Messaging.ViewModels;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class SurveysController(SurveyService surveyService) : ClientControllerBase
    {
        private static readonly ILoggingService Logger = new LoggingService<SurveysController>();
        [HttpGet("list")]
        public async Task<IActionResult> ListAsync()
        {
            var surveys = await surveyService.ListAsync(SiteId);
            return Ok(SurveyViewModel.ToList(surveys));
        }

        [HttpPost]
        public async Task<IActionResult> UpsertAsync([FromBody] SurveyViewModel viewModel)
        {
            if (viewModel == null)
            {
                return BadRequest();
            }

            var survey = await surveyService.UpsertAsync(SiteId, viewModel);
            return Ok(new SurveyViewModel(survey));
        }


        [HttpDelete]
        public async Task<IActionResult> DeleteAsync(SurveyViewModel viewModel)
        {
            if (viewModel == null)
            {
                return BadRequest();
            }

            await surveyService.DeleteAsync(SiteId, viewModel.Id);
            return Ok("");
        }
        
        [HttpGet("netsuite/mappings")]
        public async Task<IActionResult> GetNetSuiteMappingsAsync()
        {
            var netSuiteMappings = await surveyService.NetSuiteMappingsAsync(SiteId);
            return Ok(netSuiteMappings);
        }
        
        [HttpPost("netsuite/listfields")]
        public async Task<IActionResult> GetNetSuiteListFields([FromBody] List<NetSuiteMapping> mappings)
        {
            try
            {
                var netSuiteListFields = await surveyService.NetSuiteListFieldsAsync(SiteId, mappings);
                return Ok(netSuiteListFields);
            }
            catch (Exception ex)
            {
                Logger.Error($"Error fetching NetSuite list fields: {ex.Message}");
                return StatusCode(500, "Failed to fetch list fields");
            }
        }
    }
}