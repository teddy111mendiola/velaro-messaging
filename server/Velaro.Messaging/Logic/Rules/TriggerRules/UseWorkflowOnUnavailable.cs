namespace Velaro.Messaging.Logic.Rules.TriggerRules;

public class UseWorkflowOnUnavailable : TriggerRule
{
    public override string Id => "use-workflow-on-unavailable";
}

public class UseWorkflowOnUnavailableValue
{
    public int WorkflowId { get; set; }
}