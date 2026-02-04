using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Logic.Rules;

namespace Velaro.Messaging.Data
{
    public class Contact : IConvertForEval
    {
        public Contact()
        {
            Random random = new Random();
            var randomNumber = random.Next(10000, 100000);
            FallbackName = "Guest - " + randomNumber;
        }

        public long Id { get; set; }
        public string UniqueId { get; set; }
        public int SiteId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Mobile { get; set; }
        public string ZipCode { get; set; }
        public string Company { get; set; }
        public string CompanyWebsite { get; set; }
        public string JobTitle { get; set; }
        public string FacebookProfileUrl { get; set; }
        public string WhatsAppProfileUrl { get; set; }
        public string LinkedInProfileUrl { get; set; }
        public string Picture { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Language { get; set; } = "en";
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string Address { get; set; }
        public DateTimeOffset DateCreated { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? LastActivity { get; set; } = DateTimeOffset.UtcNow;

        [JsonIgnore]
        public virtual ICollection<ConversationBase> ConversationBases { get; set; } = new List<ConversationBase>();

        [JsonIgnore] public virtual ICollection<ContactNote> ContactNotes { get; set; } = new List<ContactNote>();

        [JsonIgnore]
        public virtual ICollection<ContactAttribute> ContactAttributes { get; set; } = new List<ContactAttribute>();

        [JsonIgnore]
        public virtual ICollection<ContactTagAssociation> ContactTagAssociations { get; set; } =
            new List<ContactTagAssociation>();

        public string Name => $"{FirstName} {LastName}".Trim();
        public string FallbackName { get; set; }

        public string DisplayName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Name))
                {
                    return Name;
                }

                return !string.IsNullOrWhiteSpace(Email)
                    ? Email
                    : (!string.IsNullOrWhiteSpace(Phone) ? Phone : FallbackName);
            }
        }

        public void SetName(string name)
        {
            var nameParts = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (nameParts.Length > 0)
            {
                FirstName = nameParts[0];
                if (nameParts.Length > 1)
                {
                    LastName = string.Join(" ", nameParts, 1, nameParts.Length - 1);
                }
            }
        }

        public EvaluatorModel ConvertForEval()
        {
            return new EvaluatorModel
            {
                Contact = this
            };
        }
    }
}