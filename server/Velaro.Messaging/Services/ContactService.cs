using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Services;

public class ContactService(MessagingContext context)
{
    public async Task CreateContactAsync(Contact contact)
    {
        context.Contacts.Add(contact);
        await context.SaveChangesAsync();

        var eventTimeline = new EventTimeline
        {
            ContactId = contact.Id,
            EventType = EventType.ContactCreated
        };

        context.EventTimelines.Add(eventTimeline);
        await context.SaveChangesAsync();
    }

    public async Task<Contact> GetByIdAsync(int siteId, long? id)
    {
        if (!id.HasValue)
        {
            return null;
        }

        var contact = await context.Contacts
            .Where(x => x.SiteId == siteId)
            .Where(x => x.Id == id)
            .AsNoTracking()
            .FirstOrDefaultAsync();
        return contact;
    }

    public void UpdateContact(Contact contact, string attribute, string value, bool allowCustom = true)
    {
        if (contact == null)
        {
            return;
        }

        switch (attribute.ToLower())
        {
            case "name":
                contact.SetName(value);
                break;
            case "first_name":
            case "firstname":
                contact.FirstName = value;
                break;
            case "last_name":
            case "lastname":
                contact.LastName = value;
                break;
            case "email":
                contact.Email = value;
                break;
            case "phone":
                contact.Phone = value;
                break;
            case "language":
                contact.Language = value;
                break;
            default:
                var existing = contact.ContactAttributes.FirstOrDefault(x => x.Name == attribute);
                if (existing != null)
                {
                    existing.Value = value;
                }
                else
                {
                    contact.ContactAttributes.Add(new ContactAttribute
                    {
                        Contact = contact,
                        Name = attribute,
                        Value = value
                    });
                }

                break;
        }
    }
}