using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers;

[Route("[controller]")]
public class LanguageController : ClientControllerBase
{
    public List<LanguageViewModel> Get()
    {
        return LanguageService.GetLanguageViewModels();
    }
}