using System;
using Twilio;
using Twilio.Base;
using Twilio.Http;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Rest.Api.V2010.Account.AvailablePhoneNumberCountry;
using Twilio.Rest.Messaging.V1.Service;
using Twilio.Types;
using Velaro.Shared;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Integrations.Twilio
{
    public interface ITwilioApi
    {
        PurchasedPhoneNumber PurchasePhoneNumber(string tenantName, string webhookUrl, PhoneNumber phoneNumber);
        PurchasedPhoneNumber PurchaseIVRPhoneNumber(string tenantName, string webhookUrl, PhoneNumber phoneNumber);
        void ReleasePhoneNumber(string sid);
        MessageResource SendMessage(string @from, string to, string body);
        ResourceSet<LocalResource> FindAvailablePhoneNumbers(string countryCode, int areaCode);
    }

    public class TwilioApi : ITwilioApi
    {
        private static readonly ILoggingService Logger = new LoggingService<TwilioApi>();
        static TwilioApi()
        {
            try
            {
                var accountSid = AppSettings.TwilioAccountSid;
                var authToken = AppSettings.TwilioAuthToken;
                TwilioClient.Init(accountSid, authToken);
            }
            catch (Exception ex)
            {
                Logger.Exception(new Exception( "error initializing twilio", ex));
            }
        }

        public ResourceSet<LocalResource> FindAvailablePhoneNumbers(string countryCode, int areaCode)
        {
            var localNumbers = LocalResource.Read(
                areaCode: areaCode,
                pathCountryCode: countryCode, // todo: eventually support other countries
                limit: 10, // todo: eventually allow them to pick the number they want
                smsEnabled: true);
            //mmsEnabled: true)

            return localNumbers;
        }

        public PurchasedPhoneNumber PurchasePhoneNumber(string tenantName, string webhookUrl, PhoneNumber phoneNumber)
        {
            var incomingPhoneNumber = IncomingPhoneNumberResource.Create(
                phoneNumber: phoneNumber,
                friendlyName: tenantName,
                smsMethod: HttpMethod.Post,
                smsUrl: new Uri(webhookUrl)
            );
            
            PhoneNumberResource.Create(
                phoneNumberSid: incomingPhoneNumber.Sid,
                pathServiceSid: "MGe86640a495058080ec9f6e7fae2b8e9f"
            );

            return new PurchasedPhoneNumber
            {
                PhoneNumber = incomingPhoneNumber.PhoneNumber.ToString(),
                Sid = incomingPhoneNumber.Sid
            };
        }
        
        public PurchasedPhoneNumber PurchaseIVRPhoneNumber(string tenantName, string webhookUrl, PhoneNumber phoneNumber)
        {
            var incomingPhoneNumber = IncomingPhoneNumberResource.Create(
                phoneNumber: phoneNumber,
                friendlyName: tenantName,
                voiceMethod: HttpMethod.Post,
                voiceUrl: new Uri(webhookUrl)
            );
            
            PhoneNumberResource.Create(
                phoneNumberSid: incomingPhoneNumber.Sid,
                pathServiceSid: "MGe86640a495058080ec9f6e7fae2b8e9f"
            );

            return new PurchasedPhoneNumber
            {
                PhoneNumber = incomingPhoneNumber.PhoneNumber.ToString(),
                Sid = incomingPhoneNumber.Sid
            };
        }

        public void ReleasePhoneNumber(string sid)
        {
            IncomingPhoneNumberResource.Delete(pathSid: sid);
        }

        public MessageResource SendMessage(string from, string to, string body)
        {
            return MessageResource.Create(
                body: body,
                from: new PhoneNumber(from),
                to: new PhoneNumber(to)
            );
        }
    }

    public class PurchasedPhoneNumber
    {
        public string PhoneNumber { get; set; }
        public string Sid { get; set; }
    }

    public class TwilioNoNumberFoundException : Exception
    {
        public TwilioNoNumberFoundException()
        {
            
        }

        public TwilioNoNumberFoundException(string message) 
            : base(message)
        {
                
        }
    }
}
