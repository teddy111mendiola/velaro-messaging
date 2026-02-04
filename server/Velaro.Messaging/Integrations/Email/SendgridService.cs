using System.Threading.Tasks;
using SendGrid;
using Velaro.Messaging.Data;
using Velaro.Shared;

namespace Velaro.Messaging.Integrations.Email
{
    public class SendgridService : IEmailService
    {
        private readonly SendGridClient _client = new(AppSettings.SendgridApiKey);

        public async Task SendEmailAsync(EmailConversation conversation, string message)
        {
            // var from = new EmailAddress($"test@em4846.velaro.org", fromName);
            // var to = new EmailAddress(toEmail);
            // var subject = $"Re: {EmailMemory.LatestMessage.Subject}";
            // EmailMemory.LatestMessage.References.Add(EmailMemory.LatestMessage.MessageId);
            // var references =
            //     $"<{string.Join("> <", EmailMemory.LatestMessage.References)}>";
            // var headers = new Dictionary<string, string>
            // {
            //     { "References", references},
            //     { "In-Reply-To", $"<{EmailMemory.LatestMessage.MessageId}>" }
            // };
            //
            // var request = MailHelper.CreateSingleEmail(from, to, subject, message, null);
            // request.AddHeaders(headers);
            // try
            // {
            //     var response = await _client.SendEmailAsync(request).ConfigureAwait(false);
            //     
            //     if (!response.IsSuccessStatusCode)
            //     {
            //         var body = await response.Body.ReadAsStringAsync();
            //         throw new Exception(body);
            //     }
            // }
            // catch (Exception e)
            // {
            //     Log.Error(e, "Error sending email message");
            // }
        }
    }
}