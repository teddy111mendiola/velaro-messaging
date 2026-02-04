using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;

namespace Velaro.Messaging.Controllers;

[Route("[controller]")]
public class TimezonesController : ClientControllerBase
{
    public IEnumerable<object> Get()
    {
        return TimeZoneInfo.GetSystemTimeZones().Select(x => new
        {
            x.Id,
            x.DisplayName
        });
    }
}