using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Integrations.Email;

namespace Velaro.Messaging.Controllers.Channels
{
    [Route("[controller]")]
    public class MailgunController(MailgunService service) : ClientControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetMailgun(MailgunDomainForm form)
        {
            await service.AddDomainAsync(form.Domain);
            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> PostMailgun(MailgunDomainForm form)
        {
            await service.AddDomainAsync(form.Domain);
            return NoContent();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteMailgun(MailgunDomainForm form)
        {
            await service.AddDomainAsync(form.Domain);
            return NoContent();
        }

        public class MailgunDomainForm
        {
            public string Domain { get; set; }
        }
    }
}