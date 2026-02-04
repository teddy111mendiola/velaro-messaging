using System.Linq;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Data.Workflows;

namespace Velaro.Messaging.Logic.Rules;

public interface IConvertForEval
{
    public EvaluatorModel ConvertForEval();
}

public class EvaluatorModel
{
    public ConversationBase Conversation { get; set; }
    public Contact Contact { get; set; }
    public WorkflowJob WorkflowJob { get; set; }

    public string GetDataValue(string attribute)
    {
        if (string.IsNullOrWhiteSpace(attribute))
        {
            return string.Empty;
        }

        if (WorkflowJob != null)
        {
            var workflowData = WorkflowJob.Data.WorkflowAttributes;
            if (workflowData.TryGetValue(attribute, out var value))
            {
                return value;
            }
        }

        if (Conversation != null)
        {
            var conversationData = Conversation.Attributes;
            var conversationAttribute = conversationData.FirstOrDefault(x => x.Name == attribute);
            if (conversationAttribute != null)
            {
                return conversationAttribute.Value;
            }
        }

        if (Contact != null)
        {
            var contactAttributes = Contact.ContactAttributes;
            var contactAttribute = contactAttributes.FirstOrDefault(x => x.Name == attribute);
            if (contactAttribute != null)
            {
                return contactAttribute.Value;
            }

            return attribute.ToLowerInvariant() switch
            {
                "name" => Contact.Name,
                "email" => Contact.Email,
                "firstname" => Contact.FirstName,
                "first_name" => Contact.FirstName,
                "lastname" => Contact.LastName,
                "last_name" => Contact.LastName,
                "phone" => Contact.Phone,
                _ => null
            };
        }

        return string.Empty;
    }
}