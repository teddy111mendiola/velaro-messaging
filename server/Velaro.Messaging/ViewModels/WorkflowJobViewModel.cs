using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Workflows;

namespace Velaro.Messaging.ViewModels
{
    public class WorkflowJobViewModel(WorkflowJob workflowJob)
    {
        public string[] QuickReplies { get; set; } = workflowJob.Data?.QuickReplies?.ToArray();
        public DataFieldRequest[] RequestedData { get; set; }
    }
}