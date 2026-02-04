using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class ContactAttributesController(MessagingContext context, IHubContext<ClientHub> clientHubContext)
        : ClientControllerBase
    {
        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync(long id, [FromBody] ContactAttributeModel model)
        {
            var contact = await context.Contacts
                .Where(x => x.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Id == id);

            if (contact == null)
            {
                return NotFound();
            }

            // todo: validations

            switch (model.Key.ToLowerInvariant())
            {
                case "name":
                    contact.SetName(model.Value);
                    break;
                case "email":
                    contact.Email = model.Value;
                    break;
                case "phone":
                    contact.Phone = model.Value;
                    break;
                case "address":
                    contact.Address = model.Value;
                    break;
                case "city":
                    contact.City = model.Value;
                    break;
                case "state":
                    contact.State = model.Value;
                    break;
                case "country":
                    contact.Country = model.Value;
                    break;
                default:
                    throw new Exception($"unhandled key {model.Key}");
            }

            await context.SaveChangesAsync();

            await clientHubContext.Clients.TenantGroup(SiteId)
                .SendAsync("contact-update", new ContactViewModel(contact));

            return NoContent();
        }
    }

    public class ContactAttributeModel
    {
        public string Key { get; set; }
        public dynamic Value { get; set; }
    }
}