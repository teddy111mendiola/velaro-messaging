using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Integrations.Email;

namespace Velaro.Messaging.Controllers.Channels
{
    [Route("Channels")]
    public class EmailWebhookController(IEmailMessageReceiver emailMessageReceiver) : ControllerBase
    {
        /// <summary>
        /// Currently set up for Mailgun
        /// </summary>
        /// <param name="subject"></param>
        /// <returns></returns>
        [HttpPost, Route("parse")]
        public async Task<IActionResult> ParseAsync(
            string subject /* https://stackoverflow.com/a/34680749
             subject doesn't bind correctly if we grab it from form data */)
        {
            try
            {
                var model = BindModel();
                model.Subject = subject;

                await emailMessageReceiver.HandleMessageAsync(model);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return Ok(new { });
        }

        private EmailMessageInput BindModel()
        {
            return new EmailMessageInput
            {
                From = Request.Form["from"],
                To = Request.Form["to"],
                Recipient = Request.Form["recipient"],
                Sender = Request.Form["sender"],
                StrippedText = Request.Form["stripped-text"],
                StrippedHtml = Request.Form["stripped-html"],
                MessageId = Request.Form["Message-Id"],
                References = Request.Form["References"],
            };
        }
    }
}