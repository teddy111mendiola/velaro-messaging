using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services.CRM.NetSuite;

namespace Velaro.Messaging.Controllers
{
    public class DeploymentController(INetSuiteApi netSuiteApi, MessagingContext context) : ClientControllerBase
    {
        private readonly INetSuiteApi _netSuiteApi = netSuiteApi;

        [HttpGet("Deployment")]
        public async Task<IActionResult> GetAsync()
        {
            var deployments = await context.Deployments
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.IsDeleted == false)
                .ToListAsync();

            return Ok(deployments);
        }

        [HttpGet("Deployment/{id:int}")]
        public async Task<IActionResult> GetAsync(int id)
        {
            var deployment = await context.Deployments
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            return Ok(deployment);
        }
        
        [HttpGet("GetDeploymentsByTeamId/{teamId:int}")]
        public async Task<IActionResult> GetDeploymentsByTeamIdAsync(int teamId)
        {
            if(teamId == 0)
            {
                return BadRequest("TeamId is required.");
            }
            
            var deployments = await context.Deployments
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.TeamId == teamId)
                .Where(x => x.IsDeleted == false)
                .ToListAsync();
            
            if(deployments.Count == 0)
            {
                return BadRequest("No deployments found for team id " + teamId);
            }

            return Ok(deployments);
        }


        [HttpPost("Deployment")]
        public async Task<IActionResult> PostAsync([FromBody] DeploymentViewModel viewModel)
        {
            var existingDeploymentId = context.Deployments
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.IsDeleted == false)
                .FirstOrDefault(x => x.DeploymentId == viewModel.DeploymentId);
            
            var existingDeploymentName = context.Deployments
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.IsDeleted == false)
                .FirstOrDefault(x => x.DisplayName == viewModel.DisplayName);

            if (existingDeploymentId != null)
            {
                return BadRequest("A deployment with that id already exists");
            }

            if (existingDeploymentName != null)
            {
                return BadRequest("A deployment with that name already exists");
            }
            
            var deployment = new Deployment { DeploymentId = viewModel.DeploymentId, DisplayName = viewModel.DisplayName, TeamId = viewModel.TeamId, SiteId = SiteId };

            await context.Deployments.AddAsync(deployment);
            await context.SaveChangesAsync();

            return Ok();
        }
        
        [HttpPut("Deployment/{id}")]
        public async Task<IActionResult> PutAsync(int id, [FromBody] DeploymentViewModel viewModel)
        {
            var existingDeploymentId = context.Deployments
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.IsDeleted == false)
                .Where(x => x.Id != id)
                .FirstOrDefault(x => x.DeploymentId == viewModel.DeploymentId);
            
            var existingDeploymentName = context.Deployments
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.IsDeleted == false)
                .Where(x => x.Id != id)
                .FirstOrDefault(x => x.DisplayName == viewModel.DisplayName);

            if (existingDeploymentId != null)
            {
                return BadRequest("A deployment with that id already exists");
            }

            if (existingDeploymentName != null)
            {
                return BadRequest("A deployment with that name already exists");
            }
            
            var deployment = await context.Deployments
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (deployment == null)
            {
                return BadRequest("Deployment not found");
            }

            deployment.DeploymentId = viewModel.DeploymentId;
            deployment.DisplayName = viewModel.DisplayName;
            deployment.TeamId = viewModel.TeamId;

            await context.SaveChangesAsync();

            return Ok();
        }
        
        [HttpDelete("Deployment/{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var deployment = await context.Deployments
                 .Where(x => x.SiteId == SiteId)
                 .FirstOrDefaultAsync(x => x.Id == id);
            
             if (deployment == null)
             {
                 return BadRequest("Deployment not found");
             }
            
             deployment.IsDeleted = true;
             await context.SaveChangesAsync();

             return Ok();
        }
        
    }

    public class DeploymentViewModel
    {
        [Required(ErrorMessage = "Please enter a deployment id.")]
        public string DeploymentId { get; set; }
        [Required(ErrorMessage = "Please enter a display name.")]
        public string DisplayName { get; set; }
        public int TeamId { get; set; }
    }
}