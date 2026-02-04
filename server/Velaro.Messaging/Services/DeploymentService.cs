using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Extensions;
using Velaro.Messaging.Utilities.Models;

namespace Velaro.Messaging.Services;

public class DeploymentService(MessagingContext context, HttpRequestData httpRequestData)
{
    public async Task<Team> GetTeamFromRequestDataAsync()
    {
        return await GetTeamFromDeploymentIdAsync(httpRequestData.SiteId.GetValueOrThrow(), httpRequestData.DeploymentId);
    }

    public async Task<Team> GetTeamFromDeploymentIdAsync(int siteId, string deploymentId)
    {
        var result = await context.Deployments.Include(x => x.Team)
            .Where(x => x.SiteId == siteId)
            .Where(x => x.DeploymentId == deploymentId)
            .FirstOrDefaultAsync();
            
        if (result == null)
        {
            throw new DeploymentException("Deployment not found for id");
        }

        if (result.Team == null)
        {
            throw new DeploymentException("Deployment's team not found for id");
        }
        
        return result.Team;
    }
}

public class DeploymentException(string message) : Exception(message);