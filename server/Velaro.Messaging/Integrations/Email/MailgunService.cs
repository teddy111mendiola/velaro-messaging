using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Velaro.Messaging.Data;
using Velaro.Shared;

namespace Velaro.Messaging.Integrations.Email
{
    public class MailgunService : IEmailService
    {
        private readonly HttpClient _client;

        public MailgunService(HttpClient client)
        {
            var authToken = Encoding.ASCII.GetBytes($"api:{AppSettings.MailgunApiKey}");
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authToken));
            _client = client;
        }

        public async Task AddDomainAsync(string domain)

        {
            var content = new FormUrlEncodedContent([
                new KeyValuePair<string, string>("name", domain)
            ]);

            var url = $"https://api.mailgun.net/v4/domains";
            var response = await _client.PostAsync(url, content).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                throw new Exception($"Error adding domain: {responseContent}");
            }
        }

        public async Task SendEmailAsync(EmailConversation conversation, string message)
        {
            var from = $"{conversation.AssignedUser.DisplayName.Trim()}@velaro.org";
            var to = conversation.Contact.Email;
            var subject = $"Re: {conversation.Subject}";
            var references = $"{conversation.LatestReferences} {conversation.LatestMessageId}";

            var content = new FormUrlEncodedContent([
                new KeyValuePair<string, string>("from", from),
                new KeyValuePair<string, string>("to", to),
                new KeyValuePair<string, string>("subject", subject),
                new KeyValuePair<string, string>("text", message),
                new KeyValuePair<string, string>("h:In-Reply-To", conversation.LatestMessageId),
                new KeyValuePair<string, string>("h:References", references)
            ]);

            var domain = "velaro.org";
            var url = $"https://api.mailgun.net/v3/{domain}/messages";
            var response = await _client.PostAsync(url, content).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(response.ReasonPhrase);
            }
        }
    }
}