using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Services;
using Velaro.Messaging.ViewModels;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers;

[Route("[controller]")]
public class SiteController(ISiteService siteService) : ClientControllerBase
{
    private readonly LoggingService<SiteController> _logger = new();

    [HttpGet]
    public async Task<IActionResult> GetAsync()
    {
        try
        {
            var site = await siteService.GetByIdAsync(SiteId);
            return Ok(new SiteViewModel(site));
        }
        catch (Exception e)
        {
            _logger.Exception(new Exception("failed to get site", e));
            return StatusCode(500, "There was a problem fetching site information.");
        }
    }
}