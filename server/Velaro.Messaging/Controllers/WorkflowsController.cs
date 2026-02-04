using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services.Workflows;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class WorkflowsController(WorkflowService workflowService, MessagingContext context) : ClientControllerBase
    {
        [HttpGet("List")]
        public async Task<IActionResult> ListForSiteAsync()
        {
            var listItems = await workflowService.ListForSiteAsync(SiteId);
            return Ok(WorkflowListItemViewModel.FromEntities(context, listItems));
        }


        [HttpPost]
        public async Task<IActionResult> CreateAsync(NewWorkflowForm form)
        {
            if (form == null)
            {
                throw new ArgumentNullException(nameof(form));
            }

            var entityId = await workflowService.CreateAsync(SiteId, UserId, form);
            return Ok(entityId);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(int id)
        {
            var workflow = await workflowService.GetAsync(SiteId, id);
            if (workflow == null)
            {
                return NotFound();
            }

            return Ok(new WorkflowViewModel(workflow));
        }

        [HttpPost("toggle/{id}")]
        public async Task<IActionResult> ToggleAsync(int id)
        {
            var workflow = await workflowService.GetAsync(SiteId, id);
            if (workflow == null)
            {
                return NotFound();
            }

            workflow.Enabled = !workflow.Enabled;
            await workflowService.UpdateAsync(SiteId, workflow);

            return Ok("");
        }


        [HttpPut]
        public async Task<IActionResult> PutAsync(WorkflowViewModel viewModel)
        {
            if (viewModel == null)
            {
                throw new ArgumentNullException(nameof(viewModel));
            }

            await workflowService.UpdateAsync(SiteId, viewModel);
            return Ok(viewModel);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            await workflowService.DeleteAsync(SiteId, id);
            return Ok("");
        }
    }
}