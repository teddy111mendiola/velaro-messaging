using System;

namespace Velaro.Messaging.Utilities
{
    public class HangfireActivator(IServiceProvider serviceProvider) : Hangfire.JobActivator
    {
        public override object ActivateJob(Type type)
        {
            return serviceProvider.GetService(type);
        }
    }  
}