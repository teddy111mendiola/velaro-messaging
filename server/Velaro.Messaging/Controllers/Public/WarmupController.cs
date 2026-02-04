using Microsoft.AspNetCore.Mvc;

namespace Velaro.Messaging.Controllers.Public;

[Route("[controller]")]
public class WarmupController : Controller
{
    [HttpPost]
    public IActionResult Warmup()
    {
        return Ok("warmup");
    }
}