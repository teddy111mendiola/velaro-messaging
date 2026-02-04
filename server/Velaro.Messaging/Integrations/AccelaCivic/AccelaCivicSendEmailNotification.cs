using System;
using System.Collections.Generic;
using System.Management.Automation;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using SendGrid;
using SendGrid.Helpers.Mail;
using Velaro.Messaging.Data;
using Velaro.Messaging.Integrations.Email;
using Velaro.Messaging.Services.Mandrill;
using Velaro.Shared;

namespace Velaro.Messaging.Integrations.AccelaCivic
{

    public interface IAccelaCivicSendEmailNotification
    {
        Task SendEmailAsync(string emailTo, string agencyName);
    }
    public class AccelaCivicSendEmailNotification : IAccelaCivicSendEmailNotification
    {

        public async Task SendEmailAsync(string emailTo, string agencyName)
        {
            var htmlContent = $@"
                <p>Your Accela integration is down. Please reauthenticate inside of Velaro <a href=""https://vadmin.velaro.com/integrations/accela-civic"">here</a>.</p>
                <p><strong>Agency name:</strong> {agencyName}</p>";

            var emailBuilder = EmailBuilder.Create()
                .WithRecipient(emailTo)
                .WithSubject($"[Accela] Token Refresh Failed for {agencyName}")
                .WithFromEmail("noreply@velaro.com")
                .WithFromName("Velaro")
                .WithHtml(htmlContent);

            await emailBuilder.SendMessageAsync();
        }

    }
}