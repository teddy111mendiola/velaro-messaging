using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers.Messenger;

[Route("Messenger/[controller]")]
public class LanguageController : MessengerControllerBase
{
    [HttpGet]
    public List<LanguageViewModel> Get()
    {
        return LanguageService.GetLanguageViewModels();
    }
}
