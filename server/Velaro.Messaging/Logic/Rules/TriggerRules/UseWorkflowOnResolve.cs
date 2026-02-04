namespace Velaro.Messaging.Logic.Rules.TriggerRules;

public class UseWorkflowOnResolveRule : TriggerRule
{
    public override string Id => "use-workflow-on-resolve";
}

public class UseWorkflowOnResolveValue
{
    public int WorkflowId { get; set; }
}