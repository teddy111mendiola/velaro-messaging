using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers.Messenger
{
    public class MessengerWhatsAppConversationController(MessagingContext context, 
        ContactService contactService,
        ConversationService conversationService,
        IGoogleTranslateService googleTranslateService)
        : MessengerControllerBase
    {

        [HttpPost("WhatsApp/StartConversation/")]
        public async Task<ActionResult> HandleFormPostAsync([FromBody]WhatsAppForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var integration = await context.WhatsAppIntegrations.Include(x => x.Team)
                .Where(x => x.Deleted == false)
                .FirstOrDefaultAsync(x => x.SiteId == SiteId);

            if (integration == null)
            {
                ModelState.AddModelError("", "No WhatsApp integration found");
                return BadRequest(ModelState);
            }

            string normalizedPhoneNumber = form.Phone;
            

            // todo: we may want to handle blocked ip addresses here
            // todo: we may want to rate limit requests from the same ip address

            var contact = await context.Contacts
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Phone == normalizedPhoneNumber)
                .FirstOrDefaultAsync();

            if (contact == null)
            {
                contact = new Contact
                {
                    SiteId = SiteId,
                    Phone = normalizedPhoneNumber
                };
                
                contact.SetName(form.Name);

                await contactService.CreateContactAsync(contact);
            }
            
            var messageLanguage = "";
            if (string.IsNullOrEmpty(contact.Language))
            {
                messageLanguage = await googleTranslateService.DetectLanguage(form.Message);
                contact.Language = messageLanguage;
            }
            
            var initialMessage = new Message
            {
                SiteId = SiteId,
                Text = form.Message,
                Contact = contact,
                Type = MessageType.Contact,
            };
            
            var model = new CreateConversationModel
            {
                SiteId = integration.SiteId,
                TeamId = integration.TeamId,
                Language = messageLanguage,
                InitialMessage = initialMessage,
                ContactId = contact.Id,
                Source = ConversationSource.WhatsApp
            };
            
            var (createdContactId, createdConvoId) = await conversationService.StartAsync(model);

            return Content($"success");
        }
    }

    public class WhatsAppForm
    {
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Message { get; set; }
    }
}