using Microsoft.AspNetCore.Mvc;

namespace Velaro.Messaging.Controllers
{
    public class HomeController : Controller
    {
        // GET
        public IActionResult Index()
        {
            return Content("Velaro Messaging API");
        }
    }
}
