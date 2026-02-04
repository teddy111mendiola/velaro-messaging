using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Logic.Rules;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class RulesController(RuleService ruleService) : ClientControllerBase
    {
        [HttpGet("List")]
        public async Task<IActionResult> ListForSiteAsync()
        {
            var result = await ruleService.GetForSiteAsync(SiteId);

            var viewModels = result
                .Select(rule => new RuleViewModel(rule))
                .ToList();
            return Ok(viewModels);
        }

        [HttpPost("List")]
        public async Task<IActionResult> ListForTriggerAsync(ListForTriggerForm form)
        {
            if (form == null)
            {
                throw new ArgumentNullException(nameof(form));
            }

            var result = await ruleService.GetForTriggerAsync(SiteId, form.Trigger);
            var viewModels = result
                .Select(rule => new RuleViewModel(rule))
                .ToList();
            return Ok(viewModels);
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync(RuleViewModel viewModel)
        {
            if (viewModel == null)
            {
                throw new ArgumentNullException(nameof(viewModel));
            }

            var rule = viewModel.ToEntity(SiteId);
            rule = await ruleService.AddAsync(rule);
            viewModel.Id = rule.Id;
            return Ok(viewModel);
        }

        [HttpPut]
        public async Task<IActionResult> PutAsync(RuleViewModel viewModel)
        {
            if (viewModel == null)
            {
                throw new ArgumentNullException(nameof(viewModel));
            }

            var rule = viewModel.ToEntity(SiteId);
            await ruleService.UpdateAsync(rule);
            return Ok(viewModel);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAsync(RuleViewModel viewModel)
        {
            if (viewModel == null)
            {
                throw new ArgumentNullException(nameof(viewModel));
            }

            if (!viewModel.Id.HasValue)
            {
                return BadRequest("id was missing");
            }

            await ruleService.DeleteAsync(SiteId, viewModel.Id.Value);
            return Ok(viewModel);
        }
    }

    public class ListForTriggerForm
    {
        public string Trigger { get; set; }
    }

    public class RuleViewModel
    {
        public RuleViewModel()
        {
        }

        public RuleViewModel(Rule rule)
        {
            Id = rule.Id;
            Trigger = rule.Trigger;
            Priority = rule.Priority;
            Expression = JsonConvert.DeserializeObject<Expression>(rule.RuleJson);
            Value = JsonConvert.DeserializeObject(rule.ValueJson);
        }

        public int? Id { get; set; }
        public string Trigger { get; set; }
        public int Priority { get; set; }
        public Expression Expression { get; set; }
        public object Value { get; set; }

        public Rule ToEntity(int siteId)
        {
            return new Rule
            {
                Id = Id,
                SiteId = siteId,
                Trigger = Trigger,
                Priority = Priority,
                RuleJson = JsonConvert.SerializeObject(Expression),
                ValueJson = JsonConvert.SerializeObject(Value),
            };
        }
    }
}