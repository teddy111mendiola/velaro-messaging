using Twilio.Types;
using Velaro.Messaging.Integrations.Twilio;
using Xunit;

namespace Velaro.Messaging.Tests
{
    public class TwilioApiTests
    {
        [Fact(Skip = "This test is useful, but we don't want to be running it all the time.")]
        public void TestPurchaseAndSend()
        {
            var twilioApi = new TwilioApi();
            var purchased = twilioApi.PurchasePhoneNumber("test", "???", new PhoneNumber("+2342342342"));
            twilioApi.SendMessage(from: purchased.PhoneNumber, to: "???", body: "testing");
            twilioApi.ReleasePhoneNumber(purchased.Sid);
        }
    }
}
