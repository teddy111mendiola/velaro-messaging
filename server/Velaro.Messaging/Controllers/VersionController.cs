using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Velaro.Messaging.Extensions;
using Velaro.Messaging.Utilities;

namespace Velaro.Messaging.Controllers;

[Route("[controller]")]
public class VersionController : ClientControllerBase
{
    [ServiceFilter(typeof(CheckUserDisabledAttribute))]
    [OutputCache(Duration = 300)]
    public IActionResult Index()
    {
        return Ok(CacheBuster.GetVersionNumber());
    }
}