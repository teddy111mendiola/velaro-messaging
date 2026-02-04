namespace Velaro.Messaging.Data
{
    public class Rule
    {
        public int? Id { get; set; }
        public int SiteId { get; set; }
        public string Trigger { get; set; }
        public int Priority { get; set; }
        public string RuleJson { get; set; }
        public string ValueJson { get; set; }
    }
}
