using Velaro.Messaging.Data;

namespace Velaro.Messaging.ViewModels
{
    public class AutomationJobViewModel(AutomationJob automationJob)
    {
        public string[] QuickReplies { get; set; } = automationJob.QuickReplies;
        public DataFieldRequest[] RequestedData { get; set; } = automationJob.RequestedData;
    }
}