namespace Velaro.Messaging.Logic.Rules.TriggerRules;

public class CreateCRMRecordRule : TriggerRule
{
    public override string Id => "create-crm-record";
}

public class CreateCRMRecordRuleValue
{
    public string CrmType { get; set; }
    public string RecordType { get; set; }
}