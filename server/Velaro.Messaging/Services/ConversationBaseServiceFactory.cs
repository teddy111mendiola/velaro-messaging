using System;

namespace Velaro.Messaging.Services
{
    public class ConversationBaseServiceFactory(Func<string, ConversationBaseService> getService)
    {
        public ConversationBaseService GetService(string type)
        {
            return getService(type);
        }
    }
}