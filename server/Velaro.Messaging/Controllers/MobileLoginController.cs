using System;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers
{
    public class MobileLoginController : Controller
    {
        [HttpPost("/Mobile/Login")]
        public IActionResult LoginAsync()
        {
            var expires = DateTime.UtcNow.AddYears(1);
            var token = JwtService.CreateToken("ryan@velaro.com", expires);

            var outputModel = new
            {
                token,
                expires
            };

            return Ok(outputModel);
        }
    }
}
