using System.Threading.Tasks;
using Velaro.Messaging.Data;

namespace Velaro.Messaging.Integrations.Email
{
    public interface IEmailService
    {
        Task SendEmailAsync(EmailConversation conversation, string message);
    }
}