using System;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Integrations.WhatsApp;
using Xunit;

namespace Velaro.Messaging.Tests.Services
{
    public class WhatsAppApiTests(MessagingContext context, IWhatsAppApi whatsAppApi)
    {
        private readonly MessagingContext _context = context;
        private readonly IWhatsAppApi _whatsAppApi = whatsAppApi;
        private readonly int _siteId = 1032;

        // _config = new WhatsApp
        // {
        //     Company = Environment.GetEnvironmentVariable("NETSUITE_COMPANY"),
        //     Token = Environment.GetEnvironmentVariable("NETSUITE_TOKEN"),
        //     TokenSecret = Environment.GetEnvironmentVariable("NETSUITE_TOKEN_SECRET"),
        //     RestletUrl = "https://tstdrv923779.restlets.api.netsuite.com/app/site/hosting/restlet.nl?script=154&deploy=1"
        // };

        // [Fact]
        // public async Task SendFormText()
        // {
        //     await _whatsAppApi.SendMessage(
        //         siteId: _siteId,
        //         recipientPhone: "18145980536",
        //         message: "Unit Testing",
        //         IWhatsAppApi.MessageTypes.Text
        //     );
        // }
    }

    public sealed class WhastAppFact : FactAttribute
    {
        public WhastAppFact()
        {
            var hasVars = Environment.GetEnvironmentVariable("NETSUITE_COMPANY") != null &&
                          Environment.GetEnvironmentVariable("NETSUITE_TOKEN") != null &&
                          Environment.GetEnvironmentVariable("NETSUITE_TOKEN_SECRET") != null;

            if (!hasVars)
            {
                Skip = "NetSuite Environment variables not set";
            }
        }
    }
}