using System;
using System.Linq;
using Velaro.Messaging.Data;

namespace Velaro.Messaging.ViewModels
{
    public class ContactViewModel(Contact contact)
    {
        public long Id { get; set; } = contact.Id;
        public string FirstName { get; set; } = contact.FirstName;
        public string LastName { get; set; } = contact.LastName;
        public string FallbackName { get; set; } = contact.FallbackName;
        public string Picture { get; set; } = contact.Picture;
        public string Name { get; set; } = contact.Name;
        public string DisplayName { get; set; } = contact.DisplayName;
        public string Email { get; set; } = contact.Email;
        public string Phone { get; set; } = contact.Phone;
        public string Mobile { get; set; } = contact.Mobile;
        public string City { get; set; } = contact.City;
        public string State { get; set; } = contact.State;
        public string Country { get; set; } = contact.Country;
        public string Address { get; set; } = contact.Address;
        public string ZipCode { get; set; } = contact.ZipCode;
        public string Company { get; set; } = contact.Company;
        public string CompanyWebsite { get; set; } = contact.CompanyWebsite;
        public string JobTitle { get; set; } = contact.JobTitle;
        public string FacebookProfileUrl { get; set; } = contact.FacebookProfileUrl;
        public string WhatsAppProfileUrl { get; set; } = contact.WhatsAppProfileUrl;
        public string LinkedInProfileUrl { get; set; } = contact.LinkedInProfileUrl;
        public string Language { get; set; } = contact.Language;
        public DateTimeOffset DateCreated { get; set; } = contact.DateCreated;
        public DateTimeOffset? LastConversationTimestamp { get; set; } = contact.ConversationBases.LastOrDefault()?.StartTimestamp;
    }
}